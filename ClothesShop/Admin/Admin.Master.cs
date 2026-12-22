using System;
using System.Web.UI;

namespace ClothesShop.Admin
{
    public partial class AdminMaster : MasterPage
    {
        // Chạy trước khi trang hiển thị: không phải admin thì đuổi về trang đăng nhập
        protected void Page_Init(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Convert.ToString(Session["Role"]) != "admin")
            {
                Response.Redirect("~/Pages/Login.aspx");
            }
        }
    }
}