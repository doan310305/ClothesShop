using System;

namespace ClothesShop.Pages
{
    public partial class Logout : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Xóa toàn bộ Session (đăng nhập, giỏ hàng) rồi về trang đăng nhập
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Login.aspx");
        }
    }
}