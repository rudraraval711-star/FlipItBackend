using System.ComponentModel.DataAnnotations;

namespace FlipItBackend.Models
{
    public class SellerRequest
    {
        [Key] public int RequestId { get; set; }

        public int UserId { get; set; } // FK → Users.UserId
        public User? User { get; set; }

        [MaxLength(20)] public string EnrollmentNumber { get; set; } = string.Empty;
        [MaxLength(50)] public string Name { get; set; } = string.Empty;
        public int Sem { get; set; }
        [MaxLength(100)] public string Email { get; set; } = string.Empty;
        [MaxLength(15)] public string PhoneNumber { get; set; } = string.Empty;
        [MaxLength(50)] public string Course { get; set; } = string.Empty;
        [MaxLength(20)] public String Status { get; set; } = "pending";
        public DateTime RequestedAt { get; set; } = DateTime.Now;
        public bool IsApproved { get; set; } = false;
    }
}