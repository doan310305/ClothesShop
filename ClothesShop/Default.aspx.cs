using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // SEO: tiêu đề và mô tả riêng cho trang
            Title = "LetDoIt - Thời trang nam nữ tối giản";
            Page.MetaDescription = "Thời trang nam nữ tối giản, chất liệu tốt, giá hợp lý. Miễn phí đổi trả trong 7 ngày.";

            BuildBanner();
            BuildCategories();
            BuildProducts();
        }

        // Banner: mỗi slide có chữ riêng. Nếu có file images/banner1.jpg, banner2.jpg... thì dùng làm ảnh nền
        private void BuildBanner()
        {
            string[,] slides = {
                { "Bộ sưu tập đông 2026", "Tối giản mỗi ngày", "Áo thun, sơ mi, khoác nhẹ chất liệu tốt, dễ phối. Miễn phí đổi trả trong 7 ngày." },
                { "Hàng mới về", "Gọn gàng cho đi làm", "Những món cơ bản dễ mặc, dễ phối, hợp đi làm và đi chơi." },
                { "Ưu đãi cuối năm", "Giảm đến 30%", "Áp dụng cho áo khoác và phụ kiện đến hết 31/12." }
            };

            var sb = new StringBuilder();
            for (int i = 0; i < slides.GetLength(0); i++)
            {
                string style = "";
                string rel = "~/images/banner" + (i + 1) + ".jpg";
                if (File.Exists(Server.MapPath(rel)))
                {
                    style = " style=\"background-image:linear-gradient(90deg,rgba(255,255,255,.88),rgba(255,255,255,0) 70%),url('" + ResolveUrl(rel) + "')\"";
                }

                // Slide đầu dùng thẻ h1, các slide sau dùng h2 (mỗi trang chỉ có một h1)
                string tag = i == 0 ? "h1" : "h2";
                sb.Append("<div class=\"hero-slide\"" + style + ">");
                sb.Append("<p class=\"hero-tag\">" + HttpUtility.HtmlEncode(slides[i, 0]) + "</p>");
                sb.Append("<" + tag + " class=\"hero-title\">" + HttpUtility.HtmlEncode(slides[i, 1]) + "</" + tag + ">");
                sb.Append("<p class=\"hero-sub\">" + HttpUtility.HtmlEncode(slides[i, 2]) + "</p>");
                sb.Append("<div class=\"hero-btns\">");
                sb.Append("<a class=\"btn\" href=\"" + ResolveUrl("~/Pages/Products.aspx") + "\">Mua ngay</a>");
                sb.Append("<a class=\"btn btn-outline\" href=\"" + ResolveUrl("~/Pages/Products.aspx?sort=new") + "\">Xem bộ sưu tập</a>");
                sb.Append("</div></div>");
            }
            litBanner.Text = sb.ToString();
        }

        // Danh mục lấy từ Application (dòng: id|tên|hiển thị)
        // Danh mục lấy từ Application (dòng: id|tên|hiển thị)
        // Danh mục lấy từ Application (dòng: id|tên|hiển thị). Ảnh ở images/categories/{id}
        private void BuildCategories()
        {
            List<string[]> cats = Application["Categories"] as List<string[]>;
            if (cats == null) cats = DataStore.ReadAll("categories.txt");

            var sb = new StringBuilder();
            foreach (string[] c in cats)
            {
                if (c.Length < 3 || c[2].Trim() != "1") continue; // chỉ hiện danh mục đang bật

                string cls = "cat-card";
                string style = "";
                string url = ShopHelper.CategoryImageUrl(c[0].Trim());
                if (url != "")
                {
                    cls += " has-img";
                    // lớp đen mờ phía dưới để chữ trắng luôn đọc được
                    style = " style=\"background-image:linear-gradient(to top,rgba(0,0,0,.55),rgba(0,0,0,0) 60%),url('" + url + "')\"";
                }

                sb.Append("<a class=\"" + cls + "\"" + style + " href=\"" + ResolveUrl("~/Pages/Products.aspx?cat=" + c[0].Trim()) + "\">"
                          + HttpUtility.HtmlEncode(c[1]) + "</a>");
            }
            litCategories.Text = sb.ToString();
        }
        // 8 sản phẩm mới nhất đang bán (dòng: id|tên|danh mục|giá|tồn|size|màu|ảnh|trạng thái|mô tả|ngày tạo)
        private void BuildProducts()
        {
            List<string[]> products = Application["Products"] as List<string[]>;
            if (products == null) products = DataStore.ReadAll("products.txt");

            var list = new List<string[]>();
            foreach (string[] p in products)
            {
                if (p.Length >= 9 && p[8].Trim() == "selling") list.Add(p);
            }

            // Mới nhất trước = id lớn trước
            list = list.OrderByDescending(p => ToInt(p[0])).Take(8).ToList();

            var vn = new CultureInfo("vi-VN");
            var sb = new StringBuilder();
            foreach (string[] p in list)
            {
                string name = HttpUtility.HtmlEncode(p[1]);
                string link = ResolveUrl("~/Pages/ProductDetail.aspx?id=" + p[0]);
                string price = ToInt(p[3]).ToString("N0", vn) + "đ";

                // Ảnh đầu tiên trong cột ảnh; trống thì hiện ô xám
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

                sb.Append("<div class=\"product-card\">");
                sb.Append("<a href=\"" + link + "\"><div class=\"product-thumb\">" + thumb + "</div></a>");
                sb.Append("<div class=\"product-name\">" + name + "</div>");
                sb.Append("<div class=\"product-price\">" + ShopHelper.PriceHtml(p) + "</div>");
                sb.Append("<a class=\"btn\" href=\"" + link + "\">Thêm vào giỏ</a>");
                sb.Append("</div>");
            }

            if (sb.Length == 0) sb.Append("<p>Chưa có sản phẩm nào.</p>");
            litProducts.Text = sb.ToString();
        }

        private int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }
    }
}