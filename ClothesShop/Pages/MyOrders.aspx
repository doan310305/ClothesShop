<%@ Page Title="Đơn hàng của tôi" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyOrders.aspx.cs" Inherits="ClothesShop.Pages.MyOrders" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .acc-layout { display: grid; grid-template-columns: 200px 1fr; gap: 32px; }
        .acc-menu a { display: block; padding: 10px 12px; margin-bottom: 4px; border-radius: 8px; color: #6B6B6B; }
        .acc-menu a.on { background: #F5F5F5; color: #111111; font-weight: 600; }
        .tabs { display: flex; gap: 20px; margin-bottom: 20px; border-bottom: 1px solid #E5E5E5; overflow-x: auto; }
        .tabs a { padding: 10px 0; color: #6B6B6B; white-space: nowrap; border-bottom: 2px solid transparent; }
        .tabs a.on { color: #111111; font-weight: 600; border-bottom-color: #111111; }
        .ord { display: flex; align-items: center; justify-content: space-between; gap: 16px; margin-bottom: 12px; padding: 16px 20px; border: 1px solid #E5E5E5; border-radius: 8px; }
        .ord-code { font-weight: 600; }
        .ord-date { font-size: 13px; color: #6B6B6B; }
        .ord-right { display: flex; align-items: center; gap: 16px; }
        .ord-total { font-weight: 600; }
        .empty { padding: 48px 0; text-align: center; color: #6B6B6B; }
        .pager { display: flex; justify-content: center; gap: 8px; margin-top: 24px; }
        .pager a, .pager span { min-width: 32px; height: 32px; padding: 0 8px; display: inline-flex; align-items: center; justify-content: center; border: 1px solid #E5E5E5; border-radius: 8px; font-size: 13px; }
        .pager span.on { background: #111111; border-color: #111111; color: #fff; }
        .pager span.off { color: #C8C8C8; }
        @media (max-width: 768px) {
            .acc-layout { grid-template-columns: 1fr; gap: 16px; }
            .acc-menu { display: flex; gap: 8px; }
            .ord { flex-direction: column; align-items: flex-start; }
            .ord-right { width: 100%; justify-content: space-between; }
        }
    </style>

    <main class="container">
        <div class="crumb"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> / Tài khoản</div>
        <h1 class="page-title">Tài khoản của tôi</h1>

        <div class="acc-layout">
            <nav class="acc-menu">
                <a class="on" href="<%= ResolveUrl("~/Pages/MyOrders.aspx") %>">Đơn hàng của tôi</a>
                <a href="<%= ResolveUrl("~/Pages/Logout.aspx") %>">Đăng xuất</a>
            </nav>
            <section>
                <div class="tabs"><asp:Literal ID="litTabs" runat="server"></asp:Literal></div>
                <asp:Literal ID="litOrders" runat="server"></asp:Literal>
                <div class="pager"><asp:Literal ID="litPager" runat="server"></asp:Literal></div>
            </section>
        </div>
    </main>
</asp:Content>