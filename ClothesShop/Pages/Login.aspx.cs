using System;
using System.IO;
using System.Text;

namespace ClothesShop.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // SEO: tiêu đề và mô tả riêng cho trang
            Title = "Đăng nhập | LetDoIt";
            Page.MetaDescription = "Đăng nhập tài khoản LetDoIt để xem đơn hàng và mua sắm nhanh hơn.";

            // Đã đăng nhập rồi thì chuyển luôn theo role
            if (Session["UserId"] != null)
            {
                GoAfterLogin(Convert.ToString(Session["Role"]));
            }

            // Vừa đăng ký xong thì hiện thông báo
            if (!IsPostBack && Request.QueryString["registered"] == "1")
            {
                lblOk.Text = "Đăng ký thành công. Hãy đăng nhập.";
                lblOk.Visible = true;
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim().ToLower();
            string pass = txtPass.Text;

            // Server kiểm tra lại
            if (email == "" || pass == "")
            {
                ShowError("Vui lòng nhập email và mật khẩu.");
                return;
            }

            // Mỗi dòng users.txt: id|họ tên|email|sđt|mật khẩu băm|role|trạng thái|ngày tạo
            string[] found = null;
            foreach (string[] u in DataStore.ReadAll("users.txt"))
            {
                if (u.Length >= 8 && u[2].Trim().ToLower() == email)
                {
                    found = u;
                    break;
                }
            }

            bool passOk = false;
            if (found != null)
            {
                try { passOk = BCrypt.Net.BCrypt.Verify(pass, found[4]); }
                catch { passOk = false; }
            }

            // Sai email hoặc sai mật khẩu thì báo chung một câu
            if (found == null || !passOk)
            {
                WriteLog(email, "that bai");
                ShowError("Email hoặc mật khẩu không đúng.");
                return;
            }

            // Tài khoản bị khóa
            if (found[6].Trim() != "active")
            {
                WriteLog(email, "bi khoa");
                ShowError("Tài khoản đã bị khóa.");
                return;
            }

            // Đăng nhập thành công: lưu vào Session
            Session["UserId"] = found[0];
            Session["Name"] = found[1];
            Session["Role"] = found[5].Trim();
            WriteLog(email, "thanh cong");

            GoAfterLogin(found[5].Trim());
        }

        // Admin vào trang quản trị, user về trang chủ
        private void GoAfterLogin(string role)
        {
            if (role == "admin") Response.Redirect("~/Admin/Dashboard.aspx");
            else Response.Redirect("~/Default.aspx");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        // Ghi một dòng vào App_Data/login.log: thời gian | email | kết quả
        private void WriteLog(string email, string result)
        {
            string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "|" + DataStore.Clean(email) + "|" + result;
            lock (DataStore.Lock)
            {
                File.AppendAllText(Server.MapPath("~/App_Data/login.log"),
                    line + Environment.NewLine, new UTF8Encoding(false));
            }
        }
    }
}