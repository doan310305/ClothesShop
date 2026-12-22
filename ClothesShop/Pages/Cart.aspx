<%@ Page Title="Giỏ hàng" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="ClothesShop.Pages.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .cart-layout { display: grid; grid-template-columns: 1fr 340px; gap: 32px; align-items: start; }
        .cart-head, .cart-row { display: grid; grid-template-columns: 1fr 110px 120px 110px 32px; gap: 16px; align-items: center; }
        .cart-head { padding-bottom: 12px; border-bottom: 1px solid #E5E5E5; font-size: 13px; color: #6B6B6B; }
        .cart-row { padding: 20px 0; border-bottom: 1px solid #E5E5E5; }
        .cart-item { display: flex; gap: 16px; align-items: center; }
        .cart-thumb { flex: none; width: 64px; height: 80px; border-radius: 8px; background: #F5F5F5; overflow: hidden; }
        .cart-thumb img { width: 100%; height: 100%; object-fit: cover; }
        .cart-name { font-weight: 600; }
        .cart-var { margin-top: 2px; font-size: 13px; color: #6B6B6B; }
        .cart-line { font-weight: 600; }
        .qty { display: inline-flex; align-items: center; border: 1px solid #E5E5E5; border-radius: 8px; }
        .qty button { width: 32px; height: 32px; border: 0; background: transparent; font-size: 16px; cursor: pointer; }
        .qty input { width: 36px; height: 32px; border: 0; background: transparent; text-align: center; font-family: inherit; font-size: 14px; }
        .cart-del { width: 32px; height: 32px; border: 0; background: transparent; color: #6B6B6B; cursor: pointer; }
        .cart-del:hover { color: #D92D20; }
        .clear-link { display: inline-block; margin-top: 16px; font-size: 13px; color: #D92D20; }
        .cart-empty { padding: 56px 0; text-align: center; color: #6B6B6B; }
        @media (max-width: 900px) {
            .cart-layout { grid-template-columns: 1fr; }
        }
        @media (max-width: 640px) {
            .cart-head { display: none; }
            .cart-row { grid-template-columns: 1fr auto; gap: 10px; }
            .cart-item { grid-column: 1 / -1; }
        }
    </style>

    <main class="container">
        <div class="crumb"><a href="<%= ResolveUrl("~/Default.aspx") %>">Trang chủ</a> / Giỏ hàng</div>
        <h1 class="page-title">Giỏ hàng</h1>

        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="cart-empty">
            <p>Giỏ hàng của bạn đang trống.</p>
            <a class="btn" href="<%= ResolveUrl("~/Pages/Products.aspx") %>">Tiếp tục mua sắm</a>
        </asp:Panel>

        <asp:Panel ID="pnlCart" runat="server">
            <div class="cart-layout">
                <div>
                    <div class="cart-head"><span>Sản phẩm</span><span>Giá</span><span>Số lượng</span><span>Tổng</span><span></span></div>
                    <div id="cartRows"><asp:Literal ID="litRows" runat="server"></asp:Literal></div>
                    <asp:LinkButton ID="btnClear" runat="server" CssClass="clear-link" OnClick="btnClear_Click"
                        OnClientClick="return confirm('Xóa tất cả sản phẩm trong giỏ hàng?');">Xóa tất cả</asp:LinkButton>
                </div>

                <aside class="summary">
                    <h2>Tóm tắt đơn hàng</h2>
                    <div class="sum-row"><span>Tạm tính</span><span id="sumSub"><asp:Literal ID="litSub" runat="server"></asp:Literal></span></div>
                    <div class="sum-row"><span>Phí vận chuyển</span><span><asp:Literal ID="litShip" runat="server"></asp:Literal></span></div>
                    <div class="sum-row total"><span>Tổng cộng</span><span id="sumTotal"><asp:Literal ID="litTotal" runat="server"></asp:Literal></span></div>
                    <asp:Literal ID="litCheckout" runat="server"></asp:Literal>
                    <a class="btn btn-outline btn-block" href="<%= ResolveUrl("~/Pages/Products.aspx") %>">Tiếp tục mua sắm</a>
                </aside>
            </div>
        </asp:Panel>
    </main>

    <script>
        var SHIP = <%= ShipFee %>;

        function fmt(n) { return n.toLocaleString("vi-VN") + "đ"; }

        // Tính lại thành tiền từng dòng và tổng ngay trên trình duyệt
        function recalc() {
            var sub = 0;
            document.querySelectorAll(".cart-row").forEach(function (row) {
                var line = parseInt(row.dataset.price, 10) * parseInt(row.querySelector(".q-input").value, 10);
                row.querySelector(".cart-line").textContent = fmt(line);
                sub += line;
            });
            document.getElementById("sumSub").textContent = fmt(sub);
            document.getElementById("sumTotal").textContent = fmt(sub + SHIP);
        }

        // Báo cho server cập nhật Session["Cart"]
        function sync(key, action, qty) {
            var fd = new FormData();
            fd.append("ajax", "1");
            fd.append("action", action);
            fd.append("key", key);
            fd.append("qty", qty);
            return fetch(location.pathname, { method: "POST", body: fd, credentials: "same-origin" });
        }

        function setQty(row, n) {
            var max = parseInt(row.dataset.max, 10);
            if (n > max) n = max;
            if (n < 1) n = 1;
            row.querySelector(".q-input").value = n;
            recalc();
            sync(row.dataset.key, "set", n);
        }

        function removeRow(row) {
            if (!confirm("Xóa sản phẩm này khỏi giỏ hàng?")) return;
            sync(row.dataset.key, "del", 0).then(function () {
                row.remove();
                if (!document.querySelector(".cart-row")) location.reload();
                else recalc();
            });
        }

        document.getElementById("cartRows").addEventListener("click", function (e) {
            var btn = e.target.closest("button");
            if (!btn) return;
            var row = btn.closest(".cart-row");
            var q = parseInt(row.querySelector(".q-input").value, 10);
            if (btn.classList.contains("q-plus")) setQty(row, q + 1);
            else if (btn.classList.contains("q-minus")) { if (q <= 1) removeRow(row); else setQty(row, q - 1); }
            else if (btn.classList.contains("cart-del")) removeRow(row);
        });
    </script>
</asp:Content>