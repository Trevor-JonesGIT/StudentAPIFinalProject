using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HobbiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public HobbiesController(AppDbContext context)
        {
            _context = context;
        }

        //read
        [HttpGet("{id?}")]
        public async Task<ActionResult<IEnumerable<Hobbies>>> GetHobbies(int? id)
        {
            if (id == null || id == 0)
                return await _context.Hobbies.Take(5).ToListAsync();

            var hobby = await _context.Hobbies.FindAsync(id.Value);
            if (hobby == null) return NotFound();

            return new List<Hobbies> { hobby };
        }

        //create
        [HttpPost]
        public async Task<ActionResult<Hobbies>> CreateHobby(Hobbies hobby)
        {
            _context.Hobbies.Add(hobby);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetHobbies),
                new { id = hobby.Id }, hobby);
        }

        //update
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHobby(int id, Hobbies hobby)
        {
            if (id != hobby.Id) return BadRequest();

            _context.Entry(hobby).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHobby(int id)
        {
            var hobby = await _context.Hobbies.FindAsync(id);
            if (hobby == null) return NotFound();

            _context.Hobbies.Remove(hobby);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}


