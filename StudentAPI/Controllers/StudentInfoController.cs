using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentInfosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentInfosController(AppDbContext context)
        {
            _context = context;
        }

        //read
        [HttpGet("{id?}")]
        public async Task<ActionResult<IEnumerable<StudentInfo>>> GetStudentInfos(int? id)
        {
            if (id == null || id == 0)
                return await _context.StudentInfos.Take(5).ToListAsync();

            var student = await _context.StudentInfos.FindAsync(id.Value);
            if (student == null) return NotFound();

            return new List<StudentInfo> { student };
        }

        //create
        [HttpPost]
        public async Task<ActionResult<StudentInfo>> CreateStudentInfo(StudentInfo studentInfo)
        {
            _context.StudentInfos.Add(studentInfo);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentInfos),
                new { id = studentInfo.Id }, studentInfo);
        }

        //update
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentInfo(int id, StudentInfo studentInfo)
        {
            if (id != studentInfo.Id) return BadRequest();

            _context.Entry(studentInfo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        //delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentInfo(int id)
        {
            var student = await _context.StudentInfos.FindAsync(id);
            if (student == null) return NotFound();

            _context.StudentInfos.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}

