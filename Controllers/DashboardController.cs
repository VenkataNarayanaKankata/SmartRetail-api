using Microsoft.AspNetCore.Mvc;
using StoreApi.Data;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetDashboardStats()
        {
            var totalUsers = _context.Users.Count();

            var totalProducts = _context.Products.Count();
       

            var totalOrders = _context.Orders.Count();

            var totalRevenue = _context.Orders
                .Sum(x => x.TotalAmount);

            return Ok(new
            {
                totalUsers,
                totalProducts,
                totalOrders,
                totalRevenue
            });
        }
    }
}