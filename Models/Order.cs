using System.ComponentModel.DataAnnotations;

namespace FlipItBackend.Models
{
    public class Order
    {
        [Required] public int OrderId { get; set; }
        [Required] public int UserId { get; set; }
        [Required] public int ProductId { get; set; }
        [Required] public int SellerId { get; set; }
        [Required] public int Quantity { get; set; }
        [Required] public decimal TotalPrice { get; set; }
        [MaxLength(30)] public String Status { get; set; } = "Pending";
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public DateTime DeliveredAt { get; set; }
        public DateTime CanclledAt { get; set; }








    }
}
