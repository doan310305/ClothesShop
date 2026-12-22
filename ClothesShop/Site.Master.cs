using System;
using System.Collections;
using System.Web;
using System.Web.UI;

namespace ClothesShop
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string home = ResolveUrl("~/");

            // Khu vực đăng nhập: khách thấy nút Đăng nhập, người đã đăng nhập thấy tên + Đăng xuất
            if (Session["UserId"] == null)
            {
                litAuth.Text = "<a class=\"btn btn-outline btn-sm\" href=\"" + ResolveUrl("~/Pages/Login.aspx") + "\">Đăng nhập</a>";
            }
            else
            {
                string name = HttpUtility.HtmlEncode(Convert.ToString(Session["Name"]));
                string role = Convert.ToString(Session["Role"]);
                string extra = role == "admin"
                    ? "<a href=\"" + ResolveUrl("~/Admin/Dashboard.aspx") + "\">Quản trị</a>"
                    : "<a href=\"" + ResolveUrl("~/Pages/MyOrders.aspx") + "\">Đơn hàng</a>";
                litAuth.Text = "<span class=\"user-name\">Xin chào, " + name + "</span>" + extra +
                               "<a href=\"" + ResolveUrl("~/Pages/Logout.aspx") + "\">Đăng xuất</a>";
            }

            // Số mục trong giỏ hàng
            ICollection cart = Session["Cart"] as ICollection;
            if (cart != null && cart.Count > 0)
            {
                litCart.Text = "<span class=\"cart-count\">" + cart.Count + "</span>";
            }

          
        }
    }
}