<%@ Page Title="Hỗ trợ" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Support.aspx.cs" Inherits="ClothesShop.Pages.Support" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .sp-wrap { max-width: 900px; margin: 0 auto; padding-bottom: 24px; }
        .sp-img { margin-top: 8px; text-align: center; }
        .sp-img img { max-width: 100%; height: auto; border-radius: 12px; border: 1px solid #E5E5E5; }
        .sp-empty { padding: 64px 16px; border-radius: 12px; background: #F5F5F5; text-align: center; color: #6B6B6B; }
    </style>

    <main class="container">
        <div class="crumb">
            <a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> / Hỗ trợ / <asp:Literal ID="litCrumb" runat="server"></asp:Literal>
        </div>
        <div class="sp-wrap">
            <h1 class="page-title"><asp:Literal ID="litTitle" runat="server"></asp:Literal></h1>
            <div class="sp-img"><asp:Literal ID="litImage" runat="server"></asp:Literal></div>
        </div>
    </main>
</asp:Content>