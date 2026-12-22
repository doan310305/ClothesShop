<%@ Page Title="Quản lý đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="ClothesShop.Admin.Orders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="ad-top">
        <h1>Quản lý đơn hàng</h1>
        <span class="ad-hello">Xin chào, <asp:Literal ID="litHello" runat="server"></asp:Literal></span>
    </div>

       <div class="filters">
        <input type="text" id="txtSearch" placeholder="Tìm mã đơn hoặc tên khách..." />
        <label class="date-f">Từ ngày <input type="date" id="dateFrom" /></label>
        <label class="date-f">Đến ngày <input type="date" id="dateTo" /></label>
        <button type="button" class="btn btn-outline btn-sm" id="btnClearDate">Xóa lọc ngày</button>
    </div>

    <div class="tab-bar" id="tabs">
        <button type="button" class="on" data-status="">Tất cả</button>
        <button type="button" data-status="Chờ xử lý">Chờ xử lý</button>
        <button type="button" data-status="Đang giao">Đang giao</button>
        <button type="button" data-status="Hoàn thành">Hoàn thành</button>
        <button type="button" data-status="Đã hủy">Đã hủy</button>
    </div>

    <div class="tbl-wrap">
        <table class="tbl">
            <thead>
                <tr><th>Mã đơn</th><th>Khách hàng</th><th>Ngày đặt</th><th>Tổng tiền</th><th>Trạng thái</th><th>Hành động</th></tr>
            </thead>
            <tbody id="tbody"><asp:Literal ID="litRows" runat="server"></asp:Literal></tbody>
        </table>
        <p class="empty-note" id="emptyBox" style="display:none">Không có đơn hàng phù hợp.</p>
    </div>
    <div class="pager" id="pager"></div>

    <script src="<%= ResolveUrl("~/Scripts/admin-table.js") %>"></script>
    <script>
        initTable({ rows: "#tbody tr", pager: "pager", empty: "emptyBox", pageSize: 10, search: "txtSearch", tabs: "tabs", from: "dateFrom", to: "dateTo", clear: "btnClearDate" });
    </script>
</asp:Content>