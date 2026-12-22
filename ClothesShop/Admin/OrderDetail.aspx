<%@ Page Title="Chi tiết đơn hàng" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="OrderDetail.aspx.cs" Inherits="ClothesShop.Admin.OrderDetail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .ao-layout { display: grid; grid-template-columns: 1fr 340px; gap: 24px; align-items: start; }
        .ao-head { display: flex; align-items: center; gap: 12px; flex-wrap: wrap; margin-bottom: 12px; }
        .ao-head h2 { margin: 0; font-size: 20px; }
        .ao-info p { margin: 0 0 6px; font-size: 14px; }
        .ao-info span { display: inline-block; min-width: 120px; color: #6B6B6B; }
        .ao-table { width: 100%; margin-top: 16px; border-collapse: collapse; }
        .ao-table th { padding-bottom: 8px; border-bottom: 1px solid #E5E5E5; text-align: left; font-size: 13px; font-weight: 500; color: #6B6B6B; }
        .ao-table td { padding: 12px 0; border-bottom: 1px solid #F0F0F0; font-size: 14px; vertical-align: top; }
        .ao-table small { display: block; color: #6B6B6B; }
        .ao-table .r { text-align: right; }
        .ao-side h2 { margin: 0 0 12px; font-size: 16px; }
        .ao-side hr { margin: 16px 0; border: 0; border-top: 1px solid #E5E5E5; }
        .ao-note { margin: 0; font-size: 14px; color: #6B6B6B; }
        .back { display: inline-block; margin-bottom: 16px; font-size: 13px; color: #6B6B6B; }
        @media (max-width: 900px) { .ao-layout { grid-template-columns: 1fr; } }
    </style>

    <div class="ad-top">
        <h1>Chi tiết đơn hàng</h1>
        <span class="ad-hello">Xin chào, <asp:Literal ID="litHello" runat="server"></asp:Literal></span>
    </div>
    <a class="back" href="<%= ResolveUrl("~/Admin/Orders.aspx") %>">&lsaquo; Quay lại danh sách đơn hàng</a>

    <asp:Label ID="lblError" runat="server" CssClass="msg-err" Visible="false"></asp:Label>

    <div class="ao-layout">
        <div class="box">
            <div class="ao-head">
                <h2><asp:Literal ID="litCode" runat="server"></asp:Literal></h2>
                <asp:Literal ID="litBadge" runat="server"></asp:Literal>
            </div>
            <div class="ao-info"><asp:Literal ID="litInfo" runat="server"></asp:Literal></div>

            <table class="ao-table">
                <thead><tr><th>Sản phẩm</th><th class="r">Giá</th><th class="r">SL</th><th class="r">Thành tiền</th></tr></thead>
                <tbody><asp:Literal ID="litLines" runat="server"></asp:Literal></tbody>
            </table>

            <div style="margin-top:16px">
                <div class="sum-row"><span>Tạm tính</span><span><asp:Literal ID="litSub" runat="server"></asp:Literal></span></div>
                <div class="sum-row"><span>Phí vận chuyển</span><span><asp:Literal ID="litShip" runat="server"></asp:Literal></span></div>
                <div class="sum-row total"><span>Tổng cộng</span><span><asp:Literal ID="litTotal" runat="server"></asp:Literal></span></div>
            </div>
        </div>

        <div class="box ao-side">
            <h2>Cập nhật trạng thái</h2>

            <asp:Panel ID="pnlShip" runat="server" Visible="false">
                <asp:Button ID="btnShip" runat="server" Text="Chuyển sang Đang giao" CssClass="btn btn-block"
                    OnClientClick="return confirm('Chuyển đơn này sang Đang giao?');" OnClick="btnShip_Click" />
                <hr />
                <div class="fld">
                    <label for="txtReason">Lý do hủy (bắt buộc khi hủy)</label>
                    <asp:TextBox ID="txtReason" runat="server" ClientIDMode="Static" TextMode="MultiLine" placeholder="Nhập lý do hủy"></asp:TextBox>
                    <span class="err" id="errReason"></span>
                </div>
                <asp:Button ID="btnCancel" runat="server" Text="Hủy đơn" CssClass="btn btn-outline btn-block"
                    OnClientClick="return checkCancel();" OnClick="btnCancel_Click" />
                <p class="ao-note" style="margin-top:12px">Hủy đơn sẽ cộng lại tồn kho.</p>
            </asp:Panel>

                       <asp:Panel ID="pnlDone" runat="server" Visible="false">
                <p class="ao-note" style="margin-bottom:12px"><asp:Literal ID="litDoneNote" runat="server"></asp:Literal></p>
                <asp:Button ID="btnDone" runat="server" Text="Đánh dấu hoàn thành" CssClass="btn btn-block"
                    OnClientClick="return confirm('Đơn này đã giao xong?');" OnClick="btnDone_Click" />
            </asp:Panel>

            <asp:Panel ID="pnlFinal" runat="server" Visible="false">
                <p class="ao-note">Đơn hàng đã ở trạng thái cuối, không thể đổi nữa.</p>
            </asp:Panel>
        </div>
    </div>

    <script>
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