<%@ Page Title="Đăng ký" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ClothesShop.Pages.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .reg-wrap { display: flex; justify-content: center; padding: 40px 16px; }
        .reg-card { width: 100%; max-width: 440px; border: 1px solid #E5E5E5; border-radius: 12px; padding: 32px; background: #fff; box-sizing: border-box; }
        .reg-card h1 { margin: 0 0 4px; font-size: 24px; color: #111111; }
        .reg-sub { margin: 0 0 24px; font-size: 14px; color: #6B6B6B; }
        .reg-field { margin-bottom: 16px; }
        .reg-field label { display: block; margin-bottom: 6px; font-size: 14px; color: #111111; }
        .reg-field input { width: 100%; height: 44px; padding: 0 12px; box-sizing: border-box; border: 1px solid #E5E5E5; border-radius: 8px; background: #F5F5F5; font-family: inherit; font-size: 14px; }
        .reg-field input:focus { outline: none; border-color: #111111; background: #fff; }
        .reg-err { display: block; min-height: 16px; margin-top: 4px; font-size: 12px; color: #D92D20; }
        .reg-btn { width: 100%; height: 44px; border: 0; border-radius: 8px; background: #111111; color: #fff; font-family: inherit; font-size: 14px; cursor: pointer; }
        .reg-btn:hover { opacity: .9; }
        .reg-server-err { margin-bottom: 16px; font-size: 14px; color: #D92D20; }
        .reg-foot { margin-top: 20px; text-align: center; font-size: 14px; color: #6B6B6B; }
        .reg-foot a { color: #111111; font-weight: 600; text-decoration: none; }
    </style>

    <main class="reg-wrap">
        <div class="reg-card">
            <h1>Tạo tài khoản</h1>
            <p class="reg-sub">Đăng ký để theo dõi đơn hàng và mua sắm nhanh hơn.</p>

            <asp:Label ID="lblError" runat="server" CssClass="reg-server-err" Visible="false"></asp:Label>

            <div class="reg-field">
                <label for="txtName">Họ và tên</label>
                <asp:TextBox ID="txtName" runat="server" ClientIDMode="Static" placeholder="Nguyễn Văn A"></asp:TextBox>
                <span class="reg-err" id="errName"></span>
            </div>
            <div class="reg-field">
                <label for="txtEmail">Email</label>
                <asp:TextBox ID="txtEmail" runat="server" ClientIDMode="Static" placeholder="email@example.com"></asp:TextBox>
                <span class="reg-err" id="errEmail"></span>
            </div>
            <div class="reg-field">
                <label for="txtPhone">Số điện thoại</label>
                <asp:TextBox ID="txtPhone" runat="server" ClientIDMode="Static" placeholder="0900 000 000"></asp:TextBox>
                <span class="reg-err" id="errPhone"></span>
            </div>
            <div class="reg-field">
                <label for="txtPass">Mật khẩu</label>
                <asp:TextBox ID="txtPass" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Ít nhất 6 ký tự"></asp:TextBox>
                <span class="reg-err" id="errPass"></span>
            </div>
            <div class="reg-field">
                <label for="txtPass2">Nhập lại mật khẩu</label>
                <asp:TextBox ID="txtPass2" runat="server" ClientIDMode="Static" TextMode="Password" placeholder="Nhập lại mật khẩu"></asp:TextBox>
                <span class="reg-err" id="errPass2"></span>
            </div>

            <asp:Button ID="btnRegister" runat="server" Text="Đăng ký" CssClass="reg-btn"
                OnClientClick="return validateRegister();" OnClick="btnRegister_Click" />

            <p class="reg-foot">Đã có tài khoản? <a href="Login.aspx">Đăng nhập</a></p>
        </div>
    </main>

    <script>
        // Kiểm tra form phía client, chỉ để tiện cho người dùng (server vẫn kiểm tra lại)
        function setErr(id, msg) {
            document.getElementById(id).textContent = msg;
            return msg === "";
        }

        function validateRegister() {
            var name = document.getElementById("txtName").value.trim();
            var email = document.getElementById("txtEmail").value.trim();
            var phone = document.getElementById("txtPhone").value.replace(/\s/g, "");
            var pass = document.getElementById("txtPass").value;
            var pass2 = document.getElementById("txtPass2").value;
            var ok = true;

            ok = setErr("errName", name === "" ? "Vui lòng nhập họ và tên" : "") && ok;

            if (email === "") ok = setErr("errEmail", "Vui lòng nhập email") && ok;
            else if (!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(email)) ok = setErr("errEmail", "Email không đúng định dạng") && ok;
            else setErr("errEmail", "");

            if (phone === "") ok = setErr("errPhone", "Vui lòng nhập số điện thoại") && ok;
            else if (!/^0\d{9}$/.test(phone)) ok = setErr("errPhone", "Số điện thoại gồm 10 số, bắt đầu bằng 0") && ok;
            else setErr("errPhone", "");

            if (pass === "") ok = setErr("errPass", "Vui lòng nhập mật khẩu") && ok;
            else if (pass.length < 6) ok = setErr("errPass", "Mật khẩu phải từ 6 ký tự") && ok;
            else setErr("errPass", "");

            if (pass2 === "") ok = setErr("errPass2", "Vui lòng nhập lại mật khẩu") && ok;
            else if (pass2 !== pass) ok = setErr("errPass2", "Mật khẩu nhập lại không khớp") && ok;
            else setErr("errPass2", "");

            return ok;
        }
    </script>
</asp:Content>