using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class CoursesController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public CoursesController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Course
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourse()
    {
        return await _context.Courses.ToListAsync();
    }

    // GET: api/Course/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);

        if (course == null)
        {
            return NotFound();
        }

        return course;
    }

    // PUT: api/Course/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCourse(int? id, Course course)
    {

        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }

        Course courseUpdate = await _context.Courses.FirstOrDefaultAsync(c => c.Id == id);
        if(courseUpdate is null)
        {
            return NotFound();
        }
        if (await CourseNumberExistsAsync(course.Number, id))
        {
            return BadRequest(new { message = "Курс с таким номером уже существует" });
        }

        courseUpdate.Number = course.Number;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CourseExists(id))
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

    // POST: api/Course
    [HttpPost]
    public async Task<ActionResult<Course>> PostCourse(Course course)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }

        if(CourseNumberExists(course.Number))
        {
            return BadRequest(new { message = "Курс с таким номером уже существует" });
        }

        _context.Courses.Add(course);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetCourse", new { id = course.Id }, course);
    }

    // DELETE: api/Course/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int? id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return NotFound();
        }

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CourseExists(int? id)
    {
        return _context.Courses.Any(e => e.Id == id);
    }

    private bool CourseNumberExists(int? number)
    {
        return _context.Courses.Any(e => e.Number == number);
    }
    private async Task<bool> CourseNumberExistsAsync(int? number, int? id)
    {
        var c = await _context.Courses.FirstOrDefaultAsync(e => e.Number == number);
        if (c is null)
            return false;
        if (c is not null && c.Id == id)
            return false;
        return true;
    }
}
