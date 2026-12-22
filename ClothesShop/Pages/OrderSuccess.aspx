<%@ Page Title="Đặt hàng thành công" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderSuccess.aspx.cs" Inherits="ClothesShop.Pages.OrderSuccess" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .ok-box { max-width: 520px; margin: 48px auto; text-align: center; }
        .ok-icon { display: inline-flex; align-items: center; justify-content: center; width: 56px; height: 56px; border-radius: 50%; background: #ECFDF3; color: #027A48; font-size: 28px; }
        .ok-box h1 { margin: 16px 0 8px; font-size: 24px; }
        .ok-code { margin: 16px 0; padding: 14px; border-radius: 8px; background: #F5F5F5; font-size: 18px; font-weight: 700; }
        .ok-box p { color: #6B6B6B; }
        .ok-btns { display: flex; gap: 12px; justify-content: center; margin-top: 24px; flex-wrap: wrap; }
    </style>
    <main class="container">
        <div class="ok-box">
            <div class="ok-icon">&#10003;</div>
            <h1>Đặt hàng thành công</h1>
            <p>Cảm ơn bạn đã mua hàng. Mã đơn hàng của bạn:</p>
            <div class="ok-code"><asp:Literal ID="litCode" runat="server"></asp:Literal></div>
            <p>Tổng thanh toán: <b><asp:Literal ID="litTotal" runat="server"></asp:Literal></b> (<asp:Literal ID="litPay" runat="server"></asp:Literal>)</p>
            <div class="ok-btns">
                <a class="btn" href="<%= ResolveUrl("~/Pages/MyOrders.aspx") %>">Xem đơn hàng của tôi</a>
                <a class="btn btn-outline" href="<%= ResolveUrl("~/Pages/Products.aspx") %>">Tiếp tục mua sắm</a>
            </div>
        </div>
    </main>
</asp:Content>