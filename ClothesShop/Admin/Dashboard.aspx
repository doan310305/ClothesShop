<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="ClothesShop.Admin.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="ad-top">
        <h1>Dashboard</h1>
        <span class="ad-hello">Xin chào, <asp:Literal ID="litHello" runat="server"></asp:Literal></span>
    </div>

    <div class="stat-grid">
        <asp:Literal ID="litStats" runat="server"></asp:Literal>
    </div>

    <div class="card">
        <h2>Đơn hàng gần đây</h2>
        <asp:Literal ID="litRecent" runat="server"></asp:Literal>
    </div>
</asp:Content>