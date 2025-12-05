using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;

namespace VetClinic.Controllers
{
    [Route("api/vetdoctors")]
    [ApiController]
    public class VetDoctorsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public VetDoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/vetdoctors
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var doctors = await _context.VetDoctors
                .Include(v => v.Pets)
                .ToListAsync();

            return Ok(doctors);
        }

        // GET: api/vetdoctors/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doctor = await _context.VetDoctors
                .Include(v => v.Pets)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (doctor == null)
                return NotFound();

            return Ok(doctor);
        }

        // POST: api/vetdoctors
        [HttpPost]
        public async Task<IActionResult> Create(VetDoctor vet)
        {
            _context.VetDoctors.Add(vet);
            await _context.SaveChangesAsync();
            return Ok(vet);
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, VetDoctor doctor)
        {
            if (id != doctor.Id)
                return BadRequest();

            var exists = await _context.VetDoctors.AnyAsync(v => v.Id == id);
            if (!exists) return NotFound();

            _context.Entry(doctor).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(doctor);
        }


        // DELETE: api/vetdoctors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.VetDoctors.FindAsync(id);
            if (doctor == null)
                return NotFound();

            _context.VetDoctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
