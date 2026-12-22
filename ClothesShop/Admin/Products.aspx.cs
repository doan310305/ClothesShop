using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Admin
{
    public partial class Products : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Title = "Quản lý sản phẩm | LetDoIt Admin";

            if (Request.QueryString["msg"] == "saved") litMsg.Text = "<div class=\"msg-ok\">Đã lưu sản phẩm.</div>";

            // Danh mục: để lọc và để hiện tên
            var catName = new Dictionary<string, string>();
            var sbc = new StringBuilder("<option value=\"\">Danh mục: Tất cả</option>");
            foreach (string[] c in DataStore.ReadAll("categories.txt"))
            {
                if (c.Length < 2) continue;
                catName[c[0].Trim()] = c[1];
                sbc.Append("<option value=\"" + HttpUtility.HtmlAttributeEncode(c[0].Trim()) + "\">" + HttpUtility.HtmlEncode(c[1]) + "</option>");
            }
            litCats.Text = sbc.ToString();

            // Bảng sản phẩm (mới nhất trước). Dòng: id|tên|danh mục|giá|tồn|size|màu|ảnh|trạng thái|mô tả|ngày tạo
            var sb = new StringBuilder();
            foreach (string[] p in DataStore.ReadAll("products.txt").Where(x => x.Length >= 9).OrderByDescending(x => ShopHelper.ToInt(x[0])))
            {
                int stock = ShopHelper.ToInt(p[4]);
                string badge;
                if (p[8].Trim() != "selling") badge = "<span class=\"badge b-pending\">Ngừng bán</span>";
                else if (stock <= 0) badge = "<span class=\"badge b-cancel\">Hết hàng</span>";
                else if (stock <= 10) badge = "<span class=\"badge b-ship\">Sắp hết</span>";
                else badge = "<span class=\"badge b-done\">Còn hàng</span>";

                string cat;
                if (!catName.TryGetValue(p[2].Trim(), out cat)) cat = "";

                sb.Append("<tr data-q=\"" + HttpUtility.HtmlAttributeEncode(p[1]) + "\" data-cat=\"" + HttpUtility.HtmlAttributeEncode(p[2].Trim()) + "\">");
                sb.Append("<td><div class=\"cell-prod\"><div class=\"thumb\">" + ShopHelper.ImageHtml(p[7], p[1]) + "</div>" + HttpUtility.HtmlEncode(p[1]) + "</div></td>");
                sb.Append("<td>" + HttpUtility.HtmlEncode(cat) + "</td>");
                sb.Append("<td>" + ShopHelper.Money(ShopHelper.ToInt(p[3])) + "</td>");
                sb.Append("<td>" + stock + "</td>");
                sb.Append("<td>" + badge + "</td>");
                sb.Append("<td><a href=\"" + ResolveUrl("~/Admin/ProductEdit.aspx?id=" + p[0]) + "\"><b>Sửa</b></a></td>");
                sb.Append("</tr>");
            }
            litRows.Text = sb.ToString();
        }
    }
}