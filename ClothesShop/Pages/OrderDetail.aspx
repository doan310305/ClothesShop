<%@ Page Title="Chi tiết đơn hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OrderDetail.aspx.cs" Inherits="ClothesShop.Pages.OrderDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .od-head { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; margin-bottom: 24px; }
        .od-head h1 { margin: 0; font-size: 26px; }
        .od-layout { display: grid; grid-template-columns: 1fr 340px; gap: 32px; align-items: start; }
        .od-info p { margin: 0 0 8px; font-size: 14px; }
        .od-info span { display: inline-block; min-width: 110px; color: #6B6B6B; }
        .od-table { width: 100%; border-collapse: collapse; }
        .od-table th { padding-bottom: 10px; border-bottom: 1px solid #E5E5E5; text-align: left; font-size: 13px; font-weight: 500; color: #6B6B6B; }
        .od-table td { padding: 14px 0; border-bottom: 1px solid #F0F0F0; font-size: 14px; vertical-align: top; }
        .od-table small { display: block; color: #6B6B6B; }
        .od-table .r { text-align: right; }
        .od-wrap { overflow-x: auto; }
        .od-act h2 { margin: 0 0 12px; font-size: 16px; }
        @media (max-width: 900px) { .od-layout { grid-template-columns: 1fr; } }
    </style>

    <main class="container">
        <div class="crumb">
            <a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> /
            <a href="<%= ResolveUrl("~/Pages/MyOrders.aspx") %>">Đơn hàng của tôi</a> / Chi tiết
        </div>

        <div class="od-head" style="margin-top:8px">
            <h1>Đơn hàng <asp:Literal ID="litCode" runat="server"></asp:Literal></h1>
            <asp:Literal ID="litBadge" runat="server"></asp:Literal>
        </div>

        <asp:Label ID="lblError" runat="server" CssClass="msg-err" Visible="false"></asp:Label>

        <div class="od-layout">
            <div class="box od-wrap">
                <table class="od-table">
                    <thead><tr><th>Sản phẩm</th><th class="r">Giá</th><th class="r">SL</th><th class="r">Thành tiền</th></tr></thead>
                    <tbody><asp:Literal ID="litLines" runat="server"></asp:Literal></tbody>
                </table>
            </div>

            <div>
                <div class="box od-info" style="margin-bottom:16px">
                    <asp:Literal ID="litInfo" runat="server"></asp:Literal>
                </div>
                <div class="summary">
                    <div class="sum-row"><span>Tạm tính</span><span><asp:Literal ID="litSub" runat="server"></asp:Literal></span></div>
                    <div class="sum-row"><span>Phí vận chuyển</span><span><asp:Literal ID="litShip" runat="server"></asp:Literal></span></div>
                    <div class="sum-row total"><span>Tổng cộng</span><span><asp:Literal ID="litTotal" runat="server"></asp:Literal></span></div>
                </div>

                <asp:Panel ID="pnlReceive" runat="server" Visible="false" CssClass="od-act" Style="margin-top:16px">
                    <asp:Button ID="btnReceive" runat="server" Text="Đã nhận hàng" CssClass="btn btn-block"
                        OnClientClick="return confirm('Xác nhận bạn đã nhận được hàng?');" OnClick="btnReceive_Click" />
                </asp:Panel>

                <asp:Panel ID="pnlCancel" runat="server" Visible="false" CssClass="box od-act" Style="margin-top:16px">
                    <h2>Hủy đơn hàng</h2>
                    <div class="fld">
                        <label for="txtReason">Lý do hủy</label>
                        <asp:TextBox ID="txtReason" runat="server" ClientIDMode="Static" TextMode="MultiLine" placeholder="Ví dụ: đặt nhầm size"></asp:TextBox>
                        <span class="err" id="errReason"></span>
                    </div>
                    <asp:Button ID="btnCancel" runat="server" Text="Hủy đơn" CssClass="btn btn-outline btn-block"
                        OnClientClick="return checkCancel();" OnClick="btnCancel_Click" />
                </asp:Panel>
            </div>
        </div>
    </main>

    <script>
        // Bắt buộc nhập lý do và hỏi xác nhận trước khi hủy
        function checkCancel() {
            var r = document.getElementById("txtReason").value.trim();
            if (r === "") {
                document.getElementById("errReason").textContent = "Vui lòng nhập lý do hủy";
                return false;
            }
            document.getElementById("errReason").textContent = "";
            return confirm("Bạn chắc chắn muốn hủy đơn hàng này?");
        }
    </script>
</asp:Content>