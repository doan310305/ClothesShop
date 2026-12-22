using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class Cart : System.Web.UI.Page
    {
        protected int ShipFee = ShopHelper.ShipFee;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Yêu cầu gửi ngầm từ JS (đổi số lượng, xóa dòng)
            if (Request.HttpMethod == "POST" && Request.Form["ajax"] == "1")
            {
                HandleAjax();
                return;
            }

            Title = "Giỏ hàng | LetDoIt";
            Page.MetaDescription = "Xem lại các sản phẩm trong giỏ hàng LetDoIt trước khi đặt hàng.";

            var cart = (Session["Cart"] as List<CartItem>) ?? new List<CartItem>();
            var map = ShopHelper.ProductMap();
            Sanitize(cart, map);
            Session["Cart"] = cart;

            if (cart.Count == 0)
            {
                pnlCart.Visible = false;
                pnlEmpty.Visible = true;
                return;
            }

            var sb = new StringBuilder();
            int sub = 0;
            foreach (CartItem it in cart)
            {
                string[] p = map[it.ProductId];
                int price = ShopHelper.ToInt(p[3]);
                int stock = ShopHelper.ToInt(p[4]);
                int others = cart.Where(c => c.ProductId == it.ProductId).Sum(c => c.Qty) - it.Qty;
                int max = Math.Max(1, stock - others);   // tối đa còn thêm được
                sub += price * it.Qty;

                string variant = (it.Size != "" ? "Size " + it.Size : "") + (it.Size != "" && it.Color != "" ? " - " : "") + it.Color;
                string link = ResolveUrl("~/Pages/ProductDetail.aspx?id=" + it.ProductId);
                string key = HttpUtility.HtmlAttributeEncode(KeyOf(it));

                sb.Append("<div class=\"cart-row\" data-key=\"" + key + "\" data-price=\"" + price + "\" data-max=\"" + max + "\">");
                sb.Append("<div class=\"cart-item\"><a class=\"cart-thumb\" href=\"" + link + "\">" + ShopHelper.ImageHtml(p[7], p[1]) + "</a>");
                sb.Append("<div><a class=\"cart-name\" href=\"" + link + "\">" + HttpUtility.HtmlEncode(p[1]) + "</a>");
                sb.Append("<div class=\"cart-var\">" + HttpUtility.HtmlEncode(variant) + "</div></div></div>");
                sb.Append("<div>" + ShopHelper.Money(price) + "</div>");
                sb.Append("<div class=\"qty\"><button type=\"button\" class=\"q-minus\" aria-label=\"Giảm\">&minus;</button>"
                          + "<input type=\"text\" class=\"q-input\" value=\"" + it.Qty + "\" readonly />"
                          + "<button type=\"button\" class=\"q-plus\" aria-label=\"Tăng\">+</button></div>");
                sb.Append("<div class=\"cart-line\">" + ShopHelper.Money(price * it.Qty) + "</div>");
                sb.Append("<button type=\"button\" class=\"cart-del\" aria-label=\"Xóa\">"
                          + "<svg width=\"18\" height=\"18\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\">"
                          + "<path d=\"M3 6h18M8 6V4h8v2M6 6l1 14h10l1-14M10 11v6M14 11v6\"/></svg></button>");
                sb.Append("</div>");
            }
            litRows.Text = sb.ToString();
            litSub.Text = ShopHelper.Money(sub);
            litShip.Text = ShopHelper.Money(ShopHelper.ShipFee);
            litTotal.Text = ShopHelper.Money(sub + ShopHelper.ShipFee);

            // Nút Đặt hàng: chưa đăng nhập thì chuyển về trang Đăng nhập
            string target = Session["UserId"] == null ? "~/Pages/Login.aspx" : "~/Pages/Checkout.aspx";
            litCheckout.Text = "<a class=\"btn btn-block\" href=\"" + ResolveUrl(target) + "\">Đặt hàng</a>";
        }

        // Bỏ sản phẩm không còn bán, giảm số lượng nếu vượt tồn kho
        private void Sanitize(List<CartItem> cart, Dictionary<int, string[]> map)
        {
            var used = new Dictionary<int, int>();
            foreach (CartItem it in cart.ToList())
            {
                string[] p;
                if (!map.TryGetValue(it.ProductId, out p) || p[8].Trim() != "selling" || ShopHelper.ToInt(p[4]) < 1)
                {
                    cart.Remove(it);
                    continue;
                }
                int stock = ShopHelper.ToInt(p[4]);
                int u;
                used.TryGetValue(it.ProductId, out u);
                int allow = stock - u;
                if (allow < 1) { cart.Remove(it); continue; }
                if (it.Qty > allow) it.Qty = allow;
                if (it.Qty < 1) it.Qty = 1;
                used[it.ProductId] = u + it.Qty;
            }
        }

        private string KeyOf(CartItem c)
        {
            return c.ProductId + "|" + c.Size + "|" + c.Color;
        }

        // Xử lý yêu cầu từ JS: đổi số lượng hoặc xóa một dòng
        private void HandleAjax()
        {
            var cart = (Session["Cart"] as List<CartItem>) ?? new List<CartItem>();
            string key = Request.Form["key"] ?? "";
            string action = Request.Form["action"] ?? "";
            CartItem it = cart.FirstOrDefault(c => KeyOf(c) == key);

            if (it != null)
            {
                if (action == "del")
                {
                    cart.Remove(it);
                }
                else if (action == "set")
                {
                    int q;
                    int.TryParse(Request.Form["qty"], out q);
                    if (q < 1)
                    {
                        cart.Remove(it);
                    }
                    else
                    {
                        // Server kiểm tra lại: tổng số lượng không vượt tồn kho
                        var map = ShopHelper.ProductMap();
                        string[] p;
                        int stock = map.TryGetValue(it.ProductId, out p) ? ShopHelper.ToInt(p[4]) : 0;
                        int others = cart.Where(c => c.ProductId == it.ProductId && c != it).Sum(c => c.Qty);
                        it.Qty = Math.Max(1, Math.Min(q, stock - others));
                    }
                }
                Session["Cart"] = cart;
            }

            Response.Clear();
            Response.ContentType = "text/plain";
            Response.Write("ok");
            Response.End();
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Session["Cart"] = null;
            Response.Redirect("~/Pages/Cart.aspx");
        }
    }
}