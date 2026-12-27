<%@ Page Title="Sản phẩm" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ProductEdit.aspx.cs" Inherits="ClothesShop.Admin.ProductEdit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pe-layout { display: grid; grid-template-columns: minmax(0, 1fr) minmax(240px, 30%); gap: 24px; align-items: start; }
        .pe-row { display: grid; grid-template-columns: repeat(2, minmax(0, 1fr)); gap: 16px; }
        .fld select { width: 100%; height: 44px; padding: 0 12px; border: 1px solid #E5E5E5; border-radius: 8px; background: #F5F5F5; font-family: inherit; font-size: 14px; }
        .fld .hint { display: block; margin-top: 4px; font-size: 12px; color: #6B6B6B; }
        .pe-btns { display: flex; gap: 12px; margin-top: 16px; }
        .pe-btns .btn { min-width: 120px; }
        .pe-imgs { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; margin-bottom: 12px; }
        .pe-imgs figure { margin: 0; font-size: 12px; }
        .pe-imgs .im { aspect-ratio: 1 / 1; border-radius: 8px; background: #F5F5F5; overflow: hidden; }
        .pe-imgs img { width: 100%; height: 100%; object-fit: cover; }
        .pe-imgs label { display: block; margin-top: 4px; color: #D92D20; cursor: pointer; }
        .pe-prev { display: grid; grid-template-columns: repeat(3, 1fr); gap: 8px; margin-top: 12px; }
        .pe-prev img { width: 100%; aspect-ratio: 1 / 1; object-fit: cover; border-radius: 8px; }
        @media (max-width: 1100px) { .pe-layout { grid-template-columns: minmax(0, 1fr); } }
                @media (max-width: 560px) {
            .pe-row { grid-template-columns: minmax(0, 1fr); gap: 0; }
            .pe-imgs, .pe-prev { grid-template-columns: repeat(2, minmax(0, 1fr)); }
            .pe-btns { flex-wrap: wrap; }
            .pe-btns .btn { flex: 1 1 120px; }
        }
    </style>

    <div class="ad-top">
        <h1><asp:Literal ID="litHeading" runat="server"></asp:Literal></h1>
        <span class="ad-hello">Xin chào, <asp:Literal ID="litHello" runat="server"></asp:Literal></span>
    </div>

    <asp:Label ID="lblError" runat="server" CssClass="msg-err" Visible="false"></asp:Label>

    <div class="pe-layout">
        <div class="box">
            <div class="fld">
                <label for="txtName">Tên sản phẩm</label>
                <asp:TextBox ID="txtName" runat="server" ClientIDMode="Static" placeholder="Ví dụ: Áo sơ mi Oxford"></asp:TextBox>
                <span class="err" id="errName"></span>
            </div>
            <div class="pe-row">
                <div class="fld">
                    <label for="ddlCat">Danh mục</label>
                    <asp:DropDownList ID="ddlCat" runat="server" ClientIDMode="Static"></asp:DropDownList>
                    <asp:TextBox ID="txtNewCat" runat="server" ClientIDMode="Static" placeholder="Hoặc nhập tên danh mục mới" style="margin-top:8px"></asp:TextBox>
                    <span class="hint">Muốn danh mục khác thì nhập tên mới ở đây, hệ thống tự tạo.</span>
                    <asp:FileUpload ID="fuCatImage" runat="server" ClientIDMode="Static" accept="image/png,image/jpeg" style="margin-top:8px" />
                    <span class="hint">Ảnh cho danh mục mới (PNG/JPG, tối đa 2MB, không bắt buộc).</span>
                    <span class="err" id="errCat"></span>
                </div>
                <div class="fld">
                    <label for="txtStock">Số lượng tồn</label>
                    <asp:TextBox ID="txtStock" runat="server" ClientIDMode="Static" placeholder="0"></asp:TextBox>
                    <span class="err" id="errStock"></span>
                </div>
            </div>
            <div class="pe-row">
                <div class="fld">
                    <label for="txtPrice">Giá bán (đ)</label>
                    <asp:TextBox ID="txtPrice" runat="server" ClientIDMode="Static" placeholder="199000"></asp:TextBox>
                    <span class="err" id="errPrice"></span>
                </div>
                <div class="fld">
                    <label for="ddlStatus">Trạng thái</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" ClientIDMode="Static">
                        <asp:ListItem Value="selling" Text="Đang bán"></asp:ListItem>
                        <asp:ListItem Value="stopped" Text="Ngừng bán"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="pe-row">
                <div class="fld">
                    <label for="txtSizes">Size có sẵn</label>
                    <asp:TextBox ID="txtSizes" runat="server" ClientIDMode="Static" placeholder="S,M,L,XL"></asp:TextBox>
                    <span class="hint">Chỉ dùng chữ: S,M,L,XL,Free (ngăn cách bằng dấu phẩy). Size dạng số sẽ bị bỏ.</span>
                </div>
                <div class="fld">
                    <label for="txtColors">Màu sắc</label>
                    <asp:TextBox ID="txtColors" runat="server" ClientIDMode="Static" placeholder="Đen,Trắng"></asp:TextBox>
                </div>
            </div>
            <div class="fld">
                <label for="txtOldPrice">Giá cũ (đ) - chỉ nhập khi sản phẩm đang giảm giá</label>
                <asp:TextBox ID="txtOldPrice" runat="server" ClientIDMode="Static" placeholder="Ví dụ: 249000 (không bắt buộc)"></asp:TextBox>
                <span class="hint">Phải lớn hơn giá bán. Khách sẽ thấy giá cũ gạch ngang và giá mới màu đỏ.</span>
                <span class="err" id="errOldPrice"></span>
            </div>
            <div class="fld">
                <label for="txtDesc">Mô tả</label>
                <asp:TextBox ID="txtDesc" runat="server" ClientIDMode="Static" TextMode="MultiLine" placeholder="Nhập mô tả sản phẩm"></asp:TextBox>
            </div>


        </div>

        <div class="box">
            <h2 style="margin:0 0 12px;font-size:15px">Ảnh sản phẩm</h2>
            <asp:Literal ID="litCurrent" runat="server"></asp:Literal>
            <asp:FileUpload ID="fuImages" runat="server" ClientIDMode="Static" AllowMultiple="true" accept="image/png,image/jpeg" />
            <span class="hint" style="display:block;margin-top:6px;font-size:12px;color:#6B6B6B">PNG hoặc JPG, tối đa 2MB mỗi ảnh. Khi sửa, bạn có thể chọn thêm ảnh và giữ ảnh cũ. Bấm Lưu sản phẩm để cập nhật.</span>
            <span class="err" id="errImg" style="display:block;font-size:12px;color:#D92D20"></span>
            <div class="pe-prev" id="preview"></div>
        </div>
    </div>
            <div class="pe-btns">
                <asp:Button ID="btnSave" runat="server" Text="Lưu sản phẩm" CssClass="btn"
                    OnClientClick="return validateProduct();" OnClick="btnSave_Click" />
                <a class="btn btn-outline" href="<%= ResolveUrl("~/Admin/Products.aspx") %>">Hủy</a>
            </div>

    <script>
        var MAX_SIZE = 2 * 1024 * 1024;

        // Xem trước ảnh vừa chọn bằng FileReader
        document.getElementById("fuImages").addEventListener("change", function () {
            var box = document.getElementById("preview");
            box.innerHTML = "";
            Array.prototype.forEach.call(this.files, function (f) {
                if (f.type !== "image/jpeg" && f.type !== "image/png") return;
                var reader = new FileReader();
                reader.onload = function (e) {
                    var img = document.createElement("img");
                    img.src = e.target.result;
                    img.alt = "Ảnh xem trước";
                    box.appendChild(img);
                };
                reader.readAsDataURL(f);
            });
        });

        // Kiểm tra phía client, server vẫn kiểm tra lại
        function validateProduct() {
            var ok = true;
            function err(id, msg) { document.getElementById(id).textContent = msg; if (msg) ok = false; }

            err("errName", document.getElementById("txtName").value.trim() === "" ? "Vui lòng nhập tên sản phẩm" : "");
            err("errCat", (document.getElementById("ddlCat").value === "" && document.getElementById("txtNewCat").value.trim() === "") ? "Vui lòng chọn danh mục hoặc nhập danh mục mới" : "");

            var price = document.getElementById("txtPrice").value.trim();
            err("errPrice", (/^\d+$/.test(price) && parseInt(price, 10) > 0) ? "" : "Giá phải là số lớn hơn 0");

            var stock = document.getElementById("txtStock").value.trim();
            err("errStock", /^\d+$/.test(stock) ? "" : "Tồn kho phải là số nguyên từ 0 trở lên");

            var oldp = document.getElementById("txtOldPrice").value.trim();
            err("errOldPrice", (oldp === "" || (/^\d+$/.test(oldp) && parseInt(oldp, 10) > parseInt(price, 10))) ? "" : "Giá cũ phải là số lớn hơn giá bán");

            var imgMsg = "";
            Array.prototype.forEach.call(document.getElementById("fuImages").files, function (f) {
                if (f.type !== "image/jpeg" && f.type !== "image/png") imgMsg = "Chỉ nhận ảnh JPG hoặc PNG";
                else if (f.size > MAX_SIZE) imgMsg = "Mỗi ảnh tối đa 2MB";
            });
            var cf = document.getElementById("fuCatImage").files[0];
            if (cf && cf.type !== "image/jpeg" && cf.type !== "image/png") imgMsg = "Ảnh danh mục chỉ nhận JPG hoặc PNG";
            else if (cf && cf.size > MAX_SIZE) imgMsg = "Ảnh danh mục tối đa 2MB";
            err("errImg", imgMsg);

            return ok;
        }
    </script>
</asp:Content>