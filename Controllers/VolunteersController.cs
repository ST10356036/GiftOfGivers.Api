
using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Api.Data;
using GiftOfGivers.Api.Models;

namespace GiftOfGivers.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VolunteersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public VolunteersController(AppDbContext db) => _db = db;

        [HttpPost("profile")]
        public async Task<IActionResult> CreateProfile(VolunteerProfileDto dto)
        {
            var profile = new VolunteerProfile
            {
                UserID = dto.UserID,
                Skills = dto.Skills,
                Certifications = dto.Certifications,
                Languages = dto.Languages,
                HomeLocationID = dto.HomeLocationID,
                Availability = dto.Availability
            };
            _db.VolunteerProfiles.Add(profile);
            await _db.SaveChangesAsync();
            return Ok(profile);
        }
    }

    public record VolunteerProfileDto(int UserID, string Skills, string Certifications, string Languages, int? HomeLocationID, string Availability);
}
