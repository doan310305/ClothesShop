using System;
using System.IO;
using System.Web;

namespace ClothesShop.Pages
{
    public partial class Support : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Đọc tham số p trên địa chỉ: doi-tra, chon-size hoặc van-chuyen
            string key = Request.QueryString["p"] ?? "";
            string title;
            switch (key)
            {
                case "doi-tra": title = "Chính sách đổi trả"; break;
                case "chon-size": title = "Hướng dẫn chọn size"; break;
                case "van-chuyen": title = "Vận chuyển"; break;
                default:
                    Response.Redirect("~/Default.aspx");
                    return;
            }

            Title = title + " | LetDoIt";
            Page.MetaDescription = title + " tại LetDoIt: thông tin giúp bạn mua sắm yên tâm hơn.";
            litCrumb.Text = HttpUtility.HtmlEncode(title);
            litTitle.Text = HttpUtility.HtmlEncode(title);

            // Tìm ảnh images/support/{key}.jpg (hoặc .jpeg, .png, .webp)
            string found = "";
            foreach (string ext in new[] { ".jpg", ".jpeg", ".png", ".webp" })
            {
                if (File.Exists(Server.MapPath("~/images/support/" + key + ext)))
                {
                    found = key + ext;
                    break;
                }
            }

            if (found == "")
                litImage.Text = "<div class=\"sp-empty\">Nội dung đang được cập nhật.</div>";
            else
                litImage.Text = "<img src=\"" + ResolveUrl("~/images/support/" + found) + "\" alt=\"" + HttpUtility.HtmlAttributeEncode(title) + "\" />";
        }
    }
}