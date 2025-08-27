using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using web_api_license.Data;
using web_api_license.Models;

namespace web_api_license.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class MiningLicensesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MiningLicensesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/MiningLicenses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MiningLicense>>> GetMiningLicenses(
            [FromQuery] string? status = null,
            [FromQuery] string? region = null,
            [FromQuery] string? mineralType = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var query = _context.MiningLicenses.AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(l => l.Status.ToString() == status);

            if (!string.IsNullOrEmpty(region))
                query = query.Where(l => l.Region != null && l.Region.Contains(region));

            if (!string.IsNullOrEmpty(mineralType))
                query = query.Where(l => l.MineralType.ToString() == mineralType);

            var totalCount = await query.CountAsync();
            var licenses = await query
                .OrderBy(l => l.LicenseNumber)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            Response.Headers.Add("X-Total-Count", totalCount.ToString());
            Response.Headers.Add("X-Page", page.ToString());
            Response.Headers.Add("X-Page-Size", pageSize.ToString());

            return Ok(licenses);
        }

        // GET: api/MiningLicenses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MiningLicense>> GetMiningLicense(int id)
        {
            var miningLicense = await _context.MiningLicenses.FindAsync(id);

            if (miningLicense == null)
            {
                return NotFound();
            }

            return miningLicense;
        }

        // GET: api/MiningLicenses/number/ML-2024-001
        [HttpGet("number/{licenseNumber}")]
        public async Task<ActionResult<MiningLicense>> GetMiningLicenseByNumber(string licenseNumber)
        {
            var miningLicense = await _context.MiningLicenses
                .FirstOrDefaultAsync(l => l.LicenseNumber == licenseNumber);

            if (miningLicense == null)
            {
                return NotFound();
            }

            return miningLicense;
        }

        // POST: api/MiningLicenses
        [HttpPost]
        public async Task<ActionResult<MiningLicense>> PostMiningLicense(MiningLicense miningLicense)
        {
            // Проверка уникальности номера лицензии
            if (await _context.MiningLicenses.AnyAsync(l => l.LicenseNumber == miningLicense.LicenseNumber))
            {
                return Conflict(new { message = "License number already exists" });
            }

            miningLicense.CreatedAt = DateTime.UtcNow;
            miningLicense.LastUpdated = DateTime.UtcNow;

            _context.MiningLicenses.Add(miningLicense);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMiningLicense), new { id = miningLicense.Id }, miningLicense);
        }

        // PUT: api/MiningLicenses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMiningLicense(int id, MiningLicense miningLicense)
        {
            if (id != miningLicense.Id)
            {
                return BadRequest();
            }

            // Проверка уникальности номера лицензии (исключая текущую запись)
            if (await _context.MiningLicenses.AnyAsync(l => l.LicenseNumber == miningLicense.LicenseNumber && l.Id != id))
            {
                return Conflict(new { message = "License number already exists" });
            }

            miningLicense.LastUpdated = DateTime.UtcNow;
            _context.Entry(miningLicense).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MiningLicenseExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/MiningLicenses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMiningLicense(int id)
        {
            var miningLicense = await _context.MiningLicenses.FindAsync(id);
            if (miningLicense == null)
            {
                return NotFound();
            }

            _context.MiningLicenses.Remove(miningLicense);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/MiningLicenses/expiring
        [HttpGet("expiring")]
        public async Task<ActionResult<IEnumerable<MiningLicense>>> GetExpiringLicenses(
            [FromQuery] int days = 30)
        {
            var targetDate = DateTime.UtcNow.AddDays(days);
            var licenses = await _context.MiningLicenses
                .Where(l => l.ExpiryDate != null && l.ExpiryDate <= targetDate && l.Status == LicenseStatus.Active)
                .OrderBy(l => l.ExpiryDate)
                .ToListAsync();

            return Ok(licenses);
        }

        // GET: api/MiningLicenses/stats
        [HttpGet("stats")]
        public async Task<ActionResult<object>> GetStats()
        {
            var stats = new
            {
                TotalLicenses = await _context.MiningLicenses.CountAsync(),
                ActiveLicenses = await _context.MiningLicenses.CountAsync(l => l.Status == LicenseStatus.Active),
                ExpiredLicenses = await _context.MiningLicenses.CountAsync(l => l.Status == LicenseStatus.Expired),
                ByMineralType = await _context.MiningLicenses
                    .GroupBy(l => l.MineralType)
                    .Select(g => new { MineralType = g.Key.ToString(), Count = g.Count() })
                    .ToListAsync(),
                ByRegion = await _context.MiningLicenses
                    .Where(l => l.Region != null)
                    .GroupBy(l => l.Region)
                    .Select(g => new { Region = g.Key, Count = g.Count() })
                    .ToListAsync()
            };

            return Ok(stats);
        }

        private bool MiningLicenseExists(int id)
        {
            return _context.MiningLicenses.Any(e => e.Id == id);
        }
    }
}