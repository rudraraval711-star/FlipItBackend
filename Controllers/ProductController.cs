using FlipItBackend.Data;
using FlipItBackend.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace FlipItBackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        //SELLER: APPLY TO ADD PRODUCT (Pending approval)
        [HttpPost("request")]
        public async Task<IActionResult> RequestProduct([FromForm] ProductRequestForm request)
        {
            if (request == null)
                return BadRequest(new { message = "Invalid product data." });

            var seller = _context.Sellers.FirstOrDefault(s => s.SellerId == request.SellerId && s.IsActive);
            if (seller == null)
                return BadRequest(new { message = "Seller not found or inactive." });

            bool alreadyRequested = _context.ProductRequests.Any(p =>
                p.SellerId == request.SellerId &&
                p.Product_name == request.Product_name &&
                p.IsApproved == false
            );

            if (alreadyRequested)
                return BadRequest(new { message = "This product is already pending approval." });

            string imageUrl = "/images/placeholder.jpg"; // default

            if (request.Image != null && request.Image.Length > 0)
            {
                // Physical path to wwwroot/images
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(request.Image.FileName)}";
                var filePath = Path.Combine(uploadsFolder, fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await request.Image.CopyToAsync(stream);

                // Save URL path for frontend
                imageUrl = $"/images/{fileName}";
            }

            var productRequest = new ProductRequest
            {
                SellerId = request.SellerId,
                Product_name = request.Product_name,
                Product_description = request.Product_description,
                Product_category = request.Product_category,
                Price = request.Price,
                Product_Qty = request.Product_Qty,
                ImageUrl = imageUrl,   // <- frontend-ready URL
                IsApproved = false,
                RequestedAt = DateTime.Now
            };

            _context.ProductRequests.Add(productRequest);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Product request submitted successfully. Wait for admin approval." });
        }


        // -------------------- Form DTO --------------------
        public class ProductRequestForm
        {
            public int SellerId { get; set; }
            public string Product_name { get; set; } = string.Empty;
            public string Product_description { get; set; } = string.Empty;
            public string Product_category { get; set; } = string.Empty;
            public int Price { get; set; }
            public int Product_Qty { get; set; }
            public IFormFile? Image { get; set; }  // image upload
        }


        //SELLER: VIEW OWN APPROVED PRODUCTS
        [HttpGet("seller/{sellerId}")]
        public IActionResult GetProductsBySeller(int sellerId)
        {
            var products = _context.Products
                .Where(p => p.SellerId == sellerId)
                .Select(p => new
                {
                    p.ProductId,
                    p.Product_name,
                    p.Product_category,
                    p.Price,
                    p.Product_Qty,
                    p.IsActive,
                    p.CreatedAt
                })
                .ToList();

            return Ok(products);
        }

        //SELLER: VIEW OWN PENDING REQUESTS
        [HttpGet("pending/{sellerId}")]
        public IActionResult GetPendingRequests(int sellerId)
        {
            var pending = _context.ProductRequests
                .Where(r => r.SellerId == sellerId && r.IsApproved == false)
                .OrderByDescending(r => r.RequestedAt)
                .ToList();

            return Ok(pending);
        }

        //UPDATE PRODUCT QUANTITY
        [HttpPut("{productId}/update-qty")]
        public IActionResult UpdateQuantity(int productId, [FromBody] int newQty)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
                return NotFound(new { message = "Product not found." });

            product.Product_Qty = newQty;
            product.IsActive = newQty > 0;

            _context.SaveChanges();
            return Ok(new { message = $"Quantity updated to {newQty}", product.IsActive });
        }

        //USER: VIEW ACTIVE PRODUCTS
        [HttpGet("active")]
        public IActionResult GetActiveProducts()
        {
            var activeProducts = _context.Products
                .Where(p => p.IsActive)
                .Select(p => new
                {
                    p.ProductId,
                    p.ImageUrl,
                    p.Product_description,
                    p.Product_name,
                    p.Product_category,
                    p.Price,
                    p.Product_Qty
                })
                .ToList();

            return Ok(activeProducts);
        }
    }
}