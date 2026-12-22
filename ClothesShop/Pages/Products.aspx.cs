using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class Products : System.Web.UI.Page
    {
        private const int PageSize = 9;
        protected string CurrentQ = "";

        // Các tham số lọc hiện tại (chỉ chứa tham số có giá trị)
        private Dictionary<string, string> cur = new Dictionary<string, string>();

        protected void Page_Load(object sender, EventArgs e)
        {
            // ----- 1. Đọc tham số trên URL (Request.QueryString) và kiểm tra hợp lệ -----
            string q = Param("q");
            string cat = Param("cat");
            string size = Param("size");
            string price = Param("price");
            string color = Param("color");
            string sort = Param("sort");
            int page;
            if (!int.TryParse(Param("page"), out page) || page < 1) page = 1;

            int dummy;
            if (cat != "" && !int.TryParse(cat, out dummy)) cat = "";
            if (price != "u300" && price != "300-600" && price != "o600") price = "";
            if (sort != "price_asc" && sort != "price_desc" && sort != "name") sort = "new";

            if (q != "") cur["q"] = q;
            if (cat != "") cur["cat"] = cat;
            if (size != "") cur["size"] = size;
            if (price != "") cur["price"] = price;
            if (color != "") cur["color"] = color;
            if (sort != "new") cur["sort"] = sort;
            CurrentQ = q;

            // ----- 2. Lấy dữ liệu từ Application -----
            List<string[]> all = Application["Products"] as List<string[]>;
            if (all == null) all = DataStore.ReadAll("products.txt");
            List<string[]> cats = Application["Categories"] as List<string[]>;
            if (cats == null) cats = DataStore.ReadAll("categories.txt");

            // Chỉ lấy sản phẩm đang bán
            var selling = all.Where(p => p.Length >= 9 && p[8].Trim() == "selling").ToList();

            // ----- 3. Lọc theo thứ tự: từ khóa, danh mục, size, giá, màu -----
            IEnumerable<string[]> list = selling;
            if (q != "")
            {
                string nq = Plain(q);
                list = list.Where(p => Plain(p[1]).Contains(nq));
            }
            if (cat != "") list = list.Where(p => p[2].Trim() == cat);
            if (size != "") list = list.Where(p => Split(p[5]).Contains(size, StringComparer.OrdinalIgnoreCase));
            if (price != "") list = list.Where(p => InPrice(ToInt(p[3]), price));
            if (color != "") list = list.Where(p => Split(p[6]).Contains(color, StringComparer.OrdinalIgnoreCase));

            // ----- 4. Sắp xếp -----
            if (sort == "price_asc") list = list.OrderBy(p => ToInt(p[3]));
            else if (sort == "price_desc") list = list.OrderByDescending(p => ToInt(p[3]));
            else if (sort == "name") list = list.OrderBy(p => p[1], StringComparer.Create(new CultureInfo("vi-VN"), true));
            else list = list.OrderByDescending(p => ToInt(p[0])); // mới nhất = id lớn nhất

            var result = list.ToList();

            // ----- 5. Cắt trang -----
            int total = result.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)PageSize));
            if (page > totalPages) page = totalPages;
            var items = result.Skip((page - 1) * PageSize).Take(PageSize).ToList();

            // ----- 6. Hiển thị -----
            string catName = "Tất cả sản phẩm";
            foreach (string[] c in cats)
            {
                if (c.Length >= 2 && c[0].Trim() == cat) catName = c[1];
            }
            string pageTitle = catName + (page > 1 ? " - Trang " + page : "");
            Title = pageTitle + " | LetDoIt";
            Page.MetaDescription = "Xem " + catName.ToLower() + " tại LetDoIt: thời trang nam nữ tối giản, chất liệu tốt, giá hợp lý.";
            litCrumb.Text = HttpUtility.HtmlEncode(catName);
            litTitle.Text = HttpUtility.HtmlEncode(catName);
            litCount.Text = "Hiển thị " + total + " sản phẩm";

            BuildFilters(cats, selling, cat, size, price, color);
            BuildSort(sort);
            BuildProducts(items);
            BuildPager(page, totalPages);
        }

        // ---------- Cột lọc bên trái ----------
        private void BuildFilters(List<string[]> cats, List<string[]> selling, string cat, string size, string price, string color)
        {
            var sb = new StringBuilder();

            // Danh mục
            sb.Append("<div class=\"f-group\"><h3>Danh mục</h3><div class=\"f-list\">");
            sb.Append(Link(Url("cat", ""), "Tất cả", cat == ""));
            foreach (string[] c in cats)
            {
                if (c.Length < 3 || c[2].Trim() != "1") continue;
                bool on = cat == c[0].Trim();
                sb.Append(Link(Url("cat", on ? "" : c[0].Trim()), HttpUtility.HtmlEncode(c[1]), on));
            }
            sb.Append("</div></div>");

            // Size (lấy từ dữ liệu sản phẩm)
            var sizes = selling.SelectMany(p => Split(p[5])).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (sizes.Count > 0)
            {
                sb.Append("<div class=\"f-group\"><h3>Size</h3><div class=\"f-chips\">");
                foreach (string s in sizes)
                {
                    bool on = string.Equals(size, s, StringComparison.OrdinalIgnoreCase);
                    sb.Append(Link(Url("size", on ? "" : s), HttpUtility.HtmlEncode(s), on));
                }
                sb.Append("</div></div>");
            }

            // Khoảng giá
            sb.Append("<div class=\"f-group\"><h3>Giá</h3><div class=\"f-list\">");
            string[,] prices = { { "u300", "Dưới 300.000đ" }, { "300-600", "300.000đ - 600.000đ" }, { "o600", "Trên 600.000đ" } };
            for (int i = 0; i < 3; i++)
            {
                bool on = price == prices[i, 0];
                sb.Append(Link(Url("price", on ? "" : prices[i, 0]), prices[i, 1], on));
            }
            sb.Append("</div></div>");

            // Màu
            var colors = selling.SelectMany(p => Split(p[6])).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            if (colors.Count > 0)
            {
                sb.Append("<div class=\"f-group\"><h3>Màu</h3><div class=\"f-chips\">");
                foreach (string c in colors)
                {
                    bool on = string.Equals(color, c, StringComparison.OrdinalIgnoreCase);
                    sb.Append(Link(Url("color", on ? "" : c), HttpUtility.HtmlEncode(c), on));
                }
                sb.Append("</div></div>");
            }

            // Nút xóa bộ lọc
            if (cur.Count > 0)
            {
                sb.Append("<a class=\"f-clear\" href=\"" + ResolveUrl("~/Pages/Products.aspx") + "\">Xóa bộ lọc</a>");
            }

            litFilters.Text = sb.ToString();
        }

        private void BuildSort(string sort)
        {
            string[,] opts = { { "new", "Sắp xếp: Mới nhất" }, { "price_asc", "Giá tăng dần" }, { "price_desc", "Giá giảm dần" }, { "name", "Tên A-Z" } };
            var sb = new StringBuilder();
            for (int i = 0; i < 4; i++)
            {
                sb.Append("<option value=\"" + opts[i, 0] + "\"" + (sort == opts[i, 0] ? " selected" : "") + ">" + opts[i, 1] + "</option>");
            }
            litSort.Text = sb.ToString();
        }

        // ---------- Lưới sản phẩm ----------
        private void BuildProducts(List<string[]> items)
        {
            var vn = new CultureInfo("vi-VN");
            var sb = new StringBuilder();

            foreach (string[] p in items)
            {
                string name = HttpUtility.HtmlEncode(p[1]);
                string link = ResolveUrl("~/Pages/ProductDetail.aspx?id=" + p[0]);
                string price = ToInt(p[3]).ToString("N0", vn) + "đ";

                // Ảnh đầu tiên trong cột ảnh, trống thì hiện ô xám
                string img = p[7].Split(',')[0].Trim();
                string thumb;
                if (img == "")
                {
                    thumb = "<div class=\"no-img\">Chưa có ảnh</div>";
                }
                else
                {
                    string url = img.StartsWith("/") ? ResolveUrl("~" + img) : ResolveUrl("~/images/products/" + img);
                    thumb = "<img src=\"" + url + "\" alt=\"" + name + "\" />";
                }

                string button = ToInt(p[4]) > 0
                    ? "<a class=\"btn\" href=\"" + link + "\">Thêm vào giỏ</a>"
                    : "<span class=\"btn btn-disabled\">Hết hàng</span>";

                sb.Append("<div class=\"product-card\">");
                sb.Append("<a href=\"" + link + "\"><div class=\"product-thumb\">" + thumb + "</div></a>");
                sb.Append("<div class=\"product-name\">" + name + "</div>");
				sb.Append("<div class=\"product-price\">" + ShopHelper.PriceHtml(p) + "</div>");
				sb.Append(button);
                sb.Append("</div>");
            }

            if (sb.Length == 0)
            {
                sb.Append("<p class=\"empty\" style=\"grid-column:1/-1\">Không tìm thấy sản phẩm phù hợp.</p>");
            }
            litProducts.Text = sb.ToString();
        }

        // ---------- Phân trang ----------
        private void BuildPager(int page, int totalPages)
        {
            if (totalPages <= 1) { litPager.Text = ""; return; }

            var sb = new StringBuilder();
            sb.Append(page > 1 ? "<a href=\"" + Enc(UrlPage(page - 1)) + "\">&lsaquo;</a>" : "<span class=\"off\">&lsaquo;</span>");
            for (int i = 1; i <= totalPages; i++)
            {
                if (i == page) sb.Append("<span class=\"on\">" + i + "</span>");
                else sb.Append("<a href=\"" + Enc(UrlPage(i)) + "\">" + i + "</a>");
            }
            sb.Append(page < totalPages ? "<a href=\"" + Enc(UrlPage(page + 1)) + "\">&rsaquo;</a>" : "<span class=\"off\">&rsaquo;</span>");
            litPager.Text = sb.ToString();
        }

        // ---------- Hàm hỗ trợ ----------
        private string Param(string key)
        {
            string v = Request.QueryString[key];
            return v == null ? "" : v.Trim();
        }

        private string Link(string url, string text, bool on)
        {
            return "<a" + (on ? " class=\"on\"" : "") + " href=\"" + Enc(url) + "\">" + text + "</a>";
        }

        // Tạo địa chỉ mới: đổi 1 tham số, bỏ tham số page (về trang 1)
        private string Url(string key, string value)
        {
            var d = new Dictionary<string, string>(cur);
            d.Remove("page");
            if (string.IsNullOrEmpty(value)) d.Remove(key); else d[key] = value;
            return Query(d);
        }

        private string UrlPage(int n)
        {
            var d = new Dictionary<string, string>(cur);
            if (n > 1) d["page"] = n.ToString(); else d.Remove("page");
            return Query(d);
        }

        private string Query(Dictionary<string, string> d)
        {
            string baseUrl = ResolveUrl("~/Pages/Products.aspx");
            if (d.Count == 0) return baseUrl;
            return baseUrl + "?" + string.Join("&", d.Select(kv => kv.Key + "=" + HttpUtility.UrlEncode(kv.Value)));
        }

        private string Enc(string s) { return HttpUtility.HtmlAttributeEncode(s); }

        private string[] Split(string s)
        {
            return s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToArray();
        }

        private bool InPrice(int p, string range)
        {
            if (range == "u300") return p < 300000;
            if (range == "300-600") return p >= 300000 && p <= 600000;
            return p > 600000;
        }

        private int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        // Bỏ dấu tiếng Việt và chữ hoa để tìm kiếm "ao so mi" ra "Áo sơ mi"
        private string Plain(string s)
        {
            string d = s.ToLowerInvariant().Replace("đ", "d").Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (char c in d)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            return sb.ToString();
        }
    }
}