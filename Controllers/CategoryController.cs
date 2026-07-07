using Microsoft.AspNetCore.Mvc;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL CATEGORIES
        [HttpGet]
        public IActionResult GetCategories()
        {
            var categories = _context.Categories
                .OrderBy(c => c.Name)
                .ToList();

            return Ok(categories);
        }

        // GET CATEGORY BY ID
        [HttpGet("{id}")]
        public IActionResult GetCategoryById(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // ADD CATEGORY
        [HttpPost]
        public IActionResult AddCategory(CategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                ImageUrl = dto.ImageUrl,
                DisplayOrder = dto.DisplayOrder,
                IsActive = dto.IsActive
            };

            _context.Categories.Add(category);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Category Added Successfully"
            });
        }

        // UPDATE CATEGORY
        [HttpPut("{id}")]
        public IActionResult UpdateCategory(int id, CategoryDto dto)
        {
            var category = _context.Categories
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            category.Name = dto.Name;
            category.ImageUrl = dto.ImageUrl;
            category.DisplayOrder = dto.DisplayOrder;
            category.IsActive = dto.IsActive;

            _context.SaveChanges();

            return Ok(new
            {
                message = "Category Updated Successfully"
            });
        }

        // DELETE CATEGORY
        [HttpDelete("{id}")]
        public IActionResult DeleteCategory(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(c => c.Id == id);

            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return Ok(new
            {
                message = "Category Deleted Successfully"
            });
        }
    }
}