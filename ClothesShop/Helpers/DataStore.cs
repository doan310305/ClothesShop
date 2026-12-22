using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Hosting;

namespace ClothesShop
{
    // Class dùng chung để đọc/ghi các file text trong App_Data
    // Mỗi dòng là một bản ghi, các cột ngăn cách bằng dấu |
    public static class DataStore
    {
        public static readonly object Lock = new object();
        private static readonly UTF8Encoding Utf8 = new UTF8Encoding(false);

        public static string PathOf(string file)
        {
            return HostingEnvironment.MapPath("~/App_Data/" + file);
        }

        // Tạo file rỗng nếu chưa có
        public static void EnsureFile(string file)
        {
            lock (Lock)
            {
                string p = PathOf(file);
                if (!File.Exists(p)) File.WriteAllText(p, "", Utf8);
            }
        }

        // Đọc toàn bộ file, mỗi dòng tách thành mảng các cột
        public static List<string[]> ReadAll(string file)
        {
            var result = new List<string[]>();
            lock (Lock)
            {
                string p = PathOf(file);
                if (!File.Exists(p)) return result;
                foreach (string line in File.ReadAllLines(p, Utf8))
                {
                    if (line.Trim() == "") continue;
                    result.Add(line.Split('|'));
                }
            }
            return result;
        }

        // Thêm một dòng vào cuối file
        public static void AppendLine(string file, string line)
        {
            lock (Lock)
            {
                File.AppendAllText(PathOf(file), line + Environment.NewLine, Utf8);
            }
        }

        // Ghi đè toàn bộ file (dùng khi sửa hoặc xóa)
        public static void WriteAll(string file, List<string[]> rows)
        {
            var sb = new StringBuilder();
            foreach (string[] r in rows) sb.AppendLine(string.Join("|", r));
            lock (Lock)
            {
                File.WriteAllText(PathOf(file), sb.ToString(), Utf8);
            }
        }

        // Id mới = id lớn nhất + 1 (cột đầu tiên là id)
        public static int NextId(string file)
        {
            int max = 0;
            foreach (string[] r in ReadAll(file))
            {
                int id;
                if (int.TryParse(r[0], out id) && id > max) max = id;
            }
            return max + 1;
        }

        // Bỏ ký tự | và xuống dòng để không làm vỡ định dạng file
        public static string Clean(string s)
        {
            if (s == null) return "";
            return s.Replace("|", " ").Replace("\r", " ").Replace("\n", " ").Trim();
        }

        // Nạp danh mục và sản phẩm vào Application (gọi lại sau khi admin sửa)
        public static void LoadToApplication(HttpApplicationState app)
        {
            app.Lock();
            app["Categories"] = ReadAll("categories.txt");
            app["Products"] = ReadAll("products.txt");
            app.UnLock();
        }
    }
}