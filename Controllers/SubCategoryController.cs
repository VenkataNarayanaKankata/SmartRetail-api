using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubCategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SubCategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL SUB CATEGORIES
        [HttpGet]
        public IActionResult GetSubCategories()
        {
            var subCategories = _context.SubCategories
                .Include(s => s.Category)
                .OrderBy(s => s.DisplayOrder)
                .ToList();

            return Ok(subCategories);
        }

        // GET SUB CATEGORY BY ID
        [HttpGet("{id}")]
        public IActionResult GetSubCategoryById(int id)
        {
            var subCategory = _context.SubCategories
                .Include(s => s.Category)
                .FirstOrDefault(s => s.Id == id);

            if (subCategory == null)
            {
                return NotFound();
            }

            return Ok(subCategory);
        }

        // ADD SUB CATEGORY
        [HttpPost]
        public IActionResult AddSubCategory(SubCategoryDto dto)
        {
            var category = _context.Categories
                .FirstOrDefault(c => c.Id == dto.CategoryId);

            if (category == null)
            {
                return BadRequest(new
                {
                    message = "Invalid Category."
                });
            }

            var subCategory = new SubCategory
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                ImageUrl = dto.ImageUrl,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive
            };

            _context.SubCategories.Add(subCategory);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Sub Category Added Successfully"
            });
        }

        // UPDATE SUB CATEGORY
        [HttpPut("{id}")]
        public IActionResult UpdateSubCategory(int id, SubCategoryDto dto)
        {
            var subCategory = _context.SubCategories
                .FirstOrDefault(s => s.Id == id);

            if (subCategory == null)
            {
                return NotFound();
            }

            subCategory.Name = dto.Name;
            subCategory.CategoryId = dto.CategoryId;
            subCategory.ImageUrl = dto.ImageUrl;
            subCategory.DisplayOrder = dto.DisplayOrder;
            subCategory.IsActive = dto.IsActive;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Sub Category Updated Successfully"
            });
        }

        // DELETE SUB CATEGORY
        [HttpDelete("{id}")]
        public IActionResult DeleteSubCategory(int id)
        {
            var subCategory = _context.SubCategories
                .FirstOrDefault(s => s.Id == id);

            if (subCategory == null)
            {
                return NotFound();
            }

            _context.SubCategories.Remove(subCategory);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Sub Category Deleted Successfully"
            });
        }
        [HttpGet("category/{categoryId}")]
        public IActionResult GetByCategory(int categoryId)
        {
            var subCategories = _context.SubCategories
                .Where(s => s.CategoryId == categoryId && s.IsActive)
                .OrderBy(s => s.DisplayOrder)
                .ToList();

            return Ok(subCategories);
        }
    }
}