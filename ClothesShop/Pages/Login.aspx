<%@ Page Title="Đăng nhập" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ClothesShop.Pages.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .log-wrap { display: flex; justify-content: center; padding: 40px 16px; }
        .log-card { width: 100%; max-width: 440px; border: 1px solid #E5E5E5; border-radius: 12px; padding: 32px; background: #fff; }
        .log-card h1 { margin: 0 0 4px; font-size: 24px; color: #111111; }
        .log-sub { margin: 0 0 24px; font-size: 14px; color: #6B6B6B; }
        .log-field { margin-bottom: 16px; }
        .log-field label { display: block; margin-bottom: 6px; font-size: 14px; color: #111111; }
        .log-field input { width: 100%; height: 44px; padding: 0 12px; box-sizing: border-box; border: 1px solid #E5E5E5; border-radius: 8px; background: #F5F5F5; font-family: inherit; font-size: 14px; }
        .log-field input:focus { outline: none; border-color: #111111; background: #fff; }
        .log-pass { position: relative; }
        .log-pass input { padding-right: 72px; }
        .log-toggle { position: absolute; right: 8px; top: 8px; height: 28px; padding: 0 10px; border: 0; border-radius: 6px; background: transparent; color: #6B6B6B; font-family: inherit; font-size: 13px; cursor: pointer; }
        .log-toggle:hover { color: #111111; }
        .log-err { display: block; min-height: 16px; margin-top: 4px; font-size: 12px; color: #D92D20; }
        .log-btn { width: 100%; height: 44px; border: 0; border-radius: 8px; background: #111111; color: #fff; font-family: inherit; font-size: 14px; cursor: pointer; }
        .log-btn:hover { opacity: .9; }
        .log-server-err { margin-bottom: 16px; font-size: 14px; color: #D92D20; }
        .log-ok { margin-bottom: 16px; font-size: 14px; color: #027A48; }
        .log-foot { margin-top: 20px; text-align: center; font-size: 14px; color: #6B6B6B; }
        .log-foot a { color: #111111; font-weight: 600; text-decoration: none; }
    </style>

    <main class="log-wrap">
        <div class="log-card">
            <h1>Đăng nhập</h1>
            <p class="log-sub">Chào mừng bạn quay lại.</p>

            <asp:Label ID="lblOk" runat="server" CssClass="log-ok" Visible="false"></asp:Label>
            <asp:Label ID="lblError" runat="server" CssClass="log-server-err" Visible="false"></asp:Label>

            <div class="log-field">
                <label for="txtEmail">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" ClientIDMode="Static" placeholder="email@example.com"></asp:TextBox>
                <span class="log-err" id="errEmail"></span>
            </div>
            <div class="log-field">
                <label for="txtPass">Mật khẩu</label>
                <div class="log-pass">
                    <asp:TextBox ID="txtPass" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Nhập mật khẩu"></asp:TextBox>
                    <button type="button" class="log-toggle" id="btnToggle">Hiện</button>
                </div>
                <span class="log-err" id="errPass"></span>
            </div>

            <asp:Button ID="btnLogin" runat="server" Text="Đăng nhập" CssClass="log-btn"
                OnClientClick="return validateLogin();" OnClick="btnLogin_Click" />

            <p class="log-foot">Chưa có tài khoản? <a href="Register.aspx">Đăng ký</a></p>
        </div>
    </main>

    <script>
        // Kiểm tra phía client chỉ để tiện cho người dùng (server vẫn kiểm tra lại)
        function validateLogin() {
            var email = document.getElementById("txtEmail").value.trim();
            var pass = document.getElementById("txtPass").value;
            var ok = true;

            document.getElementById("errEmail").textContent = email === "" ? "Vui lòng nhập email" : "";
            document.getElementById("errPass").textContent = pass === "" ? "Vui lòng nhập mật khẩu" : "";
            if (email === "" || pass === "") ok = false;

            return ok;
        }

        // Nút hiện/ẩn mật khẩu
        document.getElementById("btnToggle").addEventListener("click", function () {
            var input = document.getElementById("txtPass");
            if (input.type === "password") {
                input.type = "text";
                this.textContent = "Ẩn";
            } else {
                input.type = "password";
                this.textContent = "Hiện";
            }
        });
    </script>
</asp:Content>