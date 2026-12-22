<%@ Page Title="Sản phẩm" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="ClothesShop.Pages.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .pl { padding-top: 16px; }
        .crumb { font-size: 12px; color: #6B6B6B; }
        .crumb a { color: #6B6B6B; }
        .pl h1 { margin: 8px 0 24px; font-size: 28px; }
        .pl-layout { display: grid; grid-template-columns: 200px 1fr; gap: 32px; }

        /* Cột lọc */
        .f-group { margin-bottom: 24px; }
        .f-group h3 { margin: 0 0 10px; font-size: 14px; }
        .f-list a { display: block; padding: 4px 0; color: #6B6B6B; }
        .f-list a.on { color: #111111; font-weight: 600; }
        .f-chips { display: flex; flex-wrap: wrap; gap: 8px; }
        .f-chips a { padding: 6px 12px; border: 1px solid #E5E5E5; border-radius: 8px; font-size: 13px; }
        .f-chips a.on { background: #111111; border-color: #111111; color: #fff; }
        .f-clear { display: inline-block; font-size: 13px; color: #D92D20; }

        /* Thanh trên */
        .toolbar { display: flex; align-items: center; justify-content: space-between; gap: 12px; margin-bottom: 16px; flex-wrap: wrap; }
        .toolbar .count { font-size: 13px; color: #6B6B6B; }
        .toolbar .tools { display: flex; gap: 8px; }
        .toolbar input, .toolbar select { height: 36px; padding: 0 12px; border: 1px solid #E5E5E5; border-radius: 8px; font-family: inherit; font-size: 13px; background: #fff; }
        .toolbar input:focus, .toolbar select:focus { outline: none; border-color: #111111; }

        /* Lưới 3 cột */
        .pl .product-grid { grid-template-columns: repeat(3, 1fr); }
        .pl .product-card .btn { width: 100%; margin-top: 8px; }
        .btn-disabled { background: #E5E5E5; border-color: #E5E5E5; color: #6B6B6B; cursor: not-allowed; }
        .no-img { display: flex; align-items: center; justify-content: center; width: 100%; height: 100%; color: #6B6B6B; font-size: 12px; }
        .empty { padding: 48px 0; text-align: center; color: #6B6B6B; }

        /* Phân trang */
        .pager { display: flex; justify-content: center; gap: 8px; margin-top: 32px; }
        .pager a, .pager span { min-width: 32px; height: 32px; padding: 0 8px; display: inline-flex; align-items: center; justify-content: center; border: 1px solid #E5E5E5; border-radius: 8px; font-size: 13px; }
        .pager span.on { background: #111111; border-color: #111111; color: #fff; }
        .pager span.off { color: #C8C8C8; }

        @media (max-width: 768px) {
            .pl-layout { grid-template-columns: 1fr; gap: 16px; }
            .pl .product-grid { grid-template-columns: repeat(2, 1fr); gap: 16px; }
            .toolbar .tools { width: 100%; }
            .toolbar input { flex: 1; min-width: 0; }
        }
    </style>

    <main class="container pl">
        <div class="crumb">
            <a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> / <asp:Literal ID="litCrumb" runat="server"></asp:Literal>
        </div>
        <h1><asp:Literal ID="litTitle" runat="server"></asp:Literal></h1>

        <div class="pl-layout">
            <aside>
                <asp:Literal ID="litFilters" runat="server"></asp:Literal>
            </aside>

            <section>
                <div class="toolbar">
                    <span class="count"><asp:Literal ID="litCount" runat="server"></asp:Literal></span>
                    <div class="tools">
                        <input type="text" id="txtSearch" placeholder="Tìm sản phẩm..." value="<%= HttpUtility.HtmlAttributeEncode(CurrentQ) %>" />
                        <select id="selSort"><asp:Literal ID="litSort" runat="server"></asp:Literal></select>
                    </div>
                </div>

                <div class="product-grid">
                    <asp:Literal ID="litProducts" runat="server"></asp:Literal>
                </div>

                <div class="pager">
                    <asp:Literal ID="litPager" runat="server"></asp:Literal>
                </div>
            </section>
        </div>
    </main>

    <script>
        // Đổi một tham số trên địa chỉ rồi tải lại trang (các bộ lọc khác được giữ nguyên, về trang 1)
        function goParam(key, val) {
            var u = new URL(window.location.href);
            if (val) u.searchParams.set(key, val); else u.searchParams.delete(key);
            u.searchParams.delete("page");
            window.location.href = u.toString();
        }

        // Ô tìm kiếm: bấm Enter để tìm
        document.getElementById("txtSearch").addEventListener("keydown", function (e) {
            if (e.key === "Enter") goParam("q", this.value.trim());
        });

        // Đổi cách sắp xếp
        document.getElementById("selSort").addEventListener("change", function () {
            goParam("sort", this.value);
        });
    </script>
</asp:Content>