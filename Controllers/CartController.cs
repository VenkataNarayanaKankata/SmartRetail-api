using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(CartDto dto)
        {
            // CHECK IF PRODUCT ALREADY EXISTS
            var existingCartItem = await _context.Carts
                .FirstOrDefaultAsync(c =>
                    c.UserEmail == dto.UserEmail &&
                    c.ProductTitle == dto.ProductTitle);

            // IF PRODUCT EXISTS
            if (existingCartItem != null)
            {
                // INCREASE QUANTITY
                existingCartItem.Quantity += dto.Quantity;

                // UPDATE TOTAL PRICE
                existingCartItem.TotalPrice =
                    existingCartItem.Price *
                    existingCartItem.Quantity;

                await _context.SaveChangesAsync();

                return Ok(existingCartItem);
            }

            // NEW CART ITEM
            var cart = new Cart
            {
                UserEmail = dto.UserEmail,
                ProductTitle = dto.ProductTitle,
                Price = dto.Price,
                Quantity = dto.Quantity,
                ImageUrl = dto.ImageUrl,
                TotalPrice = dto.Price * dto.Quantity
            };

            await _context.Carts.AddAsync(cart);

            await _context.SaveChangesAsync();

            return Ok(cart);
        }

        [HttpGet("{email}")]
        public async Task<IActionResult> GetCart(string email)
        {
            var cartItems = await _context.Carts
                .Where(c => c.UserEmail == email)
                .ToListAsync();

            return Ok(cartItems);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCart(
            int id,
            CartDto dto)
        {
            var cartItem = await _context.Carts
                .FindAsync(id);

            if (cartItem == null)
            {
                return NotFound("Cart item not found");
            }

            // UPDATE VALUES
            cartItem.Quantity = dto.Quantity;

            cartItem.Price = dto.Price;

            // RECALCULATE TOTAL PRICE
            cartItem.TotalPrice =
                dto.Price * dto.Quantity;

            await _context.SaveChangesAsync();

            return Ok(cartItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCartItem(int id)
        {
            var cartItem = await _context.Carts
                .FindAsync(id);

            if (cartItem == null)
            {
                return NotFound("Cart item not found");
            }

            _context.Carts.Remove(cartItem);

            await _context.SaveChangesAsync();

            return Ok("Cart item deleted successfully");
        }
    }
}