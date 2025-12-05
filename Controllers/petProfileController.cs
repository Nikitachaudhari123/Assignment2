using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VetClinic.Data;

namespace VetClinic.Controllers
{
    [Route("api/petprofiles")]
    [ApiController]
    public class PetProfilesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PetProfilesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/petprofiles/2
        [HttpGet("{petId}")]
        public async Task<IActionResult> GetProfileByPet(int petId)
        {
            var profile = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (profile == null)
                return NotFound();

            return Ok(profile);
        }

        // POST: api/petprofiles
        [HttpPost]
        public async Task<IActionResult> CreateOrReplace(PetProfile newProfile)
        {
            var existing = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == newProfile.PetId);

            if (existing != null)
            {
                existing.VetNotes = newProfile.VetNotes;
                _context.Update(existing);
            }
            else
            {
                _context.PetProfiles.Add(newProfile);
            }

            await _context.SaveChangesAsync();
            return Ok(newProfile);
        }

        // PUT: api/petprofiles/2
        [HttpPut("{petId}")]
        public async Task<IActionResult> UpdateProfile(int petId, PetProfile profile)
        {
            var existing = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (existing == null)
                return NotFound();

            existing.VetNotes = profile.VetNotes;
            await _context.SaveChangesAsync();

            return Ok(existing);
        }


        // DELETE: api/petprofiles/2
        [HttpDelete("{petId}")]
        public async Task<IActionResult> Delete(int petId)
        {
            var profile = await _context.PetProfiles
                .FirstOrDefaultAsync(p => p.PetId == petId);

            if (profile == null)
                return NotFound();

            _context.PetProfiles.Remove(profile);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
