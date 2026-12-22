using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using BCrypt.Net;

namespace ClothesShop.Pages
{
    public partial class Register : System.Web.UI.Page
    {
        // Khóa để 2 người đăng ký cùng lúc không làm hỏng file
        private static readonly object fileLock = new object();

        protected void Page_Load(object sender, EventArgs e)
        {
            // SEO: tiêu đề và mô tả riêng cho trang
            Title = "Đăng ký tài khoản | LetDoIt";
            Page.MetaDescription = "Tạo tài khoản LetDoIt để theo dõi đơn hàng và mua sắm thời trang nam nữ nhanh hơn.";

            // Đã đăng nhập rồi thì về trang chủ
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Default.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu người dùng gửi lên
            string name = Clean(txtName.Text);
            string email = txtEmail.Text.Trim().ToLower();
            string phone = txtPhone.Text.Replace(" ", "");
            string pass = txtPass.Text;
            string pass2 = txtPass2.Text;

            // Server kiểm tra lại toàn bộ
            if (name == "" || email == "" || phone == "" || pass == "" || pass2 == "")
            {
                ShowError("Vui lòng nhập đầy đủ thông tin.");
                return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s|]+@[^@\s|]+\.[^@\s|]+$"))
            {
                ShowError("Email không đúng định dạng.");
                return;
            }
            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
            {
                ShowError("Số điện thoại gồm 10 số, bắt đầu bằng 0.");
                return;
            }
            if (pass.Length < 6)
            {
                ShowError("Mật khẩu phải từ 6 ký tự.");
                return;
            }
            if (pass != pass2)
            {
                ShowError("Mật khẩu nhập lại không khớp.");
                return;
            }

            string path = Server.MapPath("~/App_Data/users.txt");
            var utf8 = new UTF8Encoding(false);

            lock (fileLock)
            {
                if (!File.Exists(path))
                {
                    File.WriteAllText(path, "", utf8);
                }

                // Mỗi dòng: id|họ tên|email|sđt|mật khẩu băm|role|trạng thái|ngày tạo
                string[] lines = File.ReadAllLines(path, utf8);
                int maxId = 0;
                foreach (string line in lines)
                {
                    if (line.Trim() == "") continue;
                    string[] c = line.Split('|');
                    if (c.Length < 3) continue;

                    int id;
                    if (int.TryParse(c[0], out id) && id > maxId) maxId = id;

                    if (c[2].Trim().ToLower() == email)
                    {
                        ShowError("Email này đã được đăng ký.");
                        return;
                    }
					if (c.Length > 3 && c[3].Replace(" ", "").Trim() == phone)
					{
						ShowError("Số điện thoại này đã được đăng ký.");
						return;
					}
				}

                // Băm mật khẩu, không lưu chữ thật
                string hash = BCrypt.Net.BCrypt.HashPassword(pass);

                string newLine = (maxId + 1) + "|" + name + "|" + email + "|" + phone + "|" + hash
                                 + "|user|active|" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                File.AppendAllText(path, newLine + Environment.NewLine, utf8);
            }

            Response.Redirect("~/Pages/Login.aspx?registered=1");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        // Bỏ ký tự | và xuống dòng để không làm vỡ định dạng file
        private string Clean(string s)
        {
            return s.Replace("|", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }
    }
}