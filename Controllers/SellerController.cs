using FlipItBackend.Data;
using FlipItBackend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FlipItBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SellerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SellerController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get Seller Details by EnrollNo (for Seller Dashboard)
        [HttpGet("by-enroll/{enrollNo}")]
        public IActionResult GetSellerByEnroll(string enrollNo)
        {
            var seller = _context.Sellers.FirstOrDefault(s => s.EnrollmentNumber == enrollNo && s.IsActive == true);
            if (seller == null)
                return NotFound(new { message = "Seller not found or inactive." });

            return Ok(new
            {
                seller.SellerId,
                seller.Name,
                seller.Email,
                seller.Course,
                seller.EnrollmentNumber,
                seller.Sem,
                seller.CreatedAt
            });
        }

        // Seller Updates Their Own Product Quantity
        [HttpPut("{sellerId}/update-product/{productId}")]
        public IActionResult UpdateSellerProduct(int sellerId, int productId, [FromBody] int newQty)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId && p.SellerId == sellerId);
            if (product == null)
                return NotFound(new { message = "Product not found for this seller." });

            product.Product_Qty = newQty;
            product.IsActive = newQty > 0;

            _context.SaveChanges();
            return Ok(new { message = "Product updated successfully.", isActive = product.IsActive });
        }
    }
}