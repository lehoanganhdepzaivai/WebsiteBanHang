using System.ComponentModel.DataAnnotations;

namespace WebsiteBanHang.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [Range(0.01, 10000.00)]
        public decimal Price { get; set; }

        public string Description { get; set; }

        public int CategoryId { get; set; }

        // Phần mở rộng upload ảnh
        public string? ImageUrl { get; set; }          // Ảnh đại diện
        public List<string>? ImageUrls { get; set; }   // Nhiều ảnh phụ
    }
}