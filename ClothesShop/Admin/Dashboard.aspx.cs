using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Admin
{
    public partial class Dashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ShopHelper.AutoCompleteOrders();
            Title = "Dashboard | LetDoIt Admin";
            litHello.Text = HttpUtility.HtmlEncode(Convert.ToString(Session["Name"]));

            var orders = DataStore.ReadAll("orders.txt").Where(o => o.Length >= 15).ToList();
            DateTime now = DateTime.Now;

            // Doanh thu tháng này: chỉ cộng đơn Hoàn thành, tính theo ngày đặt
            int revenue = 0;
            foreach (string[] o in orders)
            {
                DateTime d;
                if (o[11] == "Hoàn thành"
                    && DateTime.TryParseExact(o[12], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)
                    && d.Year == now.Year && d.Month == now.Month)
                {
                    revenue += ShopHelper.ToInt(o[10]);
                }
            }

            int customers = DataStore.ReadAll("users.txt").Count(u => u.Length >= 8 && u[5].Trim() == "user");
            int products = DataStore.ReadAll("products.txt").Count(p => p.Length >= 9);
            int visitors = Application["Visitors"] is int ? (int)Application["Visitors"] : 0;

            litStats.Text =
                Card("Doanh thu tháng này", ShopHelper.Money(revenue)) +
                Card("Số đơn hàng", orders.Count.ToString()) +
                Card("Khách hàng", customers.ToString()) +
                Card("Sản phẩm", products.ToString()) +
                Card("Lượt truy cập", visitors.ToString());

            // 5 đơn mới nhất (id lớn nhất trước)
            var sb = new StringBuilder();
            foreach (string[] o in orders.OrderByDescending(x => ShopHelper.ToInt(x[0])).Take(5))
            {
                string link = ResolveUrl("~/Admin/OrderDetail.aspx?code=" + o[1]);
                sb.Append("<div class=\"recent\"><div><a href=\"" + link + "\"><b>" + HttpUtility.HtmlEncode(o[1]) + "</b></a>"
                          + "<small>" + HttpUtility.HtmlEncode(o[3]) + "</small></div>"
                          + "<div class=\"right\"><span>" + ShopHelper.Money(ShopHelper.ToInt(o[10])) + "</span>"
                          + ShopHelper.Badge(o[11]) + "</div></div>");
            }
            if (sb.Length == 0) sb.Append("<p class=\"empty-note\">Chưa có đơn hàng nào.</p>");
            litRecent.Text = sb.ToString();
        }

        private string Card(string label, string value)
        {
            return "<div class=\"stat\"><small>" + label + "</small><b>" + value + "</b></div>";
        }
    }
}