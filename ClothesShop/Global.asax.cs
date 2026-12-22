using System;
using System.Web;

namespace ClothesShop
{
    public class Global : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            // Tạo sẵn các file dữ liệu
            string[] files = { "users.txt", "categories.txt", "products.txt",
                               "orders.txt", "orderdetails.txt", "wishlist.txt" };
            foreach (string f in files) DataStore.EnsureFile(f);

            SeedData();

            Application["Visitors"] = 0;
            DataStore.LoadToApplication(Application);
        }

        protected void Session_Start(object sender, EventArgs e)
        {
            // Mỗi phiên truy cập mới thì tăng lượt truy cập
            Application.Lock();
            Application["Visitors"] = (int)Application["Visitors"] + 1;
            Application.UnLock();
        }

        // Tạo dữ liệu mẫu nếu file còn trống
        private void SeedData()
        {
            // Dòng users: id|họ tên|email|sđt|mật khẩu băm|role|trạng thái|ngày tạo
            // Chưa có tài khoản admin@shop.com thì tạo
            bool hasAdmin = false;
            foreach (string[] u in DataStore.ReadAll("users.txt"))
            {
                if (u.Length > 2 && u[2].Trim().ToLower() == "admin@shop.com") hasAdmin = true;
            }
            if (!hasAdmin)
            {
                string hash = BCrypt.Net.BCrypt.HashPassword("Admin@123");
                int newId = DataStore.NextId("users.txt");
                DataStore.AppendLine("users.txt",
                    newId + "|Quản trị viên|admin@shop.com|0900000000|" + hash + "|admin|active|" +
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            // Dòng categories: id|tên|hiển thị (1 = hiện)
            if (DataStore.ReadAll("categories.txt").Count == 0)
            {
                DataStore.AppendLine("categories.txt", "1|Nam|1");
                DataStore.AppendLine("categories.txt", "2|Nữ|1");
                DataStore.AppendLine("categories.txt", "3|Phụ kiện|1");
                DataStore.AppendLine("categories.txt", "4|Sale|1");
            }

            // Dòng products: id|tên|id danh mục|giá|tồn kho|các size|các màu|ảnh|trạng thái|mô tả|ngày tạo
            if (DataStore.ReadAll("products.txt").Count == 0)
            {
                string d = DateTime.Now.ToString("yyyy-MM-dd");
                DataStore.AppendLine("products.txt", "1|Áo thun basic nam|1|199000|50|S,M,L,XL|Đen,Trắng||selling|Áo thun cotton thoáng mát, form regular.|" + d);
                DataStore.AppendLine("products.txt", "2|Áo sơ mi trắng nam|1|349000|30|S,M,L,XL|Trắng,Xanh||selling|Sơ mi dáng slim fit, dễ phối đồ.|" + d);
                DataStore.AppendLine("products.txt", "3|Quần jeans nam|1|449000|25|29,30,31,32|Xanh đậm||selling|Jeans co giãn nhẹ, mặc thoải mái.|" + d);
                DataStore.AppendLine("products.txt", "4|Váy midi nữ|2|399000|20|S,M,L|Đen,Be||selling|Váy midi tối giản, chất liệu mềm.|" + d);
                DataStore.AppendLine("products.txt", "5|Áo kiểu nữ|2|279000|35|S,M,L|Trắng,Hồng||selling|Áo kiểu nhẹ nhàng, hợp đi làm.|" + d);
                DataStore.AppendLine("products.txt", "6|Mũ lưỡi trai|3|129000|60|Free|Đen,Be||selling|Mũ lưỡi trai thêu logo nhỏ.|" + d);
            }
        }
    }
}