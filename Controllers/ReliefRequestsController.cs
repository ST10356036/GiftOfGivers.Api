
using Microsoft.AspNetCore.Mvc;
using GiftOfGivers.Api.Data;
using GiftOfGivers.Api.Models;

namespace GiftOfGivers.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReliefRequestsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ReliefRequestsController(AppDbContext db) => _db = db;

        [HttpPost]
        public async Task<IActionResult> Create(ReliefRequestDto dto)
        {
            var rr = new ReliefRequest
            {
                RequesterName = dto.RequesterName,
                RequesterContact = dto.RequesterContact,
                Description = dto.Description,
                SeverityScore = dto.SeverityScore,
                LocationID = dto.LocationID,
                CreatedByUserID = dto.CreatedByUserID
            };
            _db.ReliefRequests.Add(rr);
            await _db.SaveChangesAsync();
            return Ok(rr);
        }
    }

    public record ReliefRequestDto(string RequesterName, string RequesterContact, string Description, int SeverityScore, int? LocationID, int CreatedByUserID);
}
