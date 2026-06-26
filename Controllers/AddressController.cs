using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StoreApi.Data;
using StoreApi.DTOs;
using StoreApi.Models;

namespace StoreApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AddressController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AddressController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> SaveAddress(AddressDto dto)
        {
            var address = new Address
            {
                UserEmail = dto.UserEmail,
                FullName = dto.FullName,
                Phone = dto.Phone,
                Street = dto.Street,
                City = dto.City,
                State = dto.State,
                Pincode = dto.Pincode
            };

            await _context.Addresses.AddAsync(address);

            await _context.SaveChangesAsync();

            return Ok(address);
        }

        [HttpGet("{email}")]
        public async Task<IActionResult> GetAddress(string email)
        {
            var address = await _context.Addresses
                .FirstOrDefaultAsync(
                    a => a.UserEmail == email
                );

            return Ok(address);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAddress(
    int id,
    Address updatedAddress)
        {
            var address = await _context.Addresses
                .FindAsync(id);

            if (address == null)
            {
                return NotFound("Address not found");
            }

            address.FullName =
                updatedAddress.FullName;

            address.Phone =
                updatedAddress.Phone;

            address.Street =
                updatedAddress.Street;

            address.City =
                updatedAddress.City;

            address.State =
                updatedAddress.State;

            address.Pincode =
                updatedAddress.Pincode;

            await _context.SaveChangesAsync();

            return Ok(address);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(
    int id)
        {
            var address = await _context.Addresses
                .FindAsync(id);

            if (address == null)
            {
                return NotFound("Address not found");
            }

            _context.Addresses.Remove(address);

            await _context.SaveChangesAsync();

            return Ok("Address Deleted");
        }
    }
}