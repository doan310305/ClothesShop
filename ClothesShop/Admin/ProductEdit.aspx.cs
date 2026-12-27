using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;

namespace ClothesShop.Admin
{
    public partial class ProductEdit : System.Web.UI.Page
    {
        private int editId = 0;
        private string[] existing = null;   // null nghĩa là đang thêm mới

        protected void Page_Load(object sender, EventArgs e)
        {
            // Có id trên địa chỉ thì là sửa; id sai thì về danh sách
            string idRaw = Request.QueryString["id"];
            if (!string.IsNullOrEmpty(idRaw))
            {
                if (!int.TryParse(idRaw, out editId)) { Response.Redirect("~/Admin/Products.aspx"); return; }
                existing = DataStore.ReadAll("products.txt").FirstOrDefault(p => p.Length >= 9 && p[0].Trim() == editId.ToString());
                if (existing == null) { Response.Redirect("~/Admin/Products.aspx"); return; }
            }

            litHeading.Text = existing == null ? "Thêm sản phẩm" : "Sửa sản phẩm";
            Title = litHeading.Text + " | LetDoIt Admin";
            litHello.Text = HttpUtility.HtmlEncode(Convert.ToString(Session["Name"]));

            if (!IsPostBack)
            {
                ddlCat.Items.Add(new System.Web.UI.WebControls.ListItem("Chọn danh mục", ""));
                foreach (string[] c in DataStore.ReadAll("categories.txt"))
                {
                    if (c.Length >= 2) ddlCat.Items.Add(new System.Web.UI.WebControls.ListItem(c[1], c[0].Trim()));
                }
                if (existing != null) FillForm();
            }
            ShowCurrentImages();
        }

        private void FillForm()
        {
            txtOldPrice.Text = existing.Length > 11 ? existing[11] : "";
            txtName.Text = existing[1];
            var li = ddlCat.Items.FindByValue(existing[2].Trim());
            if (li != null) li.Selected = true;
            txtPrice.Text = existing[3];
            txtStock.Text = existing[4];
            txtSizes.Text = existing[5];
            txtColors.Text = existing[6];
            var st = ddlStatus.Items.FindByValue(existing[8].Trim());
            if (st != null) { ddlStatus.ClearSelection(); st.Selected = true; }
            txtDesc.Text = existing.Length > 9 ? existing[9] : "";
        }

        // Ảnh hiện có, mỗi ảnh có ô tick để xóa
        private void ShowCurrentImages()
        {
            if (existing == null) return;
            var sb = new StringBuilder();
            foreach (string img in Split(existing[7]))
            {
                string url = ResolveUrl("~/images/products/" + img);
                sb.Append("<figure><div class=\"im\"><img src=\"" + url + "\" alt=\"Ảnh sản phẩm\" /></div>"
                          + "<label><input type=\"checkbox\" name=\"rm\" value=\"" + HttpUtility.HtmlAttributeEncode(img) + "\" /> Xóa ảnh</label></figure>");
            }
            if (sb.Length > 0) litCurrent.Text = "<div class=\"pe-imgs\">" + sb + "</div>";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            // ----- Server kiểm tra lại -----
            string name = DataStore.Clean(txtName.Text);
            string cat = ddlCat.SelectedValue;
            int price, stock;
            if (name == "") { ShowError("Vui lòng nhập tên sản phẩm."); return; }
            string newCat = DataStore.Clean(txtNewCat.Text);
            if (cat == "" && newCat == "") { ShowError("Vui lòng chọn danh mục hoặc nhập tên danh mục mới."); return; }
            if (!int.TryParse(txtPrice.Text.Trim(), out price) || price <= 0) { ShowError("Giá phải là số lớn hơn 0."); return; }
            if (!int.TryParse(txtStock.Text.Trim(), out stock) || stock < 0) { ShowError("Tồn kho phải là số nguyên từ 0 trở lên."); return; }
            int oldPrice = 0;
            string oldRaw = txtOldPrice.Text.Trim();
            if (oldRaw != "" && (!int.TryParse(oldRaw, out oldPrice) || oldPrice <= price)) { ShowError("Giá cũ phải là số lớn hơn giá bán."); return; }
            // Kiểm tra từng ảnh tải lên: chỉ .jpg/.jpeg/.png, tối đa 2MB
            var uploads = new List<HttpPostedFile>();
            foreach (HttpPostedFile f in fuImages.PostedFiles)
            {
                if (f == null || f.ContentLength == 0) continue;
                string ext = Path.GetExtension(f.FileName).ToLower();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png") { ShowError("Chỉ nhận ảnh JPG hoặc PNG."); return; }
                if (f.ContentLength > 2 * 1024 * 1024) { ShowError("Mỗi ảnh tối đa 2MB."); return; }
                if (!HasImageSignature(f, ext)) { ShowError("Nội dung file không phải ảnh JPG hoặc PNG hợp lệ."); return; }
                uploads.Add(f);
            }
            // Ảnh của danh mục mới (không bắt buộc): chỉ .jpg/.jpeg/.png, tối đa 2MB
            HttpPostedFile catFile = null;
            if (newCat != "" && fuCatImage.HasFile)
            {
                string cext = Path.GetExtension(fuCatImage.FileName).ToLower();
                if (cext != ".jpg" && cext != ".jpeg" && cext != ".png") { ShowError("Ảnh danh mục chỉ nhận JPG hoặc PNG."); return; }
                if (fuCatImage.PostedFile.ContentLength > 2 * 1024 * 1024) { ShowError("Ảnh danh mục tối đa 2MB."); return; }
                if (!HasImageSignature(fuCatImage.PostedFile, cext)) { ShowError("Nội dung ảnh danh mục không hợp lệ."); return; }
                catFile = fuCatImage.PostedFile;
            }
            // ----- Ảnh: giữ ảnh cũ (trừ ảnh bị tick xóa) và thêm ảnh mới -----
            var images = new List<string>();
            if (existing != null)
            {
                string[] removed = Request.Form.GetValues("rm") ?? new string[0];
                images.AddRange(Split(existing[7]).Where(x => !removed.Contains(x)));
            }
            string folder = Server.MapPath("~/images/products");
            Directory.CreateDirectory(folder);
            foreach (HttpPostedFile f in uploads)
            {
                // Tên file ngẫu nhiên để không trùng
                string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(f.FileName).ToLower();
                f.SaveAs(Path.Combine(folder, fileName));
                images.Add(fileName);
            }
            // Có nhập danh mục mới thì tạo (tên đã có thì dùng lại)
            if (newCat != "")
            {
                cat = GetOrCreateCategory(newCat);
                if (catFile != null) SaveCategoryImage(cat, catFile);
            }
            // ----- Ghi products.txt -----

            string today = DateTime.Now.ToString("yyyy-MM-dd");
            lock (DataStore.Lock)
            {
                List<string[]> rows = DataStore.ReadAll("products.txt");
                int index = existing == null ? -1 : rows.FindIndex(p => p.Length >= 9 && p[0].Trim() == editId.ToString());
                string id = index >= 0 ? editId.ToString() : DataStore.NextId("products.txt").ToString();
                string created = (index >= 0 && rows[index].Length > 10) ? rows[index][10] : today;

                            String[] row = new string[] {
                    id, name, cat, price.ToString(), stock.ToString(),
                    NormSizes(txtSizes.Text), NormList(txtColors.Text), string.Join(",", images),
                    ddlStatus.SelectedValue, DataStore.Clean(txtDesc.Text), created,
                    oldPrice > 0 ? oldPrice.ToString() : "" };

                if (index >= 0) rows[index] = row; else rows.Add(row);
                DataStore.WriteAll("products.txt", rows);
            }

            // Nạp lại sản phẩm vào Application
            DataStore.LoadToApplication(Application);
            Response.Redirect("~/Admin/Products.aspx?msg=saved");
        }
        private string GetOrCreateCategory(string name)
        {
            lock (DataStore.Lock)
            {
                List<string[]> cats = DataStore.ReadAll("categories.txt");
                string[] found = cats.FirstOrDefault(c => c.Length >= 2 && string.Equals(c[1].Trim(), name, StringComparison.OrdinalIgnoreCase));
                if (found != null) return found[0].Trim();

                string id = DataStore.NextId("categories.txt").ToString();
                DataStore.AppendLine("categories.txt", id + "|" + name + "|1");
                return id;
            }
        }
        // Lưu ảnh danh mục thành images/categories/{id}.đuôi (xóa ảnh cũ của danh mục đó)
        private void SaveCategoryImage(string catId, HttpPostedFile f)
        {
            string folder = Server.MapPath("~/images/categories");
            Directory.CreateDirectory(folder);
            foreach (string old in Directory.GetFiles(folder, catId + ".*")) File.Delete(old);
            f.SaveAs(Path.Combine(folder, catId + Path.GetExtension(f.FileName).ToLower()));
        }
        private bool HasImageSignature(HttpPostedFile file, string ext)
        {
            byte[] header = new byte[8];
            int count = file.InputStream.Read(header, 0, header.Length);
            file.InputStream.Position = 0;
            if (ext == ".png")
                return count >= 8 && header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
            return count >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff;
        }

        private void ShowError(string message)
        {
            lblError.Text = HttpUtility.HtmlEncode(message);
            lblError.Visible = true;
        }

        private string[] Split(string s)
        {
            return (s ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).Where(x => x != "").ToArray();
        }

        // "S, M ,L" -> "S,M,L"
                // Size chỉ dùng chữ (S, M, L, XL, Free...), tự bỏ các size dạng số
        private string NormSizes(string s)
        {
            var list = Split(DataStore.Clean(s)).Where(x => !x.All(char.IsDigit));
            return string.Join(",", list);
        }
        private string NormList(string s)
        {
            return string.Join(",", Split(DataStore.Clean(s)));
        }
    }
}
