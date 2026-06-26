using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return Ok(orders);
        }
        [HttpPost]
        public async Task<IActionResult> PlaceOrder(
    PlaceOrderDto dto)
        {
            var cartItems = await _context.Carts
                .Where(c => c.UserEmail == dto.UserEmail)
                .ToListAsync();

            if (!cartItems.Any())
            {
                return BadRequest("Cart is empty");
            }

            var order = new Order
            {
                UserEmail = dto.UserEmail,

                OrderDate = DateTime.Now,

                Status = "Placed",

                TotalAmount = cartItems.Sum(
                    c => c.TotalPrice
                ),

                PaymentMethod = dto.PaymentMethod,

                PaymentStatus = dto.PaymentStatus,

                ShippingAddress = dto.ShippingAddress
            };

            _context.Orders.Add(order);

            await _context.SaveChangesAsync();

            foreach (var item in cartItems)
            {
                var orderItem = new OrderItem
                {
                    OrderId = order.Id,

                    ProductTitle = item.ProductTitle,

                    Price = item.Price,

                    Quantity = item.Quantity,

                    TotalPrice = item.TotalPrice,

                    ImageUrl = item.ImageUrl
                };

                _context.OrderItems.Add(orderItem);
            }

            await _context.SaveChangesAsync();

            _context.Carts.RemoveRange(cartItems);

            await _context.SaveChangesAsync();

            return Ok(order);
        }
        [HttpGet("{email}")]
        public async Task<IActionResult> GetOrders(string email)
        {
            var orders = await _context.Orders
                .Where(o => o.UserEmail == email)
                .ToListAsync();

            return Ok(orders);
        }
        [HttpGet("details/{orderId}")]
        public async Task<IActionResult> GetOrderDetails(int orderId)
        {
            var items = await _context.OrderItems
                .Where(o => o.OrderId == orderId)
                .ToListAsync();

            return Ok(items);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders
                .FindAsync(id);

            if (order == null)
            {
                return NotFound("Order not found");
            }

            var orderItems = await _context.OrderItems
                .Where(x => x.OrderId == id)
                .ToListAsync();

            _context.OrderItems.RemoveRange(orderItems);

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();

            return Ok("Order Deleted Successfully");
        }
        [HttpPut("status/{id}")]
        public async Task<IActionResult> UpdateOrderStatus(
    int id,
    string status)
        {
            var order = await _context.Orders
                .FindAsync(id);

            if (order == null)
            {
                return NotFound("Order not found");
            }

            order.Status = status;

            await _context.SaveChangesAsync();

            return Ok(order);
        }
    }
}
