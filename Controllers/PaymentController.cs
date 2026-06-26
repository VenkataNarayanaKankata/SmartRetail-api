using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PaymentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> MakePayment(
            PaymentDto dto)
        {
            var payment = new Payment
            {
                OrderId = dto.OrderId,
                UserEmail = dto.UserEmail,
                PaymentMethod = dto.PaymentMethod,
                Amount = dto.Amount,
                PaymentStatus = "Success",
                PaymentDate = DateTime.Now
            };

            await _context.Payments.AddAsync(payment);

            await _context.SaveChangesAsync();

            return Ok(payment);
        }

        [HttpGet("{email}")]
        public async Task<IActionResult> GetPayments(
            string email)
        {
            var payments = await _context.Payments
                .Where(x => x.UserEmail == email)
                .ToListAsync();

            return Ok(payments);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(
    int id,
    Payment updatedPayment)
        {
            var payment =
                await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            payment.PaymentStatus =
                updatedPayment.PaymentStatus;

            await _context.SaveChangesAsync();

            return Ok(payment);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(
    int id)
        {
            var payment =
                await _context.Payments.FindAsync(id);

            if (payment == null)
            {
                return NotFound();
            }

            _context.Payments.Remove(payment);

            await _context.SaveChangesAsync();

            return Ok("Payment Deleted");
        }
    }
}