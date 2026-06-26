using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }
       
        // GET ALL PRODUCTS
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = _context.Products
                .Include(p => p.Media)
                .Include(p => p.Reviews)
                .ToList();

            return Ok(products);
        }

        // GET PRODUCT BY ID
        [HttpGet("{id}")]
        public IActionResult GetProductById(int id)
        {
            var product = _context.Products
                .Include(p => p.Media)
                .Include(p => p.Reviews)
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }
        [HttpPost]
        public IActionResult AddProduct(ProductDto dto)
        {
            var product = new Product
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                Price = dto.Price,
                DiscountPercentage = dto.DiscountPercentage,
                Rating = dto.Rating,
                Stock = dto.Stock,
                Brand = dto.Brand,
                Sku = dto.Sku,
                Weight = dto.Weight,
                WarrantyInformation = dto.WarrantyInformation,
                ShippingInformation = dto.ShippingInformation,
                AvailabilityStatus = dto.AvailabilityStatus
            };

            _context.Products.Add(product);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Product Added Successfully"
            });
        }
        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, ProductDto dto)
        {
            var product = _context.Products
                .FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            product.Title = dto.Title;
            product.Description = dto.Description;
            product.Category = dto.Category;
            product.Price = dto.Price;
            product.DiscountPercentage = dto.DiscountPercentage;
            product.Rating = dto.Rating;
            product.Stock = dto.Stock;
            product.Brand = dto.Brand;
            product.Sku = dto.Sku;
            product.Weight = dto.Weight;
            product.WarrantyInformation = dto.WarrantyInformation;
            product.ShippingInformation = dto.ShippingInformation;
            product.AvailabilityStatus = dto.AvailabilityStatus;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Product Updated Successfully"
            });
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products
                .FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            var reviews = _context.ProductReviews
                .Where(r => r.ProductId == id);

            _context.ProductReviews.RemoveRange(reviews);

            var media = _context.ProductMedias
                .FirstOrDefault(m => m.ProductId == id);

            if (media != null)
            {
                _context.ProductMedias.Remove(media);
            }

            _context.Products.Remove(product);

            _context.SaveChanges();

            return Ok(new
            {
                message = "Product Deleted Successfully"
            });
        }    
    }
    }
