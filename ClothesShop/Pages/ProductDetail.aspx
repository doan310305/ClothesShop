<%@ Page Title="Chi tiết sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetail.aspx.cs" Inherits="ClothesShop.Pages.ProductDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pd { padding-top: 16px; }
        .crumb { font-size: 12px; color: #6B6B6B; }
        .crumb a { color: #6B6B6B; }
        .pd-layout { display: grid; grid-template-columns: 1.2fr 1fr; gap: 40px; margin-top: 24px; }

        /* Ảnh */
        .pd-main { aspect-ratio: 3 / 4; background: #F5F5F5; border-radius: 12px; overflow: hidden; }
        .pd-main img { width: 100%; height: 100%; object-fit: cover; }
        .pd-thumbs { display: grid; grid-template-columns: repeat(4, 1fr); gap: 12px; margin-top: 12px; }
        .pd-thumbs button { padding: 0; aspect-ratio: 1 / 1; border: 2px solid transparent; border-radius: 8px; background: #F5F5F5; overflow: hidden; cursor: pointer; }
        .pd-thumbs button.on { border-color: #111111; }
        .pd-thumbs img { width: 100%; height: 100%; object-fit: cover; }
        .no-img { display: flex; align-items: center; justify-content: center; width: 100%; height: 100%; color: #6B6B6B; font-size: 13px; }

        /* Thông tin */
        .pd-info h1 { margin: 0 0 12px; font-size: 28px; }
        .pd-price { margin-bottom: 16px; font-size: 22px; font-weight: 700; }
        .pd-desc { margin-bottom: 24px; color: #6B6B6B; }
        .pd-group { margin-bottom: 20px; }
        .pd-group h3 { margin: 0 0 8px; font-size: 14px; }
        .chips { display: flex; flex-wrap: wrap; gap: 8px; }
        .chips button { min-width: 44px; height: 36px; padding: 0 14px; border: 1px solid #E5E5E5; border-radius: 8px; background: #fff; font-family: inherit; font-size: 13px; cursor: pointer; }
        .chips button:hover { border-color: #111111; }
        .chips button.on { background: #111111; border-color: #111111; color: #fff; }

        .qty { display: inline-flex; align-items: center; border: 1px solid #E5E5E5; border-radius: 8px; }
        .qty button { width: 36px; height: 36px; border: 0; background: transparent; font-size: 18px; cursor: pointer; }
        .qty input { width: 48px; height: 36px; border: 0; text-align: center; font-family: inherit; font-size: 14px; }
        .qty input:focus { outline: none; }
        .stock-note { margin-left: 12px; font-size: 13px; color: #6B6B6B; }

        .pd-msg { min-height: 20px; margin-bottom: 8px; font-size: 13px; color: #D92D20; }
        .pd-ok { margin-bottom: 12px; padding: 10px 14px; border-radius: 8px; background: #ECFDF3; color: #027A48; font-size: 14px; }
        .pd-ok a { font-weight: 600; text-decoration: underline; }
        .pd-btns { display: flex; gap: 12px; }
        .pd-btns .add { flex: 1; height: 48px; border: 0; border-radius: 8px; background: #111111; color: #fff; font-family: inherit; font-size: 14px; cursor: pointer; }
        .pd-btns .add:disabled { background: #E5E5E5; color: #6B6B6B; cursor: not-allowed; }
        .pd-btns .wish { height: 48px; padding: 0 20px; border: 1px solid #111111; border-radius: 8px; background: #fff; font-family: inherit; font-size: 14px; cursor: pointer; }
        .pd-meta { margin-top: 24px; padding-top: 16px; border-top: 1px solid #E5E5E5; color: #6B6B6B; font-size: 13px; }
        .pd-meta p { margin: 0 0 6px; }

        /* Liên quan */
        .related h2 { margin: 56px 0 20px; font-size: 20px; }
        .related .product-card .btn { width: 100%; margin-top: 8px; }

        @media (max-width: 768px) {
            .pd-layout { grid-template-columns: 1fr; gap: 24px; }
            .pd-info h1 { font-size: 22px; }
        }
    </style>

    <main class="container pd">
        <div class="crumb">
            <a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> /
            <asp:Literal ID="litCrumb" runat="server"></asp:Literal>
        </div>

        <div class="pd-layout">
            <div>
                <div class="pd-main" id="mainBox"><asp:Literal ID="litMain" runat="server"></asp:Literal></div>
                <div class="pd-thumbs" id="thumbBox"><asp:Literal ID="litThumbs" runat="server"></asp:Literal></div>
            </div>

            <div class="pd-info">
                <h1><asp:Literal ID="litName" runat="server"></asp:Literal></h1>
                <div class="pd-price"><asp:Literal ID="litPrice" runat="server"></asp:Literal></div>
                <div class="pd-desc"><asp:Literal ID="litDesc" runat="server"></asp:Literal></div>

                <asp:Panel ID="pnlSize" runat="server" CssClass="pd-group">
                    <h3>Size</h3>
                    <div class="chips" id="sizeBox"><asp:Literal ID="litSizes" runat="server"></asp:Literal></div>
                </asp:Panel>
                <asp:Panel ID="pnlColor" runat="server" CssClass="pd-group">
                    <h3>Màu sắc</h3>
                    <div class="chips" id="colorBox"><asp:Literal ID="litColors" runat="server"></asp:Literal></div>
                </asp:Panel>

                <div class="pd-group">
                    <h3>Số lượng</h3>
                    <div class="qty">
                        <button type="button" id="qtyMinus" aria-label="Giảm">&minus;</button>
                        <input type="text" id="qtyInput" value="1" inputmode="numeric" />
                        <button type="button" id="qtyPlus" aria-label="Tăng">+</button>
                    </div>
                    <span class="stock-note"><asp:Literal ID="litStock" runat="server"></asp:Literal></span>
                </div>

                <asp:HiddenField ID="hfSize" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfColor" runat="server" ClientIDMode="Static" />
                <asp:HiddenField ID="hfQty" runat="server" ClientIDMode="Static" Value="1" />

                <asp:Panel ID="pnlOk" runat="server" Visible="false" CssClass="pd-ok">
                    Đã thêm vào giỏ hàng. <a href="<%= ResolveUrl("~/Pages/Cart.aspx") %>">Xem giỏ hàng</a>
                </asp:Panel>
                <div class="pd-msg" id="clientMsg"><asp:Literal ID="litServerMsg" runat="server"></asp:Literal></div>

                <div class="pd-btns">
                    <asp:Button ID="btnAdd" runat="server" Text="Thêm vào giỏ" CssClass="add"
                        OnClientClick="return checkAdd();" OnClick="btnAdd_Click" />
                    <asp:Button ID="btnWish" runat="server" Text="Yêu thích" CssClass="wish" OnClick="btnWish_Click" />
                </div>

                <div class="pd-meta">
                    <p>Giao hàng toàn quốc, 2-4 ngày.</p>
                    <p>Đổi trả miễn phí trong 7 ngày.</p>
                </div>
            </div>
        </div>

        <section class="related">
            <h2>Sản phẩm liên quan</h2>
            <div class="product-grid"><asp:Literal ID="litRelated" runat="server"></asp:Literal></div>
        </section>
    </main>

    <script>
        var MAXQTY = <%= StockNumber %>;

        var hfSize = document.getElementById("hfSize");
        var hfColor = document.getElementById("hfColor");
        var hfQty = document.getElementById("hfQty");
        var qtyInput = document.getElementById("qtyInput");
        var msg = document.getElementById("clientMsg");

        // Chọn size / màu: bấm nút thì đánh dấu nút đó và ghi giá trị vào ô ẩn gửi lên server
        function setupChips(boxId, hidden) {
            var box = document.getElementById(boxId);
            if (!box) return;
            var btns = box.querySelectorAll("button");
            btns.forEach(function (b) {
                b.addEventListener("click", function () {
                    btns.forEach(function (x) { x.classList.remove("on"); });
                    b.classList.add("on");
                    hidden.value = b.getAttribute("data-v");
                    msg.textContent = "";
                });
            });
            if (btns.length === 1) btns[0].click(); // chỉ có 1 lựa chọn thì chọn sẵn
        }
        setupChips("sizeBox", hfSize);
        setupChips("colorBox", hfColor);

        // Số lượng: tối thiểu 1, tối đa bằng tồn kho
        function setQty(n) {
            n = parseInt(n, 10);
            if (isNaN(n) || n < 1) n = 1;
            if (n > MAXQTY) n = MAXQTY;
            qtyInput.value = n;
            hfQty.value = n;
        }
        document.getElementById("qtyMinus").addEventListener("click", function () { setQty(parseInt(qtyInput.value, 10) - 1); });
        document.getElementById("qtyPlus").addEventListener("click", function () { setQty(parseInt(qtyInput.value, 10) + 1); });
        qtyInput.addEventListener("change", function () { setQty(qtyInput.value); });
        setQty(1);

        // Đổi ảnh lớn khi bấm ảnh nhỏ
        var thumbs = document.querySelectorAll("#thumbBox button");
        thumbs.forEach(function (t) {
            t.addEventListener("click", function () {
                var big = document.getElementById("bigImg");
                if (big) big.src = t.getAttribute("data-src");
                thumbs.forEach(function (x) { x.classList.remove("on"); });
                t.classList.add("on");
            });
        });

        // Kiểm tra trước khi thêm vào giỏ (server vẫn kiểm tra lại)
        function checkAdd() {
            if (document.getElementById("sizeBox") && !hfSize.value) { msg.textContent = "Vui lòng chọn size."; return false; }
            if (document.getElementById("colorBox") && !hfColor.value) { msg.textContent = "Vui lòng chọn màu sắc."; return false; }
            if (MAXQTY < 1) { msg.textContent = "Sản phẩm đã hết hàng."; return false; }
            setQty(qtyInput.value);
            return true;
        }
    </script>
</asp:Content>