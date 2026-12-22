using System;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Admin
{
    public partial class Orders : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ShopHelper.AutoCompleteOrders();
            Title = "Quản lý đơn hàng | LetDoIt Admin";
            litHello.Text = HttpUtility.HtmlEncode(Convert.ToString(Session["Name"]));

            // Dòng: id|mã|id khách|họ tên|sđt|địa chỉ|ghi chú|thanh toán|tạm tính|ship|tổng|trạng thái|ngày đặt|ngày nhận|lý do hủy
            var sb = new StringBuilder();
            foreach (string[] o in DataStore.ReadAll("orders.txt").Where(x => x.Length >= 15).OrderByDescending(x => ShopHelper.ToInt(x[0])))
            {
                string link = ResolveUrl("~/Admin/OrderDetail.aspx?code=" + o[1]);
                string orderDay = o[12].Length >= 10 ? o[12].Substring(0, 10) : "";
                sb.Append("<tr data-q=\"" + HttpUtility.HtmlAttributeEncode(o[1] + " " + o[3]) + "\" data-status=\"" + HttpUtility.HtmlAttributeEncode(o[11])
                          + "\" data-date=\"" + orderDay + "\">");
                sb.Append("<td><b>" + HttpUtility.HtmlEncode(o[1]) + "</b></td>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(o[3]) + "</td>");
                sb.Append("<td>" + ShopHelper.DateText(o[12], "dd/MM/yyyy") + "</td>");
                sb.Append("<td>" + ShopHelper.Money(ShopHelper.ToInt(o[10])) + "</td>");
                sb.Append("<td>" + ShopHelper.Badge(o[11]) + "</td>");
                sb.Append("<td><a href=\"" + link + "\"><b>" + (o[11] == "Chờ xử lý" || o[11] == "Đang giao" ? "Xem / Cập nhật" : "Xem") + "</b></a></td>");
                sb.Append("</tr>");
            }
            litRows.Text = sb.ToString();
        }
    }
}