using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class OrderDetail : System.Web.UI.Page
    {
        private string code, uid;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }
            uid = Convert.ToString(Session["UserId"]);
            code = Request.QueryString["code"] ?? "";

            // Chỉ cho xem đơn của chính mình, không thì chặn
            string[] o = DataStore.ReadAll("orders.txt").FirstOrDefault(x => x.Length >= 15 && x[1] == code && x[2] == uid);
            if (o == null)
            {
                Response.Redirect("~/Pages/MyOrders.aspx");
                return;
            }

            Title = "Đơn hàng " + code + " | LetDoIt";
            Page.MetaDescription = "Chi tiết đơn hàng " + code + " tại LetDoIt.";

            litCode.Text = HttpUtility.HtmlEncode(o[1]);
            litBadge.Text = ShopHelper.Badge(o[11]);
            litSub.Text = ShopHelper.Money(ShopHelper.ToInt(o[8]));
            litShip.Text = ShopHelper.Money(ShopHelper.ToInt(o[9]));
            litTotal.Text = ShopHelper.Money(ShopHelper.ToInt(o[10]));

            BuildInfo(o);
            BuildLines(o[0]);

            // Nút theo trạng thái
            pnlCancel.Visible = o[11] == "Chờ xử lý";
            pnlReceive.Visible = o[11] == "Đang giao";
        }

        private void BuildInfo(string[] o)
        {
            var sb = new StringBuilder();
            sb.Append("<p><span>Ngày đặt</span>" + ShopHelper.DateText(o[12], "dd/MM/yyyy HH:mm") + "</p>");
            sb.Append("<p><span>Người nhận</span>" + HttpUtility.HtmlEncode(o[3]) + "</p>");
            sb.Append("<p><span>Số điện thoại</span>" + HttpUtility.HtmlEncode(o[4]) + "</p>");
            sb.Append("<p><span>Địa chỉ</span>" + HttpUtility.HtmlEncode(o[5]) + "</p>");
            sb.Append("<p><span>Thanh toán</span>" + (o[7] == "BANK" ? "Chuyển khoản" : "Khi nhận hàng (COD)") + "</p>");
            if (o[6] != "") sb.Append("<p><span>Ghi chú</span>" + HttpUtility.HtmlEncode(o[6]) + "</p>");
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

        // Hủy đơn (chỉ khi Chờ xử lý): đổi sang Đã hủy, lưu lý do, cộng lại tồn kho
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            string reason = DataStore.Clean(txtReason.Text);
            if (reason == "") { ShowError("Vui lòng nhập lý do hủy."); return; }

            bool done = false;
            lock (DataStore.Lock)
            {
                List<string[]> orders = DataStore.ReadAll("orders.txt");
                string[] o = orders.FirstOrDefault(x => x.Length >= 15 && x[1] == code && x[2] == uid);
                if (o != null && o[11] == "Chờ xử lý")
                {
                    o[11] = "Đã hủy";
                    o[14] = reason;
                    DataStore.WriteAll("orders.txt", orders);

                    // Cộng lại tồn kho theo từng sản phẩm của đơn
                    var back = new Dictionary<int, int>();
                    foreach (string[] d in DataStore.ReadAll("orderdetails.txt").Where(x => x.Length >= 8 && x[1] == o[0]))
                    {
                        int pid = ShopHelper.ToInt(d[2]);
                        int cur;
                        back.TryGetValue(pid, out cur);
                        back[pid] = cur + ShopHelper.ToInt(d[6]);
                    }
                    ShopHelper.ChangeStock(back);
                    done = true;
                }
            }
            if (!done) { ShowError("Đơn hàng này không thể hủy nữa."); return; }
            Response.Redirect("~/Pages/OrderDetail.aspx?code=" + code);
        }

        // Đã nhận hàng (chỉ khi Đang giao): đổi sang Hoàn thành, ghi ngày nhận
        protected void btnReceive_Click(object sender, EventArgs e)
        {
            bool done = false;
            lock (DataStore.Lock)
            {
                List<string[]> orders = DataStore.ReadAll("orders.txt");
                string[] o = orders.FirstOrDefault(x => x.Length >= 15 && x[1] == code && x[2] == uid);
                if (o != null && o[11] == "Đang giao")
                {
                    o[11] = "Hoàn thành";
                    o[13] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    DataStore.WriteAll("orders.txt", orders);
                    done = true;
                }
            }
            if (!done) { ShowError("Không thể cập nhật trạng thái đơn hàng này."); return; }
            Response.Redirect("~/Pages/OrderDetail.aspx?code=" + code);
        }

        private void ShowError(string message)
        {
            lblError.Text = HttpUtility.HtmlEncode(message);
            lblError.Visible = true;
        }
    }
}