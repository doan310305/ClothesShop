using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Admin
{
    public partial class OrderDetail : System.Web.UI.Page
    {
        private string code;

        protected void Page_Load(object sender, EventArgs e)
        {
            ShopHelper.AutoCompleteOrders();

            litHello.Text = HttpUtility.HtmlEncode(Convert.ToString(Session["Name"]));
            code = Request.QueryString["code"] ?? "";

            // Dòng: id|mã|id khách|họ tên|sđt|địa chỉ|ghi chú|thanh toán|tạm tính|ship|tổng|trạng thái|ngày đặt|ngày nhận|lý do hủy|ngày chuyển giao
            string[] o = DataStore.ReadAll("orders.txt").FirstOrDefault(x => x.Length >= 15 && x[1] == code);
            if (o == null)
            {
                Response.Redirect("~/Admin/Orders.aspx");
                return;
            }

            Title = "Đơn hàng " + code + " | LetDoIt Admin";
            litCode.Text = HttpUtility.HtmlEncode(o[1]);
            litBadge.Text = ShopHelper.Badge(o[11]);
            litSub.Text = ShopHelper.Money(ShopHelper.ToInt(o[8]));
            litShip.Text = ShopHelper.Money(ShopHelper.ToInt(o[9]));
            litTotal.Text = ShopHelper.Money(ShopHelper.ToInt(o[10]));

            BuildInfo(o);
            BuildLines(o[0]);

            // Chỉ hiện nút hợp lệ theo trạng thái hiện tại (không cho nhảy cóc)
            pnlShip.Visible = o[11] == "Chờ xử lý";
            pnlDone.Visible = o[11] == "Đang giao";
            pnlFinal.Visible = !(pnlShip.Visible || pnlDone.Visible);

            // Đang giao: chỉ được hoàn thành sau 3 ngày, tự hoàn thành sau 7 ngày
            if (pnlDone.Visible)
            {
                DateTime ship = ShopHelper.ShipDate(o) ?? DateTime.Now;
                DateTime canFrom = ship.AddDays(ShopHelper.MinDaysToComplete);
                DateTime autoAt = ship.AddDays(ShopHelper.AutoCompleteDays);
                bool can = DateTime.Now >= canFrom;
                btnDone.Enabled = can;
                litDoneNote.Text = "Chuyển giao ngày " + ship.ToString("dd/MM/yyyy") + ". "
                    + (can ? "Đã đủ " + ShopHelper.MinDaysToComplete + " ngày, có thể đánh dấu hoàn thành."
                           : "Chỉ được cập nhật hoàn thành từ " + canFrom.ToString("dd/MM/yyyy HH:mm") + " (sau " + ShopHelper.MinDaysToComplete + " ngày).")
                    + " Hệ thống tự hoàn thành sau " + ShopHelper.AutoCompleteDays + " ngày (" + autoAt.ToString("dd/MM/yyyy") + ").";
            }
        }

        private void BuildInfo(string[] o)
        {
            var sb = new StringBuilder();
            sb.Append("<p><span>Ngày đặt</span>" + ShopHelper.DateText(o[12], "dd/MM/yyyy HH:mm") + "</p>");
            sb.Append("<p><span>Khách nhận</span>" + HttpUtility.HtmlEncode(o[3]) + " - " + HttpUtility.HtmlEncode(o[4]) + "</p>");
            sb.Append("<p><span>Địa chỉ</span>" + HttpUtility.HtmlEncode(o[5]) + "</p>");
            sb.Append("<p><span>Thanh toán</span>" + (o[7] == "BANK" ? "Chuyển khoản" : "Khi nhận hàng (COD)") + "</p>");
            if (o[6] != "") sb.Append("<p><span>Ghi chú</span>" + HttpUtility.HtmlEncode(o[6]) + "</p>");
            if (o.Length > 15 && o[15] != "") sb.Append("<p><span>Ngày chuyển giao</span>" + ShopHelper.DateText(o[15], "dd/MM/yyyy HH:mm") + "</p>");
            if (o[13] != "") sb.Append("<p><span>Ngày nhận hàng</span>" + ShopHelper.DateText(o[13], "dd/MM/yyyy") + "</p>");
            if (o[14] != "") sb.Append("<p><span>Lý do hủy</span>" + HttpUtility.HtmlEncode(o[14]) + "</p>");
            litInfo.Text = sb.ToString();
        }

        // Dòng orderdetails.txt: id|id đơn|id sản phẩm|tên|size|màu|số lượng|giá lúc đặt
        private void BuildLines(string orderId)
        {
            var sb = new StringBuilder();
            foreach (string[] d in DataStore.ReadAll("orderdetails.txt").Where(x => x.Length >= 8 && x[1] == orderId))
            {
                int qty = ShopHelper.ToInt(d[6]);
                int price = ShopHelper.ToInt(d[7]);
                string variant = (d[4] != "" ? "Size " + d[4] : "") + (d[4] != "" && d[5] != "" ? " - " : "") + d[5];
                sb.Append("<tr><td>" + HttpUtility.HtmlEncode(d[3]) + "<small>" + HttpUtility.HtmlEncode(variant) + "</small></td>");
                sb.Append("<td class=\"r\">" + ShopHelper.Money(price) + "</td><td class=\"r\">" + qty + "</td>");
                sb.Append("<td class=\"r\">" + ShopHelper.Money(price * qty) + "</td></tr>");
            }
            litLines.Text = sb.ToString();
        }

        protected void btnShip_Click(object sender, EventArgs e)
        {
            Change("Chờ xử lý", "Đang giao", "");
        }

        protected void btnDone_Click(object sender, EventArgs e)
        {
            Change("Đang giao", "Hoàn thành", "");
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            string reason = DataStore.Clean(txtReason.Text);
            if (reason == "") { ShowError("Vui lòng nhập lý do hủy."); return; }
            Change("Chờ xử lý", "Đã hủy", reason);
        }

        // Chỉ đổi khi trạng thái hiện tại đúng là "from".
        // Hoàn thành chỉ được sau 3 ngày kể từ ngày chuyển giao (server kiểm tra lại).
        private void Change(string from, string to, string reason)
        {
            string error = "";
            lock (DataStore.Lock)
            {
                List<string[]> orders = DataStore.ReadAll("orders.txt");
                int idx = orders.FindIndex(x => x.Length >= 15 && x[1] == code);

                if (idx < 0 || orders[idx][11] != from)
                {
                    error = "Trạng thái đơn đã thay đổi. Hãy tải lại trang.";
                }
                else
                {
                    string[] o = orders[idx];
                    // Đơn cũ chỉ có 15 cột: thêm cột thứ 16 (ngày chuyển giao)
                    if (o.Length < 16)
                    {
                        Array.Resize(ref o, 16);
                        o[15] = "";
                        orders[idx] = o;
                    }

                    DateTime? ship = ShopHelper.ShipDate(o);
                    if (to == "Hoàn thành" && (ship == null || (DateTime.Now - ship.Value).TotalDays < ShopHelper.MinDaysToComplete))
                    {
                        error = "Chỉ được cập nhật Hoàn thành sau " + ShopHelper.MinDaysToComplete + " ngày kể từ ngày chuyển giao.";
                    }
                    else
                    {
                        o[11] = to;
                        if (to == "Đang giao") o[15] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        if (to == "Hoàn thành") o[13] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        if (to == "Đã hủy") o[14] = reason;
                        DataStore.WriteAll("orders.txt", orders);

                        // Hủy đơn thì cộng lại tồn kho
                        if (to == "Đã hủy")
                        {
                            var back = new Dictionary<int, int>();
                            foreach (string[] d in DataStore.ReadAll("orderdetails.txt").Where(x => x.Length >= 8 && x[1] == o[0]))
                            {
                                int pid = ShopHelper.ToInt(d[2]);
                                int cur;
                                back.TryGetValue(pid, out cur);
                                back[pid] = cur + ShopHelper.ToInt(d[6]);
                            }
                            ShopHelper.ChangeStock(back);
                        }
                    }
                }
            }

            if (error != "") { ShowError(error); return; }
            Response.Redirect("~/Admin/OrderDetail.aspx?code=" + code);
        }

        private void ShowError(string message)
        {
            lblError.Text = HttpUtility.HtmlEncode(message);
            lblError.Visible = true;
        }
    }
}