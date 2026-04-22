using Awc_Crm_Api.Data;
using Awc_Crm_Api.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Awc_Crm_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AwcEmployeeController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public AwcEmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ GET ALL
        [HttpGet("getAWcId")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _context.TechPersons.ToListAsync();
            return Ok(data);
        }

        // ✅ GET BY ID
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _context.TechPersons.FindAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        // ✅ CREATE
        [HttpPost]
        public async Task<IActionResult> Create(TechPersonAwc model)
        {
            model.CreatedAt = DateTime.UtcNow;
            model.Active = true;

            _context.TechPersons.Add(model);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = model.TechpId }, model);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TechPersonAwc model)
        {
            var existing = await _context.TechPersons.FindAsync(id);
            if (existing == null) return NotFound();

            existing.TechpersonAwcId = model.TechpersonAwcId;
            existing.TechpersonName = model.TechpersonName;
            existing.Active = model.Active;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }

        // ✅ DELETE (Soft delete recommended)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _context.TechPersons.FindAsync(id);
            if (existing == null) return NotFound();

            // Soft delete
            existing.Active = false;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
