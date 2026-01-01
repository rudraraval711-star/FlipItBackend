using System.ComponentModel.DataAnnotations;

namespace FlipItBackend.Models
{
    public class User
    {
        [Key] public int UserId { get; set; }
        [MaxLength(20)] public string EnrollNo { get; set; } = string.Empty;
        [MaxLength(50)] public string Name { get; set; } = string.Empty;
        [MaxLength(100)] public string Email { get; set; } = string.Empty;
        [MaxLength(255)] public string Password { get; set; } = string.Empty;
        [Required] public int Semester { get; set; }
        [MaxLength(50)] public string Course { get; set; } = string.Empty;
        [MaxLength(15)] public string ContactNumber { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

    }
}
