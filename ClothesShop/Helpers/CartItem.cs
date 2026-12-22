using System;

namespace ClothesShop
{
    // Một dòng trong giỏ hàng (lưu trong Session["Cart"])
    [Serializable]
    public class CartItem
    {
        public int ProductId { get; set; }
        public string Size { get; set; }
        public string Color { get; set; }
        public int Qty { get; set; }
    }
}