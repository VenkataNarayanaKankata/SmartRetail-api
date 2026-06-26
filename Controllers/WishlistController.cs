using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WishlistController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WishlistController(AppDbContext context)
        {
            _context = context;
        }


        // ADD TO WISHLIST
        [HttpPost]
        public async Task<IActionResult> AddToWishlist(
    Wishlist wishlist)
        {
            try
            {
                var existingItem =
                    await _context.Wishlists
                    .FirstOrDefaultAsync(x =>
                        x.UserEmail == wishlist.UserEmail &&
                        x.ProductId == wishlist.ProductId);

                if (existingItem != null)
                {
                    return BadRequest(
                        "Product already exists in wishlist"
                    );
                }

                await _context.Wishlists.AddAsync(wishlist);

                await _context.SaveChangesAsync();

                return Ok(wishlist);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET USER WISHLIST
        [HttpGet("{email}")]
        public async Task<IActionResult> GetWishlist(
            string email)
        {
            var items = await _context.Wishlists
                .Where(x =>
                    x.UserEmail == email)
                .ToListAsync();

            return Ok(items);
        }

        // REMOVE FROM WISHLIST
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWishlist(int id)
        {
            var item = await _context.Wishlists
                .FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            _context.Wishlists.Remove(item);

            await _context.SaveChangesAsync();

            return Ok("Removed From Wishlist");
        }
    }
    }
