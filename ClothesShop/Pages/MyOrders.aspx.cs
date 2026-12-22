using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class MyOrders : System.Web.UI.Page
    {
        private const int PageSize = 5;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Phải đăng nhập
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            Title = "Đơn hàng của tôi | LetDoIt";
            Page.MetaDescription = "Theo dõi các đơn hàng bạn đã đặt tại LetDoIt.";

            string uid = Convert.ToString(Session["UserId"]);

            // Tham số lọc trạng thái trên địa chỉ
            var statuses = new Dictionary<string, string> {
                { "pending", "Chờ xử lý" }, { "shipping", "Đang giao" },
                { "done", "Hoàn thành" }, { "canceled", "Đã hủy" } };
            string key = Request.QueryString["status"] ?? "";
            if (!statuses.ContainsKey(key)) key = "";

            int page;
            if (!int.TryParse(Request.QueryString["page"], out page) || page < 1) page = 1;

            // Chỉ đơn của khách đang đăng nhập, mới nhất trước (id lớn nhất trước)
            var orders = DataStore.ReadAll("orders.txt")
                .Where(o => o.Length >= 15 && o[2] == uid)
                .OrderByDescending(o => ShopHelper.ToInt(o[0])).ToList();
            if (key != "") orders = orders.Where(o => o[11] == statuses[key]).ToList();

            int totalPages = Math.Max(1, (int)Math.Ceiling(orders.Count / (double)PageSize));
            if (page > totalPages) page = totalPages;
            var items = orders.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            BuildTabs(key);
            BuildOrders(items);
            BuildPager(page, totalPages, key);
        }

        private void BuildTabs(string key)
        {
            string[,] tabs = { { "", "Tất cả" }, { "pending", "Chờ xử lý" }, { "shipping", "Đang giao" },
                               { "done", "Hoàn thành" }, { "canceled", "Đã hủy" } };
            var sb = new StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                string url = ResolveUrl("~/Pages/MyOrders.aspx") + (tabs[i, 0] == "" ? "" : "?status=" + tabs[i, 0]);
                sb.Append("<a" + (key == tabs[i, 0] ? " class=\"on\"" : "") + " href=\"" + url + "\">" + tabs[i, 1] + "</a>");
            }
            litTabs.Text = sb.ToString();
        }

        private void BuildOrders(List<string[]> items)
        {
            if (items.Count == 0)
            {
                litOrders.Text = "<p class=\"empty\">Bạn chưa có đơn hàng nào.</p>";
                return;
            }
            var sb = new StringBuilder();
            foreach (string[] o in items)
            {
                string link = ResolveUrl("~/Pages/OrderDetail.aspx?code=" + o[1]);
                sb.Append("<div class=\"ord\"><div>");
                sb.Append("<div class=\"ord-code\">Đơn hàng " + HttpUtility.HtmlEncode(o[1]) + "</div>");
                sb.Append("<div class=\"ord-date\">Ngày đặt: " + ShopHelper.DateText(o[12], "dd/MM/yyyy") + "</div></div>");
                sb.Append("<div class=\"ord-right\"><span class=\"ord-total\">" + ShopHelper.Money(ShopHelper.ToInt(o[10])) + "</span>");
                sb.Append(ShopHelper.Badge(o[11]));
                sb.Append("<a class=\"btn btn-outline btn-sm\" href=\"" + link + "\">Xem chi tiết</a></div></div>");
            }
            litOrders.Text = sb.ToString();
        }

        private void BuildPager(int page, int totalPages, string key)
        {
            if (totalPages <= 1) { litPager.Text = ""; return; }
            Func<int, string> url = n => HttpUtility.HtmlAttributeEncode(
                ResolveUrl("~/Pages/MyOrders.aspx") + "?" + (key != "" ? "status=" + key + "&" : "") + "page=" + n);

            var sb = new StringBuilder();
            sb.Append(page > 1 ? "<a href=\"" + url(page - 1) + "\">&lsaquo;</a>" : "<span class=\"off\">&lsaquo;</span>");
            for (int i = 1; i <= totalPages; i++)
            {
                sb.Append(i == page ? "<span class=\"on\">" + i + "</span>" : "<a href=\"" + url(i) + "\">" + i + "</a>");
            }
            sb.Append(page < totalPages ? "<a href=\"" + url(page + 1) + "\">&rsaquo;</a>" : "<span class=\"off\">&rsaquo;</span>");
            litPager.Text = sb.ToString();
        }
    }
}