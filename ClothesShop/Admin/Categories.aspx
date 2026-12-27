<%@ Page Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" %>
<%@ Import Namespace="ClothesShop" %>
<%@ Import Namespace="System.Linq" %>
<%@ Import Namespace="System.IO" %>
<%@ Import Namespace="System.Web" %>
<%@ Import Namespace="System.Text" %>

<script runat="server">
    private string EditId { get { return Request.QueryString["id"] ?? ""; } }

    protected void Page_Load(object sender, EventArgs e)
    {
        Title = "Quản lý danh mục | LetDoIt Admin";
        if (!IsPostBack)
        {
            if (EditId != "")
            {
                var row = DataStore.ReadAll("categories.txt").FirstOrDefault(c => c.Length >= 3 && c[0].Trim() == EditId);
                if (row == null) { Response.Redirect("Categories.aspx"); return; }
                txtName.Text = row[1];
                chkVisible.Checked = row[2].Trim() == "1";
            }
            else chkVisible.Checked = true;
        }
        btnDelete.Visible = EditId != "";
        RenderCategories();
    }

    private void RenderCategories()
    {
        var products = DataStore.ReadAll("products.txt");
        var sb = new StringBuilder();
        foreach (var c in DataStore.ReadAll("categories.txt").Where(x => x.Length >= 3))
        {
            string id = c[0].Trim();
            int count = products.Count(p => p.Length >= 3 && p[2].Trim() == id);
            string image = ShopHelper.CategoryImageUrl(id);
            sb.Append("<tr><td>");
            if (image != "") sb.Append("<img src=\"" + HttpUtility.HtmlAttributeEncode(image) + "\" alt=\"\" style=\"width:56px;height:56px;object-fit:cover;border-radius:8px;margin-right:10px;vertical-align:middle\" />");
            sb.Append(HttpUtility.HtmlEncode(c[1]) + "</td><td>" + count + "</td><td>" + (c[2].Trim() == "1" ? "Hiển thị" : "Ẩn") + "</td>");
            sb.Append("<td><a href=\"Categories.aspx?id=" + HttpUtility.UrlEncode(id) + "\">Sửa</a></td></tr>");
        }
        litRows.Text = sb.Length == 0 ? "<tr><td colspan=\"4\">Chưa có danh mục.</td></tr>" : sb.ToString();
    }

    private void ErrorMessage(string message)
    {
        lblMessage.Text = HttpUtility.HtmlEncode(message);
        lblMessage.CssClass = "msg-err";
    }

    private bool IsImage(HttpPostedFile file)
    {
        string ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (file.ContentLength > 2 * 1024 * 1024) return false;
        byte[] header = new byte[8];
        int n = file.InputStream.Read(header, 0, header.Length);
        file.InputStream.Position = 0;
        bool jpg = n >= 3 && header[0] == 0xff && header[1] == 0xd8 && header[2] == 0xff;
        bool png = n >= 8 && header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        return (jpg && (ext == ".jpg" || ext == ".jpeg")) || (png && ext == ".png");
    }

    protected void SaveCategory(object sender, EventArgs e)
    {
        string name = DataStore.Clean(txtName.Text);
        if (name == "") { ErrorMessage("Vui lòng nhập tên danh mục."); return; }
        if (fuImage.HasFile && !IsImage(fuImage.PostedFile)) { ErrorMessage("Ảnh phải là JPG hoặc PNG, tối đa 2MB."); return; }
        lock (DataStore.Lock)
        {
            var cats = DataStore.ReadAll("categories.txt");
            var row = cats.FirstOrDefault(c => c.Length >= 3 && c[0].Trim() == EditId);
            if (EditId != "" && row == null) { ErrorMessage("Không tìm thấy danh mục."); return; }
            if (cats.Any(c => c.Length >= 2 && c[0].Trim() != EditId && String.Equals(c[1].Trim(), name, StringComparison.OrdinalIgnoreCase)))
            { ErrorMessage("Tên danh mục đã tồn tại."); return; }
            string id = row == null ? DataStore.NextId("categories.txt").ToString() : row[0].Trim();
            if (fuImage.HasFile)
            {
                string folder = Server.MapPath("~/images/categories");
                Directory.CreateDirectory(folder);
                string ext = Path.GetExtension(fuImage.FileName).ToLowerInvariant();
                string destination = Path.Combine(folder, id + ext);
                fuImage.PostedFile.SaveAs(destination);
                foreach (string old in Directory.GetFiles(folder, id + ".*"))
                    if (!String.Equals(old, destination, StringComparison.OrdinalIgnoreCase)) File.Delete(old);
            }
            if (row == null) cats.Add(new string[] { id, name, chkVisible.Checked ? "1" : "0" });
            else { row[1] = name; row[2] = chkVisible.Checked ? "1" : "0"; }
            DataStore.WriteAll("categories.txt", cats);
        }
        DataStore.LoadToApplication(Application);
        Response.Redirect("Categories.aspx?msg=saved");
    }

    protected void DeleteCategory(object sender, EventArgs e)
    {
        if (EditId == "") return;
        lock (DataStore.Lock)
        {
            var cats = DataStore.ReadAll("categories.txt");
            var row = cats.FirstOrDefault(c => c.Length >= 3 && c[0].Trim() == EditId);
            if (row == null) { ErrorMessage("Không tìm thấy danh mục."); return; }
            if (DataStore.ReadAll("products.txt").Any(p => p.Length >= 3 && p[2].Trim() == EditId))
            { ErrorMessage("Danh mục còn sản phẩm. Hãy chuyển sản phẩm sang danh mục khác trước khi xóa."); return; }
            cats.Remove(row);
            DataStore.WriteAll("categories.txt", cats);
            int numericId;
            if (Int32.TryParse(EditId, out numericId) && numericId > 0)
            {
                string folder = Server.MapPath("~/images/categories");
                if (Directory.Exists(folder))
                    foreach (string ext in new[] { ".jpg", ".jpeg", ".png", ".webp" })
                    {
                        string path = Path.Combine(folder, numericId.ToString() + ext);
                        if (File.Exists(path)) File.Delete(path);
                    }
            }
        }
        DataStore.LoadToApplication(Application);
        Response.Redirect("Categories.aspx?msg=deleted");
    }
</script>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="ad-top"><h1>Quản lý danh mục</h1><a class="btn btn-outline" href="Categories.aspx">+ Thêm danh mục</a></div>
    <% if (Request.QueryString["msg"] == "saved") { %><div class="msg-ok">Đã lưu danh mục.</div><% } %>
    <% if (Request.QueryString["msg"] == "deleted") { %><div class="msg-ok">Đã xóa danh mục.</div><% } %>
    <asp:Label ID="lblMessage" runat="server" />
    <div class="tbl-wrap category-table">
        <table class="tbl">
            <thead><tr><th>Danh mục</th><th>Sản phẩm</th><th>Trạng thái</th><th>Hành động</th></tr></thead>
            <tbody><asp:Literal ID="litRows" runat="server" /></tbody>
        </table>
    </div>
    <div class="box category-form" style="margin-top:24px">
        <h2><%= EditId == "" ? "Thêm danh mục" : "Sửa danh mục" %></h2>
        <div class="fld"><label for="txtName">Tên danh mục</label><asp:TextBox ID="txtName" runat="server" ClientIDMode="Static" /></div>
        <div class="fld"><label for="fuImage">Ảnh danh mục</label><asp:FileUpload ID="fuImage" runat="server" ClientIDMode="Static" accept="image/jpeg,image/png" /><span class="hint">JPG hoặc PNG, tối đa 2MB. Chọn ảnh mới để thay ảnh hiện tại.</span></div>
        <div class="fld"><asp:CheckBox ID="chkVisible" runat="server" Text=" Hiển thị danh mục" /></div>
        <asp:Button ID="btnSave" runat="server" Text="Lưu danh mục" CssClass="btn" OnClick="SaveCategory" />
        <asp:Button ID="btnDelete" runat="server" Text="Xóa danh mục" CssClass="btn btn-outline" OnClick="DeleteCategory" OnClientClick="return confirm('Bạn có chắc muốn xóa danh mục này?');" />
    </div>
</asp:Content>
