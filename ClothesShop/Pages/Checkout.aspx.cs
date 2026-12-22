using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class Checkout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Phải đăng nhập và giỏ không trống
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                Response.Redirect("~/Pages/Cart.aspx");
                return;
            }

            Title = "Đặt hàng | LetDoIt";
            Page.MetaDescription = "Nhập thông tin giao hàng và xác nhận đơn hàng tại LetDoIt.";

            // Điền sẵn họ tên và số điện thoại của tài khoản
            if (!IsPostBack)
            {
                string uid = Convert.ToString(Session["UserId"]);
                foreach (string[] u in DataStore.ReadAll("users.txt"))
                {
                    if (u.Length >= 8 && u[0] == uid)
                    {
                        txtName.Text = u[1];
                        txtPhone.Text = u[3];
                        break;
                    }
                }
            }

            BuildSummary(cart);
        }

        protected string PayChecked(string value)
        {
            string pay = Request.Form["pay"];
            if (pay == null) pay = "COD";
            return pay == value ? "checked" : "";
        }

        private void BuildSummary(List<CartItem> cart)
        {
            var map = ShopHelper.ProductMap();
            var sb = new StringBuilder();
            int sub = 0;
            foreach (CartItem it in cart)
            {
                string[] p;
                if (!map.TryGetValue(it.ProductId, out p)) continue;
                int price = ShopHelper.ToInt(p[3]);
                sub += price * it.Qty;
                string variant = (it.Size != "" ? "Size " + it.Size : "") + (it.Size != "" && it.Color != "" ? " - " : "") + it.Color;
                sb.Append("<div class=\"co-item\"><div>" + HttpUtility.HtmlEncode(p[1])
                          + "<small>" + HttpUtility.HtmlEncode(variant) + " x" + it.Qty + "</small></div>"
                          + "<div>" + ShopHelper.Money(price * it.Qty) + "</div></div>");
            }
            litItems.Text = sb.ToString();
            litSub.Text = ShopHelper.Money(sub);
            litShip.Text = ShopHelper.Money(ShopHelper.ShipFee);
            litTotal.Text = ShopHelper.Money(sub + ShopHelper.ShipFee);
        }

        protected void btnOrder_Click(object sender, EventArgs e)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                Response.Redirect("~/Pages/Cart.aspx");
                return;
            }

            string name = DataStore.Clean(txtName.Text);
            string phone = txtPhone.Text.Replace(" ", "");
            string addr = DataStore.Clean(txtAddress.Text);
            string city = DataStore.Clean(txtCity.Text);
            string district = DataStore.Clean(txtDistrict.Text);
            string note = DataStore.Clean(txtNote.Text);
            string pay = Request.Form["pay"] == "BANK" ? "BANK" : "COD";

            // Server kiểm tra lại
            if (name == "" || addr == "") { ShowError("Vui lòng nhập họ tên và địa chỉ."); return; }
            if (!Regex.IsMatch(phone, @"^0\d{9}$")) { ShowError("Số điện thoại gồm 10 số, bắt đầu bằng 0."); return; }

            string fullAddress = addr;
            if (district != "") fullAddress += ", " + district;
            if (city != "") fullAddress += ", " + city;

            string uid = Convert.ToString(Session["UserId"]);
            string code = "";
            string error = "";

            lock (DataStore.Lock)
            {
                var map = ShopHelper.ProductMap();
                var need = cart.GroupBy(c => c.ProductId).ToDictionary(g => g.Key, g => g.Sum(c => c.Qty));

                // 1. Kiểm tra từng sản phẩm còn đủ tồn, thiếu thì dừng
                foreach (var kv in need)
                {
                    string[] p;
                    if (!map.TryGetValue(kv.Key, out p) || p[8].Trim() != "selling")
                    {
                        error = "Có sản phẩm không còn bán. Vui lòng kiểm tra lại giỏ hàng.";
                        break;
                    }
                    int stock = ShopHelper.ToInt(p[4]);
                    if (stock < kv.Value)
                    {
                        error = "Sản phẩm \"" + p[1] + "\" chỉ còn " + stock + " cái.";
                        break;
                    }
                }

                if (error == "")
                {
                    // 2. Lấy giá hiện tại từ products.txt, cộng ship
                    int subtotal = cart.Sum(c => ShopHelper.ToInt(map[c.ProductId][3]) * c.Qty);
                    int total = subtotal + ShopHelper.ShipFee;

                    // 3. Tạo mã đơn: DH + yyyyMMdd + số thứ tự trong ngày (3 chữ số)
                    int orderId = DataStore.NextId("orders.txt");
                    string datePart = DateTime.Now.ToString("yyyyMMdd");
                    int seq = DataStore.ReadAll("orders.txt").Count(o => o.Length > 1 && o[1].StartsWith("DH" + datePart)) + 1;
                    code = "DH" + datePart + seq.ToString("000");

                    // Dòng orders.txt: id|mã|id khách|họ tên|sđt|địa chỉ|ghi chú|thanh toán|tạm tính|ship|tổng|trạng thái|ngày đặt|ngày nhận|lý do hủy
                    DataStore.AppendLine("orders.txt", string.Join("|", new string[] {
                        orderId.ToString(), code, uid, name, phone, fullAddress, note, pay,
                        subtotal.ToString(), ShopHelper.ShipFee.ToString(), total.ToString(),
                        "Chờ xử lý", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), "", "","" }));

                    // Dòng orderdetails.txt: id|id đơn|id sản phẩm|tên|size|màu|số lượng|giá lúc đặt
                    int detailId = DataStore.NextId("orderdetails.txt");
                    foreach (CartItem c in cart)
                    {
                        string[] p = map[c.ProductId];
                        DataStore.AppendLine("orderdetails.txt", string.Join("|", new string[] {
                            (detailId++).ToString(), orderId.ToString(), c.ProductId.ToString(), p[1],
                            c.Size, c.Color, c.Qty.ToString(), p[3] }));
                    }

                    // 4. Trừ tồn kho
                    ShopHelper.ChangeStock(need.ToDictionary(k => k.Key, k => -k.Value));
                }
            }

            if (error != "") { ShowError(error); return; }

            // 5. Xóa giỏ, chuyển sang trang thành công
            Session["Cart"] = null;
            Response.Redirect("~/Pages/OrderSuccess.aspx?code=" + code);
        }

        private void ShowError(string message)
        {
            lblError.Text = HttpUtility.HtmlEncode(message);
            lblError.Visible = true;
        }
    }
}