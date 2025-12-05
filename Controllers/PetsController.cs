using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;

namespace VetClinic.Controllers
{
    [Route("api/pets")]
    [ApiController]
    public class PetsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PetsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/pets
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var pets = await _context.Pets
                .Include(p => p.VetDoctor)
                .Include(p => p.Profile)
                .ToListAsync();

            return Ok(pets);
        }

        // GET: api/pets/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pet = await _context.Pets
                .Include(p => p.VetDoctor)
                .Include(p => p.Profile)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pet == null)
                return NotFound();

            return Ok(pet);
        }

        // POST: api/pets
        [HttpPost]
        public async Task<IActionResult> Create(Pet pet)
        {
            // ensure VetDoctor exists
            bool doctorExists = await _context.VetDoctors
                .AnyAsync(v => v.Id == pet.VetDoctorId);

            if (!doctorExists)
                return BadRequest("VetDoctorId does not exist.");

            _context.Pets.Add(pet);
            await _context.SaveChangesAsync();
            return Ok(pet);
        }

        // PUT: api/pets/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePet(int id, Pet pet)
        {
            if (id != pet.Id)
                return BadRequest();

            var exists = await _context.Pets.AnyAsync(x => x.Id == id);
            if (!exists) return NotFound();

            _context.Entry(pet).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(pet);
        }


        // DELETE: api/pets/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var pet = await _context.Pets.FindAsync(id);
            if (pet == null)
                return NotFound();

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
