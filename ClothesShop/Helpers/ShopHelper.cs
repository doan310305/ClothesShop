using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.IO;
using System.Web.Hosting;

namespace ClothesShop
{

    // Các hàm dùng chung cho giỏ hàng và đơn hàng
    public static class ShopHelper
    {
        // Giá hiển thị: có giá cũ lớn hơn giá hiện tại thì hiện giá mới, giá cũ gạch ngang và % giảm
        public static string PriceHtml(string[] p)
        {
            int price = ToInt(p[3]);
            int old = p.Length > 11 ? ToInt(p[11]) : 0;
            if (old > price && price > 0)
            {
                int off = (int)Math.Round((old - price) * 100.0 / old);
                return "<span class=\"price-new\">" + Money(price) + "</span> <span class=\"price-old\">" + Money(old)
                       + "</span> <span class=\"price-off\">-" + off + "%</span>";
            }
            return Money(price);
        }

        // Tìm ảnh danh mục images/categories/{id}.jpg|jpeg|png|webp, không có thì trả về rỗng
        public static string CategoryImageUrl(string id)
        {
            foreach (string ext in new[] { ".jpg", ".jpeg", ".png", ".webp" })
            {
                string rel = "~/images/categories/" + id + ext;
                if (File.Exists(HostingEnvironment.MapPath(rel))) return VirtualPathUtility.ToAbsolute(rel);
            }
            return "";
        }
        public const int ShipFee = 30000;
        private static readonly CultureInfo Vn = new CultureInfo("vi-VN");

        public static int ToInt(string s)
        {
            int n;
            return int.TryParse(s, out n) ? n : 0;
        }

        public static string Money(int n)
        {
            return n.ToString("N0", Vn) + "đ";
        }

        // Đọc tất cả sản phẩm thành bảng tra theo id
        public static Dictionary<int, string[]> ProductMap()
        {
            var map = new Dictionary<int, string[]>();
            foreach (string[] p in DataStore.ReadAll("products.txt"))
            {
                if (p.Length >= 9) map[ToInt(p[0])] = p;
            }
            return map;
        }

        // Thẻ ảnh sản phẩm (ảnh đầu tiên), chưa có ảnh thì hiện ô xám
        public static string ImageHtml(string cell, string alt)
        {
            string img = (cell ?? "").Split(',')[0].Trim();
            if (img == "") return "<div class=\"no-img\">Chưa có ảnh</div>";
            string path = img.StartsWith("/") ? "~" + img : "~/images/products/" + img;
            return "<img src=\"" + VirtualPathUtility.ToAbsolute(path) + "\" alt=\"" + HttpUtility.HtmlAttributeEncode(alt) + "\" />";
        }

        // Đổi chuỗi ngày lưu trong file thành dạng hiển thị
        public static string DateText(string raw, string format)
        {
            DateTime d;
            if (DateTime.TryParseExact(raw, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out d))
                return d.ToString(format);
            return "";
        }
        public const int MinDaysToComplete = 3;   // admin chỉ được hoàn thành sau 3 ngày
        public const int AutoCompleteDays = 7;    // tự hoàn thành sau 7 ngày

        // Ngày chuyển sang Đang giao (cột 15). Đơn cũ chưa có thì lấy ngày đặt
        public static DateTime? ShipDate(string[] o)
        {
            DateTime d;
            string raw = o.Length > 15 ? o[15] : "";
            if (DateTime.TryParseExact(raw, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return d;
            if (o.Length > 12 && DateTime.TryParseExact(o[12], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return d;
            return null;
        }

        // Đơn Đang giao quá 7 ngày thì tự chuyển sang Hoàn thành
        public static void AutoCompleteOrders()
        {
            lock (DataStore.Lock)
            {
                List<string[]> orders = DataStore.ReadAll("orders.txt");
                bool changed = false;
                foreach (string[] o in orders)
                {
                    if (o.Length < 15 || o[11] != "Đang giao") continue;
                    DateTime? ship = ShipDate(o);
                    if (ship == null) continue;
                    if ((DateTime.Now - ship.Value).TotalDays >= AutoCompleteDays)
                    {
                        o[11] = "Hoàn thành";
                        o[13] = ship.Value.AddDays(AutoCompleteDays).ToString("yyyy-MM-dd HH:mm:ss");
                        changed = true;
                    }
                }
                if (changed) DataStore.WriteAll("orders.txt", orders);
            }
        }
        // Nhãn màu của trạng thái đơn
        public static string Badge(string status)
        {
            string cls = "b-pending";
            if (status == "Đang giao") cls = "b-ship";
            else if (status == "Hoàn thành") cls = "b-done";
            else if (status == "Đã hủy") cls = "b-cancel";
            return "<span class=\"badge " + cls + "\">" + HttpUtility.HtmlEncode(status) + "</span>";
        }

        // Đổi tồn kho: số dương là cộng thêm, số âm là trừ bớt (không xuống dưới 0)
        public static void ChangeStock(Dictionary<int, int> delta)
        {
            lock (DataStore.Lock)
            {
                List<string[]> rows = DataStore.ReadAll("products.txt");
                foreach (string[] p in rows)
                {
                    int change;
                    if (p.Length >= 9 && delta.TryGetValue(ToInt(p[0]), out change))
                    {
                        p[4] = Math.Max(0, ToInt(p[4]) + change).ToString();
                    }
                }
                DataStore.WriteAll("products.txt", rows);
            }
            // Nạp lại sản phẩm vào Application
            if (HttpContext.Current != null) DataStore.LoadToApplication(HttpContext.Current.Application);
        }
    }
}