using FlipItBackend.Data;
using FlipItBackend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FlipItBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(ApplicationDbContext context) : ControllerBase
    {
        private readonly ApplicationDbContext _context = context;

        // ---- DASHBOARD COUNTS ----
        [HttpGet("total-users")]
        public IActionResult GetTotalUsers()
        {
            return Ok(new { totalUsers = _context.Users.Count() });
        }

        [HttpGet("total-products")]
        public IActionResult GetTotalProducts()
        {
            return Ok(new { totalProducts = _context.Products.Count() });
        }

        [HttpGet("active-sellers")]
        public IActionResult GetActiveSellers()
        {
            return Ok(new { activeSellers = _context.Sellers.Count(s => s.IsActive) });
        }

        [HttpGet("total-orders")]
        public IActionResult GetTotalOrders()
        {
            return Ok(new { totalOrders = _context.Orders.Count() });
        }

        // ---- LISTS ----
        [HttpGet("all-users")]
        public IActionResult GetAllUsers()
        {
            var users = _context.Users
                .Select(u => new { u.UserId, u.Name, u.Email, u.Course, u.Semester, u.EnrollNo })
                .ToList();
            return Ok(users);
        }

        [HttpGet("all-sellers")]
        public IActionResult GetAllSellers()
        {
            var sellers = _context.Sellers
                .Select(s => new { s.UserId,s.SellerId, s.Name, s.Email, s.Course, s.EnrollmentNumber, s.Sem })
                .ToList();
            return Ok(sellers);
        }

        [HttpGet("all-products")]
        public IActionResult GetAllProducts()
        {
            var products = _context.Products
                .Select(p => new
                {
                    p.ProductId,
                    p.SellerId,
                    p.Product_name,
                    p.Product_category,
                    p.Price,
                    p.Product_Qty,
                    p.Product_description
                })
                .ToList();
            return Ok(products);
        }

        [HttpGet("all-orders")]
        public IActionResult GetAllOrders()
        {
            var orders = _context.Orders
                .Select(o => new
                {
                    o.OrderId,
                    o.UserId,
                    o.SellerId,
                    o.ProductId,
                    o.Status,
                    o.TotalPrice
                })
                .ToList();
            return Ok(orders);
        }

        // ---- SELLER APPROVAL ----
        [HttpGet("pending-sellers")]
        public IActionResult GetPendingSellers()
        {
            var pending = _context.SellerRequests
                .Where(r => r.IsApproved == false)
                .OrderByDescending(r => r.RequestedAt)
                .ToList();
            return Ok(pending);
        }

        [HttpPut("approve-seller/{requestId}")]
        public IActionResult ApproveSeller(int requestId)
        {
            var request = _context.SellerRequests.FirstOrDefault(r => r.RequestId == requestId);
            if (request == null) return NotFound(new { message = "Seller request not found." });
            if (request.IsApproved) return BadRequest(new { message = "Already approved." });

            request.IsApproved = true;

            var newSeller = new Seller
            {
                UserId = request.UserId,
                EnrollmentNumber = request.EnrollmentNumber,
                Name = request.Name,
                Email = request.Email,
                Course = request.Course,
                Sem = request.Sem,
                PhoneNumber = request.User?.ContactNumber ?? string.Empty,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Sellers.Add(newSeller);
            _context.SaveChanges();

            return Ok(new { message = $"Seller '{request.Name}' approved successfully." });
        }

        [HttpDelete("reject-seller/{requestId}")]
        public IActionResult RejectSeller(int requestId)
        {
            var request = _context.SellerRequests.FirstOrDefault(r => r.RequestId == requestId);
            if (request == null) return NotFound(new { message = "Seller request not found." });

            _context.SellerRequests.Remove(request);
            _context.SaveChanges();

            return Ok(new { message = $"Seller '{request.Name}' request rejected." });
        }

        // ----- PRODUCT APPROVAL -----
        //ADMIN: VIEW PENDING PRODUCT REQUESTS
        [HttpGet("pending-products")]
        public IActionResult GetPendingProducts()
        {
            var pending = _context.ProductRequests
                .Where(p => p.IsApproved == false)
                .OrderByDescending(p => p.RequestedAt)
                .Select(p => new
                {
                    p.RequestId,
                    p.SellerId,                   
                    p.Product_name,
                    p.Product_category,
                    p.Price,
                    p.Product_Qty,
                    p.RequestedAt,
                    p.ImageUrl
                })
                .ToList();

            return Ok(pending);
        }

        //ADMIN: APPROVE PRODUCT
        [HttpPut("approve-product/{requestId}")]
        public IActionResult ApproveProduct(int requestId)
        {
            var req = _context.ProductRequests.FirstOrDefault(r => r.RequestId == requestId);
            if (req == null)
                return NotFound(new { message = "Product request not found." });

            if (req.IsApproved)
                return BadRequest(new { message = "This product is already approved." });

            //Ensure Seller exists
            var sellerExists = _context.Sellers.Any(s => s.SellerId == req.SellerId);
            if (!sellerExists)
                return BadRequest(new { message = "Cannot approve product — Seller not found or not yet approved." });

            req.IsApproved = true;

            var product = new Product
            {
                SellerId = req.SellerId,
                Product_name = req.Product_name,
                Product_description = req.Product_description,
                Product_category = req.Product_category,
                Price = req.Price,
                Product_Qty = req.Product_Qty,
                ImageUrl = req.ImageUrl,
                IsActive = req.Product_Qty > 0,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(new { message = $"Product '{req.Product_name}' approved successfully." });
        }
        //ADMIN: REJECT PRODUCT
        [HttpPut("reject-product/{requestId}")]
        public IActionResult RejectProduct(int requestId)
        {
            var req = _context.ProductRequests.FirstOrDefault(r => r.RequestId == requestId);
            if (req == null)
                return NotFound(new { message = "Product request not found." });

            _context.ProductRequests.Remove(req);
            _context.SaveChanges();

            return Ok(new { message = $"Product request '{req.Product_name}' rejected." });
        }

        [HttpDelete("deleteUser/{userId}")]
        public IActionResult DeleteUser(int userId)
        {

            var user = context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null)
            {
                return NotFound(new { message = "User Not Found" });
            }

            context.Users.Remove(user);
            context.SaveChanges();
            return Ok(new { message = "User Deleted Successfully" });
        }

        [HttpDelete("deleteSeller/{sellerId}")]
        public IActionResult DeleteSeller(int sellerId)
        {

            var seller = context.Sellers.FirstOrDefault(s => s.SellerId == sellerId);
            if (seller == null)
            {
                return NotFound(new { message = "User Not Found" });
            }

            context.Sellers.Remove(seller);
            context.SaveChanges();
            return Ok(new { message = "User Deleted Successfully" });
        }
        [HttpDelete("delete-product/{productId}")]
        public IActionResult DeleteProduct(int productId)
        {

            var product = context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
            {
                return NotFound(new { message = "Product Not Found" });
            }

            context.Products.Remove(product);
            context.SaveChanges();
            return Ok(new { message = "Product Deleted Successfully" });
        }
    }
}