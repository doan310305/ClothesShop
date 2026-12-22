<%@ Page Title="Đặt hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="ClothesShop.Pages.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .co-layout { display: grid; grid-template-columns: 1fr 380px; gap: 32px; align-items: start; }
        .co-main h2 { margin: 0 0 16px; font-size: 18px; }
        .co-row { display: grid; grid-template-columns: 1fr 1fr; gap: 16px; }
        .pay { display: flex; gap: 12px; align-items: flex-start; margin-bottom: 12px; padding: 16px; border: 1px solid #E5E5E5; border-radius: 8px; cursor: pointer; }
        .pay:has(input:checked) { border: 2px solid #111111; padding: 15px; }
        .pay input { margin-top: 4px; accent-color: #111111; }
        .pay b { display: block; font-size: 14px; }
        .pay span { font-size: 13px; color: #6B6B6B; }
        .co-item { display: flex; justify-content: space-between; gap: 12px; margin-bottom: 14px; font-size: 14px; }
        .co-item small { display: block; color: #6B6B6B; }
        .co-items { margin-bottom: 16px; padding-bottom: 6px; border-bottom: 1px solid #E5E5E5; }
        @media (max-width: 900px) { .co-layout { grid-template-columns: 1fr; } }
        @media (max-width: 560px) { .co-row { grid-template-columns: 1fr; gap: 0; } }
    </style>

    <main class="container">
        <div class="crumb">
            <a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> /
            <a href="<%= ResolveUrl("~/Pages/Cart.aspx") %>">Giỏ hàng</a> / Đặt hàng
        </div>
        <h1 class="page-title">Đặt hàng</h1>

        <div class="co-layout">
            <div class="co-main">
                <h2>Thông tin giao hàng</h2>
                <asp:Label ID="lblError" runat="server" CssClass="msg-err" Visible="false"></asp:Label>

                <div class="co-row">
                    <div class="fld">
                        <label for="txtName">Họ và tên</label>
                        <asp:TextBox ID="txtName" runat="server" ClientIDMode="Static" placeholder="Nguyễn Văn A"></asp:TextBox>
                        <span class="err" id="errName"></span>
                    </div>
                    <div class="fld">
                        <label for="txtPhone">Số điện thoại</label>
                        <asp:TextBox ID="txtPhone" runat="server" ClientIDMode="Static" placeholder="0900 000 000"></asp:TextBox>
                        <span class="err" id="errPhone"></span>
                    </div>
                </div>
                <div class="fld">
                    <label for="txtAddress">Địa chỉ</label>
                    <asp:TextBox ID="txtAddress" runat="server" ClientIDMode="Static" placeholder="Số nhà, đường, phường/xã"></asp:TextBox>
                    <span class="err" id="errAddress"></span>
                </div>
                <div class="co-row">
                    <div class="fld">
                        <label for="txtCity">Tỉnh / Thành phố</label>
                        <asp:TextBox ID="txtCity" runat="server" ClientIDMode="Static" placeholder="Hà Nội"></asp:TextBox>
                    </div>
                    <div class="fld">
                        <label for="txtDistrict">Quận / Huyện</label>
                        <asp:TextBox ID="txtDistrict" runat="server" ClientIDMode="Static" placeholder="Cầu Giấy"></asp:TextBox>
                    </div>
                </div>
                <div class="fld">
                    <label for="txtNote">Ghi chú (không bắt buộc)</label>
                    <asp:TextBox ID="txtNote" runat="server" ClientIDMode="Static" placeholder="Ví dụ: giao giờ hành chính"></asp:TextBox>
                </div>

                <h2 style="margin-top:32px">Phương thức thanh toán</h2>
                <label class="pay">
                    <input type="radio" name="pay" value="COD" <%= PayChecked("COD") %> />
                    <div><b>Thanh toán khi nhận hàng (COD)</b><span>Trả tiền mặt cho người giao hàng</span></div>
                </label>
                <label class="pay">
                    <input type="radio" name="pay" value="BANK" <%= PayChecked("BANK") %> />
                    <div><b>Chuyển khoản ngân hàng</b><span>Chuyển khoản sau khi đặt hàng</span></div>
                </label>
            </div>

            <aside class="summary">
                <h2>Đơn hàng của bạn</h2>
                <div class="co-items"><asp:Literal ID="litItems" runat="server"></asp:Literal></div>
                <div class="sum-row"><span>Tạm tính</span><span><asp:Literal ID="litSub" runat="server"></asp:Literal></span></div>
                <div class="sum-row"><span>Phí vận chuyển</span><span><asp:Literal ID="litShip" runat="server"></asp:Literal></span></div>
                <div class="sum-row total"><span>Tổng cộng</span><span><asp:Literal ID="litTotal" runat="server"></asp:Literal></span></div>
                <asp:Button ID="btnOrder" runat="server" Text="Xác nhận đặt hàng" CssClass="btn btn-block"
                    OnClientClick="return validateCheckout();" OnClick="btnOrder_Click" />
            </aside>
        </div>
    </main>

    <script>
        // Kiểm tra phía client, chỉ để tiện (server vẫn kiểm tra lại)
        function validateCheckout() {
            var name = document.getElementById("txtName").value.trim();
            var phone = document.getElementById("txtPhone").value.replace(/\s/g, "");
            var addr = document.getElementById("txtAddress").value.trim();
            var ok = true;

            document.getElementById("errName").textContent = name === "" ? "Vui lòng nhập họ và tên" : "";
            if (name === "") ok = false;

            if (phone === "") { document.getElementById("errPhone").textContent = "Vui lòng nhập số điện thoại"; ok = false; }
            else if (!/^0\d{9}$/.test(phone)) { document.getElementById("errPhone").textContent = "Số điện thoại gồm 10 số, bắt đầu bằng 0"; ok = false; }
            else document.getElementById("errPhone").textContent = "";

            document.getElementById("errAddress").textContent = addr === "" ? "Vui lòng nhập địa chỉ" : "";
            if (addr === "") ok = false;

            if (!document.querySelector("input[name=pay]:checked")) { alert("Vui lòng chọn phương thức thanh toán."); ok = false; }
            return ok;
        }
    </script>
</asp:Content>