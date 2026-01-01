using FlipItBackend.Data;
using FlipItBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FlipItBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SellerRequestsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // USER: Apply to become a seller
        [HttpPost("apply")]
        public IActionResult ApplyForSeller([FromBody] dynamic request)
        {
            string enrollNo = request?.GetProperty("enrollNo").GetString();

            var user = _context.Users.FirstOrDefault(u => u.EnrollNo == enrollNo);
            if (user == null)
                return BadRequest(new { message = "User not found. Please register first." });

            // Already applied and still pending
            if (_context.SellerRequests.Any(r => r.EnrollmentNumber == enrollNo && r.Status == "pending"))
                return BadRequest(new { message = "You have already applied for seller approval." });

            // Already a seller
            if (_context.Sellers.Any(s => s.EnrollmentNumber == enrollNo))
                return BadRequest(new { message = "You are already a seller." });

            var newRequest = new SellerRequest
            {
                UserId = user.UserId,
                EnrollmentNumber = user.EnrollNo,
                Name = user.Name,
                Email = user.Email,
                PhoneNumber = user.ContactNumber,
                Course = user.Course,
                Sem = user.Semester,
                Status = "pending",
                IsApproved = false,
                RequestedAt = DateTime.Now
            };

            _context.SellerRequests.Add(newRequest);
            _context.SaveChanges();

            return Ok(new { message = "Seller request submitted successfully. Wait for admin approval." });
        }

        // ADMIN: Get pending requests
        [HttpGet("pending")]
        public IActionResult GetPendingRequests()
        {
            var pending = _context.SellerRequests
                .Where(r => r.Status == "pending" && !r.IsApproved)
                .OrderByDescending(r => r.RequestedAt)
                .ToList();

            return Ok(pending);
        }

        // ADMIN: Approve seller
        [HttpPut("approve/{requestId}")]
        public IActionResult ApproveSeller(int requestId)
        {
            var request = _context.SellerRequests.FirstOrDefault(r => r.RequestId == requestId);
            if (request == null)
                return NotFound(new { message = "Seller request not found." });

            if (request.IsApproved)
                return BadRequest(new { message = "This request is already approved." });

            // Update request status
            request.IsApproved = true;
            request.Status = "approved";

            // Insert into Sellers table
            var newSeller = new Seller
            {
                UserId = request.UserId,
                EnrollmentNumber = request.EnrollmentNumber,
                Name = request.Name,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Course = request.Course,
                Sem = request.Sem,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Sellers.Add(newSeller);
            _context.SaveChanges();

            return Ok(new { message = $"Seller '{request.Name}' approved successfully." });
        }

        // ADMIN: Reject seller
        [HttpPut("reject/{requestId}")]
        public IActionResult RejectSeller(int requestId)
        {
            var request = _context.SellerRequests.FirstOrDefault(r => r.RequestId == requestId);
            if (request == null)
                return NotFound(new { message = "Seller request not found." });

            request.Status = "rejected";
            request.IsApproved = false;
            _context.SaveChanges();

            return Ok(new { message = $"Seller request for '{request.Name}' rejected." });
        }

        //USER: Check seller status (for dashboard)
        [HttpGet("status/{enrollNo}")]
        public IActionResult GetSellerStatus(string enrollNo)
        {
            var request = _context.SellerRequests.FirstOrDefault(r => r.EnrollmentNumber == enrollNo);

            if (request == null)
                return Ok(new { status = "NotApplied" });

            if (request.Status == "pending" && !request.IsApproved)
                return Ok(new { status = "Pending" });

            if (request.Status == "approved" && request.IsApproved)
            {
                var seller = _context.Sellers.FirstOrDefault(s => s.EnrollmentNumber == enrollNo);
                return Ok(new { status = "Approved", sellerId = seller?.SellerId });
            }

            if (request.Status == "rejected")
                return Ok(new { status = "Rejected" });

            return Ok(new { status = "Unknown" });
        }
    }
}