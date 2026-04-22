using Awc_Crm_Api.Data;
using Awc_Crm_Api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeadSourceController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public LeadSourceController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/LeadSource
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LeadSource>>> GetLeadSources()
        {
            return await _context.LeadSources.ToListAsync();
        }

        // GET: api/LeadSource/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LeadSource>> GetLeadSource(int id)
        {
            var leadSource = await _context.LeadSources.FindAsync(id);

            if (leadSource == null)
                return NotFound();

            return leadSource;
        }

        // POST: api/LeadSource
        [HttpPost]
        public async Task<ActionResult<LeadSource>> CreateLeadSource(LeadSource leadSource)
        {
            leadSource.CREATED_AT = DateTime.Now;
            _context.LeadSources.Add(leadSource);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLeadSource), new { id = leadSource.LS_ID }, leadSource);
        }

        // PUT: api/LeadSource/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLeadSource(int id, LeadSource leadSource)
        {
            if (id != leadSource.LS_ID)
                return BadRequest();

            _context.Entry(leadSource).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LeadSourceExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/LeadSource/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeadSource(int id)
        {
            var leadSource = await _context.LeadSources.FindAsync(id);
            if (leadSource == null)
                return NotFound();

            _context.LeadSources.Remove(leadSource);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LeadSourceExists(int id) => _context.LeadSources.Any(e => e.LS_ID == id);
    }
}
