using System;
using System.Linq;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class OrderSuccess : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            Title = "Đặt hàng thành công | LetDoIt";
            Page.MetaDescription = "Đơn hàng của bạn tại LetDoIt đã được ghi nhận.";

            string code = Request.QueryString["code"] ?? "";
            string uid = Convert.ToString(Session["UserId"]);

            // Chỉ cho xem đơn của chính mình
            string[] o = DataStore.ReadAll("orders.txt").FirstOrDefault(x => x.Length >= 15 && x[1] == code && x[2] == uid);
            if (o == null)
            {
                Response.Redirect("~/Pages/MyOrders.aspx");
                return;
            }

            litCode.Text = HttpUtility.HtmlEncode(o[1]);
            litTotal.Text = ShopHelper.Money(ShopHelper.ToInt(o[10]));
            litPay.Text = o[7] == "BANK" ? "chuyển khoản" : "thanh toán khi nhận hàng";
        }
    }
}