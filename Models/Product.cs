using System.ComponentModel.DataAnnotations;

namespace FlipItBackend.Models
{
    public class Product
    {
        [Key] public int ProductId { get; set; }
        [Required] public int SellerId { get; set; }
        [Required, MaxLength(100)] public string Product_name { get; set; } = string.Empty;
        [Required, MaxLength(255)] public string Product_description { get; set; } = string.Empty;
        [Required, MaxLength(25)] public string Product_category { get; set; } = string.Empty;
        [Required] public int Price { get; set; }
        [Required] public int Product_Qty { get; set; }
        [Required] public string? ImageUrl { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;



    }
}
