using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class ProductDetail : System.Web.UI.Page
    {
        private string[] prod;          // dòng dữ liệu của sản phẩm đang xem
        private int productId;
        private string[] sizes, colors;
        protected int StockNumber = 0;  // dùng trong JS

        protected void Page_Load(object sender, EventArgs e)
        {
            // ----- 1. Đọc id từ QueryString, sai thì về danh sách -----
            if (!int.TryParse(Request.QueryString["id"], out productId))
            {
                Response.Redirect("~/Pages/Products.aspx");
                return;
            }

            // Đọc thẳng từ file để tồn kho luôn mới nhất
            List<string[]> all = DataStore.ReadAll("products.txt");
            prod = all.FirstOrDefault(p => p.Length >= 9 && p[0].Trim() == productId.ToString());
            if (prod == null || prod[8].Trim() != "selling")
            {
                Response.Redirect("~/Pages/Products.aspx");
                return;
            }

            // Cột: 0 id, 1 tên, 2 danh mục, 3 giá, 4 tồn, 5 size, 6 màu, 7 ảnh, 8 trạng thái, 9 mô tả
            StockNumber = ToInt(prod[4]);
            sizes = Split(prod[5]);
            colors = Split(prod[6]);
            string name = prod[1];
            string desc = prod.Length > 9 ? prod[9] : "";

            // SEO
            Title = name + " | LetDoIt";
            string shortDesc = desc.Length > 150 ? desc.Substring(0, 150) : desc;
            Page.MetaDescription = name + ". " + shortDesc;

            BuildInfo(name, desc);
            BuildGallery(name);
            BuildOptions();
            BuildRelated(all);

            // Vừa thêm vào giỏ xong thì hiện thông báo
            if (!IsPostBack && Request.QueryString["added"] == "1") pnlOk.Visible = true;

            // Nút yêu thích
            if (Session["UserId"] != null && IsWished()) btnWish.Text = "Đã yêu thích";

            if (StockNumber < 1)
            {
                btnAdd.Enabled = false;
                btnAdd.Text = "Hết hàng";
            }
        }

        // ---------- Tên, giá, mô tả, đường dẫn ----------
        private void BuildInfo(string name, string desc)
        {
            string cat = prod[2].Trim();
            string catName = "Sản phẩm";
            List<string[]> cats = Application["Categories"] as List<string[]>;
            if (cats == null) cats = DataStore.ReadAll("categories.txt");
            foreach (string[] c in cats)
            {
                if (c.Length >= 2 && c[0].Trim() == cat) catName = c[1];
            }

            litCrumb.Text = "<a href=\"" + ResolveUrl("~/Pages/Products.aspx?cat=" + cat) + "\">" + HttpUtility.HtmlEncode(catName) + "</a> / "
                            + HttpUtility.HtmlEncode(name);
            litName.Text = HttpUtility.HtmlEncode(name);
			litPrice.Text = ShopHelper.PriceHtml(prod);
			litDesc.Text = HttpUtility.HtmlEncode(desc);
            litStock.Text = StockNumber > 0 ? "Còn " + StockNumber + " sản phẩm" : "<strong style=\"color:#D92D20\">Hết hàng</strong>";
        }

        // ---------- Ảnh lớn và ảnh nhỏ ----------
        private void BuildGallery(string name)
        {
            string[] imgs = Split(prod[7]);
            string alt = HttpUtility.HtmlAttributeEncode(name);

            if (imgs.Length == 0)
            {
                litMain.Text = "<div class=\"no-img\">Chưa có ảnh</div>";
                return;
            }

            litMain.Text = "<img id=\"bigImg\" src=\"" + ImgUrl(imgs[0]) + "\" alt=\"" + alt + "\" />";

            if (imgs.Length > 1)
            {
                var sb = new StringBuilder();
                for (int i = 0; i < imgs.Length; i++)
                {
                    sb.Append("<button type=\"button\" class=\"" + (i == 0 ? "on" : "") + "\" data-src=\"" + ImgUrl(imgs[i]) + "\">"
                              + "<img src=\"" + ImgUrl(imgs[i]) + "\" alt=\"" + alt + " - ảnh " + (i + 1) + "\" /></button>");
                }
                litThumbs.Text = sb.ToString();
            }
        }

        // ---------- Nút chọn size và màu ----------
        private void BuildOptions()
        {
            pnlSize.Visible = sizes.Length > 0;
            pnlColor.Visible = colors.Length > 0;
            litSizes.Text = Chips(sizes);
            litColors.Text = Chips(colors);
        }

        private string Chips(string[] values)
        {
            var sb = new StringBuilder();
            foreach (string v in values)
            {
                string t = HttpUtility.HtmlAttributeEncode(v);
                sb.Append("<button type=\"button\" data-v=\"" + t + "\">" + HttpUtility.HtmlEncode(v) + "</button>");
            }
            return sb.ToString();
        }

        // ---------- Sản phẩm liên quan: cùng danh mục, bỏ chính nó, lấy 4 cái ----------
        private void BuildRelated(List<string[]> all)
        {
            var related = all.Where(p => p.Length >= 9 && p[8].Trim() == "selling"
                                         && p[2].Trim() == prod[2].Trim() && p[0].Trim() != prod[0].Trim())
                             .OrderByDescending(p => ToInt(p[0])).Take(4).ToList();

            var vn = new CultureInfo("vi-VN");
            var sb = new StringBuilder();
            foreach (string[] p in related)
            {
                string pname = HttpUtility.HtmlEncode(p[1]);
                string link = ResolveUrl("~/Pages/ProductDetail.aspx?id=" + p[0]);
                string[] im = Split(p[7]);
                string thumb = im.Length == 0
                    ? "<div class=\"no-img\">Chưa có ảnh</div>"
                    : "<img src=\"" + ImgUrl(im[0]) + "\" alt=\"" + pname + "\" />";

                sb.Append("<div class=\"product-card\">");
                sb.Append("<a href=\"" + link + "\"><div class=\"product-thumb\">" + thumb + "</div></a>");
                sb.Append("<div class=\"product-name\">" + pname + "</div>");
                sb.Append("<div class=\"product-price\">" + ToInt(p[3]).ToString("N0", vn) + "đ</div>");
                sb.Append("<a class=\"btn\" href=\"" + link + "\">Xem chi tiết</a>");
                sb.Append("</div>");
            }
            if (sb.Length == 0) sb.Append("<p style=\"grid-column:1/-1;color:#6B6B6B\">Chưa có sản phẩm liên quan.</p>");
            litRelated.Text = sb.ToString();
        }

        // ---------- Bấm Thêm vào giỏ ----------
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string size = hfSize.Value.Trim();
            string color = hfColor.Value.Trim();
            int qty;
            if (!int.TryParse(hfQty.Value, out qty)) qty = 0;

            // Server kiểm tra lại toàn bộ
            if (StockNumber < 1) { ShowMsg("Sản phẩm đã hết hàng."); return; }
            if (sizes.Length > 0 && !sizes.Contains(size, StringComparer.OrdinalIgnoreCase)) { ShowMsg("Vui lòng chọn size."); return; }
            if (colors.Length > 0 && !colors.Contains(color, StringComparer.OrdinalIgnoreCase)) { ShowMsg("Vui lòng chọn màu sắc."); return; }
            if (sizes.Length == 0) size = "";
            if (colors.Length == 0) color = "";
            if (qty < 1) { ShowMsg("Số lượng phải từ 1 trở lên."); return; }

            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null) cart = new List<CartItem>();

            // Tổng số lượng của sản phẩm này trong giỏ (mọi size, màu) không vượt tồn kho
            int inCart = cart.Where(c => c.ProductId == productId).Sum(c => c.Qty);
            if (inCart + qty > StockNumber)
            {
                int left = Math.Max(0, StockNumber - inCart);
                ShowMsg("Chỉ còn " + StockNumber + " sản phẩm, trong giỏ bạn đã có " + inCart + ". Bạn thêm tối đa " + left + " nữa.");
                return;
            }

            // Cùng sản phẩm, size, màu thì cộng dồn
            CartItem same = cart.FirstOrDefault(c => c.ProductId == productId
                && string.Equals(c.Size, size, StringComparison.OrdinalIgnoreCase)
                && string.Equals(c.Color, color, StringComparison.OrdinalIgnoreCase));
            if (same != null) same.Qty += qty;
            else cart.Add(new CartItem { ProductId = productId, Size = size, Color = color, Qty = qty });

            Session["Cart"] = cart;
            Response.Redirect("~/Pages/ProductDetail.aspx?id=" + productId + "&added=1");
        }

        // ---------- Bấm Yêu thích ----------
        protected void btnWish_Click(object sender, EventArgs e)
        {
            // Phải đăng nhập mới dùng được
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            string uid = Convert.ToString(Session["UserId"]);
            lock (DataStore.Lock)
            {
                // Mỗi dòng wishlist.txt: id khách|id sản phẩm
                List<string[]> rows = DataStore.ReadAll("wishlist.txt");
                int removed = rows.RemoveAll(r => r.Length >= 2 && r[0] == uid && r[1] == productId.ToString());
                if (removed > 0)
                {
                    DataStore.WriteAll("wishlist.txt", rows);   // bấm lần nữa thì bỏ yêu thích
                    btnWish.Text = "Yêu thích";
                }
                else
                {
                    DataStore.AppendLine("wishlist.txt", uid + "|" + productId);
                    btnWish.Text = "Đã yêu thích";
                }
            }
        }

        private bool IsWished()
        {
            string uid = Convert.ToString(Session["UserId"]);
            return DataStore.ReadAll("wishlist.txt").Any(r => r.Length >= 2 && r[0] == uid && r[1] == productId.ToString());
        }

        // ---------- Hàm hỗ trợ ----------
        private void ShowMsg(string text)
        {
            litServerMsg.Text = HttpUtility.HtmlEncode(text);
        }

        private string ImgUrl(string img)
        {
            return img.StartsWith("/") ? ResolveUrl("~" + img) : ResolveUrl("~/images/products/" + img);
        }

        private string[] Split(string s)
        {
            return s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x != "").ToArray();
        }

        private int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }
    }
}