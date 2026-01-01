using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace FlipItBackend.Models;
public class Seller
{
    [Key] public int SellerId { get; set; }
    [Required] public int UserId {  get; set; }
    [MaxLength(20)] public string EnrollmentNumber { get; set; } = string.Empty;
    [MaxLength(50)] public string Name { get; set; } = string.Empty;
    public int Sem { get; set; }
    [MaxLength(100)] public string Email { get; set; } = string.Empty;
    [MaxLength(15)] public string PhoneNumber { get; set; } = string.Empty;
    [MaxLength(50)] public string Course { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
