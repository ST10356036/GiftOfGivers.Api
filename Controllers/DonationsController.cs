
using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Api.Data;
using GiftOfGivers.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace GiftOfGivers.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DonationsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public DonationsController(AppDbContext db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> CreateDonation(CreateDonationDto dto)
        {
            var donor = await _db.Users.FindAsync(dto.DonorUserID);
            if (donor == null) return BadRequest("Invalid donor");

            var donation = new Donation
            {
                DonorUserID = dto.DonorUserID,
                Amount = dto.Amount,
                Currency = dto.Currency ?? "ZAR",
                Method = dto.Method,
                Reference = dto.Reference,
                ProjectID = dto.ProjectID
            };
            _db.Donations.Add(donation);
            await _db.SaveChangesAsync();
            return Ok(donation);
        }

        [HttpGet("by-donor/{donorId}")]
        public async Task<IActionResult> ByDonor(int donorId)
        {
            var list = await _db.Donations.Where(d => d.DonorUserID == donorId).ToListAsync();
            return Ok(list);
        }
    }

    public record CreateDonationDto(int DonorUserID, decimal Amount, string Currency, string Method, string Reference, int? ProjectID);
}
