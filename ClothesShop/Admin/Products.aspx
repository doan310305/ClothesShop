<%@ Page Title="Quản lý sản phẩm" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="ClothesShop.Admin.Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="ad-top">
        <h1>Quản lý sản phẩm</h1>
        <a class="btn" href="<%= ResolveUrl("~/Admin/ProductEdit.aspx") %>">+ Thêm sản phẩm</a>
    </div>

    <asp:Literal ID="litMsg" runat="server"></asp:Literal>

    <div class="filters">
        <input type="text" id="txtSearch" placeholder="Tìm theo tên sản phẩm..." />
        <select id="selCat"><asp:Literal ID="litCats" runat="server"></asp:Literal></select>
    </div>

    <div class="tbl-wrap">
        <table class="tbl">
            <thead>
                <tr><th>Sản phẩm</th><th>Danh mục</th><th>Giá</th><th>Tồn kho</th><th>Trạng thái</th><th>Hành động</th></tr>
            </thead>
            <tbody id="tbody"><asp:Literal ID="litRows" runat="server"></asp:Literal></tbody>
        </table>
        <p class="empty-note" id="emptyBox" style="display:none">Không có sản phẩm phù hợp.</p>
    </div>
    <div class="pager" id="pager"></div>

    <script src="<%= ResolveUrl("~/Scripts/admin-table.js") %>"></script>
    <script>
        initTable({ rows: "#tbody tr", pager: "pager", empty: "emptyBox", pageSize: 10, search: "txtSearch", cat: "selCat" });
    </script>
</asp:Content>