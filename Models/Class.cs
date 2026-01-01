using System.ComponentModel.DataAnnotations;

namespace FlipItBackend.Models
{
    public class Class
    {
        [Key, MaxLength(20)] public string Seller_EnrollmentNumber { get; set; } = string.Empty;
        [Required, MaxLength(100)] public string Product_name { get; set; } = string.Empty;
        [Required, MaxLength(255)] public string Product_description { get; set; } = string.Empty;
        [Required] public int Product_price { get; set; }
        [Required, MaxLength(25)] public string Product_category { get; set; } = string.Empty;
        [Required] public int Original_price { get; set; }
        [Required] public int Sell_price { get; set; }
        [Required] public int Product_Qty { get; set; }
    }
}
