using Microsoft.AspNetCore.Mvc;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ImportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ImportController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult ImportProducts([FromBody] ProductImportDto data)
        {
            if (data == null || data.Products == null || !data.Products.Any())
            {
                return BadRequest("No products found in request");
            }

            foreach (var item in data.Products)
            {
                // Find or Create Category
                var category = _context.Categories
                    .FirstOrDefault(c => c.Name == item.Category);

                if (category == null)
                {
                    category = new Category
                    {
                        Name = item.Category,
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.Categories.Add(category);
                    _context.SaveChanges();
                }

                // Find or Create Default SubCategory
                var subCategory = _context.SubCategories
                    .FirstOrDefault(s =>
                        s.CategoryId == category.Id &&
                        s.Name == "General");

                if (subCategory == null)
                {
                    subCategory = new SubCategory
                    {
                        Name = "General",
                        CategoryId = category.Id,
                        DisplayOrder = 1,
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    };

                    _context.SubCategories.Add(subCategory);
                    _context.SaveChanges();
                }
                var product = new Product
                {
                    Title = item.Title,
                    Description = item.Description,

                    CategoryId = category.Id,
                    SubCategoryId = subCategory.Id,

                    Price = item.Price,
                    DiscountPercentage = item.DiscountPercentage,
                    Rating = item.Rating,
                    Stock = item.Stock,
                    Brand = item.Brand,
                    Sku = item.Sku,
                    Weight = item.Weight,
                    WarrantyInformation = item.WarrantyInformation,
                    ShippingInformation = item.ShippingInformation,
                    AvailabilityStatus = item.AvailabilityStatus
                };

                _context.Products.Add(product);
                _context.SaveChanges();

                var media = new ProductMedia
                {
                    ProductId = product.Id,
                    Thumbnail = item.Thumbnail,
                    ImageUrl = item.Images?.FirstOrDefault(),
                    ReturnPolicy = item.ReturnPolicy,
                    MinimumOrderQuantity = item.MinimumOrderQuantity,
                    Barcode = item.Meta?.Barcode,
                    QrCode = item.Meta?.QrCode
                };

                _context.ProductMedias.Add(media);

                if (item.Reviews != null)
                {
                    foreach (var review in item.Reviews)
                    {
                        var reviewEntity = new ProductReview
                        {
                            ProductId = product.Id,
                            Rating = review.Rating,
                            Comment = review.Comment,
                            ReviewerName = review.ReviewerName,
                            ReviewerEmail = review.ReviewerEmail,
                            ReviewDate = DateTime.Now
                        };

                        _context.ProductReviews.Add(reviewEntity);
                    }
                }
            }

            _context.SaveChanges();

            return Ok(new
            {
                Message = "Products Imported Successfully",
                Count = data.Products.Count
            });
        }
    }
}