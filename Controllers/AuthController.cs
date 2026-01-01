using FlipItBackend.Data;
using FlipItBackend.Models;
using Microsoft.AspNetCore.Mvc;

namespace FlipItBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(ApplicationDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // ------------------- REGISTER -------------------
        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if (_context.Users.Any(u => u.EnrollNo == user.EnrollNo))
                return BadRequest(new { message = "User already exists." });

            _context.Users.Add(user);
            _context.SaveChanges();

            return Ok(new { message = "User registered successfully." });
        }

        // ------------------- LOGIN -------------------
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Check in Users table first
            var user = _context.Users.SingleOrDefault(u =>
                u.EnrollNo == request.EnrollNo && u.Password == request.Password);

            if (user == null)
                return Unauthorized(new { message = "Invalid credentials." });

            // Now check if user is also in Sellers table
            var seller = _context.Sellers.SingleOrDefault(s => s.EnrollmentNumber == user.EnrollNo);

            bool isSeller = seller != null;
         
            return Ok(new
            {message = "Login Successfull.",
                userId = user.UserId,
                name = user.Name,
                enrollNo = user.EnrollNo,
                email = user.Email,
                isSeller,
                sellerId = seller?.SellerId
            });
        }

        // ------------------- DELETE USER -------------------
        [HttpDelete("DeleteUser/{userId}")]
        public IActionResult DeleteUser(int userId)
        {
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
                return NotFound(new { message = "User not found." });

            _context.Users.Remove(user);
            _context.SaveChanges();
            return Ok(new { message = "User deleted successfully." });
        }

        // ------------------- DELETE SELLER -------------------
        [HttpDelete("DeleteSeller/{sellerId}")]
        public IActionResult DeleteSeller(int sellerId)
        {
            var seller = _context.Sellers.FirstOrDefault(s => s.SellerId == sellerId);
            if (seller == null)
                return NotFound(new { message = "Seller not found." });

            _context.Sellers.Remove(seller);
            _context.SaveChanges();
            return Ok(new { message = "Seller deleted successfully." });
        }

        // ------------------- PROFILE -------------------
        [HttpGet("profile/{enrollNo}")]
        public IActionResult GetUser(string enrollNo)
        {
            var user = _context.Users.FirstOrDefault(u => u.EnrollNo == enrollNo);
            if (user == null)
                return NotFound(new { message = "User not found." });

            var isSeller = _context.Sellers.Any(s => s.EnrollmentNumber == user.EnrollNo);
            var seller = _context.Sellers.SingleOrDefault(s => s.EnrollmentNumber == user.EnrollNo);
            return Ok(new
            {
                user = new
                {
                    user.Name,
                    user.Email
                },
                isSeller,
                sellerId = seller?.SellerId
            });
        }

        // ------------------- REQUEST MODEL -------------------
        public class LoginRequest
        {
            public string EnrollNo { get; set; } = string.Empty;
            public string Password { get; set; } = string.Empty;
        }
    }
}