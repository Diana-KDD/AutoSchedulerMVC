using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Models;
using AutoSchedulerMVC.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class CurriculumsController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public CurriculumsController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Curriculum
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CurriculumGetDTO>>> GetCurriculum()
    {
        return await _context.Curriculums.Select(c => new CurriculumGetDTO()
        {
            Id = c.Id,
            HoursAkademPerWeek = c.HoursAkademPerWeek,
            HalfYear = c.HalfYear,
            Part = c.Part,
            Specialty = c.Specialty != null ? c.Specialty.Name : "",
            Course = c.Course != null ? c.Course.Number : null,
            Subject = c.Subject != null ? c.Subject.Name : ""
        }).ToListAsync();
    }

    // GET: api/Curriculum/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CurriculumDTO>> GetCurriculum(int id)
    {
        var curriculum = await _context.Curriculums.FindAsync(id);

        if (curriculum == null)
        {
            return NotFound();
        }

        return new CurriculumDTO() {
            Id = curriculum.Id,
            SpecialtyId = curriculum.SpecialtyId,
            CourseId = curriculum.CourseId,
            SubjectId = curriculum.SubjectId,
            HoursAkademPerWeek = curriculum.HoursAkademPerWeek,
            HalfYear = curriculum.HalfYear,
            Part = curriculum.Part
        };
    }

    // PUT: api/Curriculum/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCurriculum(int? id, CurriculumDTO curriculumdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        Curriculum? c = await _context.Curriculums.FirstOrDefaultAsync(s => s.Id == id);
        if (c is null)
        {
            return NotFound();
        }
        Specialty? specialty = await _context.Specialties.FirstOrDefaultAsync(s => s.Id == curriculumdto.SpecialtyId);
        Course? course = await _context.Courses.FirstOrDefaultAsync(s => s.Id == curriculumdto.CourseId);
        Subject? subject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == curriculumdto.SubjectId);
        if(specialty is null || course is null || subject is null)
        {
            return NotFound();
        }
        if(curriculumdto.HoursAkademPerWeek <= 0)
        {
            return BadRequest(new { message = "Количество академических часов в неделю на предмет не может быть меньше или равно 0" });
        }
        if (await CurriculumDTOExists(curriculumdto, id))
        {
            return BadRequest(new { message = "Такой план уже существует" });
        }
        if(curriculumdto.HalfYear != 1 && curriculumdto.HalfYear != 2)
        {
            return BadRequest(new { message = "Такого полугодия нет" });
        }
        if (curriculumdto.Part != 1 && curriculumdto.Part != 2)
        {
            return BadRequest(new { message = "Такой части нет" });
        }

        c.SpecialtyId = curriculumdto.SpecialtyId;
        c.Specialty = specialty;
        c.CourseId = curriculumdto.CourseId;
        c.Course = course;
        c.SubjectId = curriculumdto.SubjectId;
        c.Subject = subject;
        c.HoursAkademPerWeek = curriculumdto.HoursAkademPerWeek;
        c.HalfYear = curriculumdto.HalfYear;
        c.Part = curriculumdto.Part;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!CurriculumDTOExists(id))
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

    // POST: api/CurriculumDTO
    [HttpPost]
    public async Task<ActionResult<CurriculumDTO>> PostCurriculum(CurriculumDTO curriculumdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }

        Specialty? specialty = await _context.Specialties.FindAsync(curriculumdto.SpecialtyId);
        Course? course = await _context.Courses.FindAsync(curriculumdto.CourseId);
        Subject? subject = await _context.Subjects.FindAsync(curriculumdto.SubjectId);
        if(specialty is null || course is null || subject is null)
        {
            return NotFound();
        }
        if (curriculumdto.HoursAkademPerWeek <= 0)
        {
            return BadRequest(new { message = "Количество академических часов в неделю на предмет не может быть меньше или равно 0" });
        }
        if (CurriculumDTOExists(curriculumdto))
        {
            return BadRequest(new { message = "Такой план уже существует" });
        }
        if (curriculumdto.HalfYear != 1 && curriculumdto.HalfYear != 2)
        {
            return BadRequest(new { message = "Такого полугодия нет" });
        }
        if (curriculumdto.Part != 1 && curriculumdto.Part != 2)
        {
            return BadRequest(new { message = "Такой части нет" });
        }

        Curriculum curriculum = new Curriculum()
        {
            SpecialtyId = curriculumdto.SpecialtyId,
            Specialty = specialty,
            CourseId = curriculumdto.CourseId,
            Course = course,
            SubjectId = curriculumdto.SubjectId,
            Subject = subject,
            HoursAkademPerWeek = curriculumdto.HoursAkademPerWeek,
            HalfYear = curriculumdto.HalfYear,
            Part = curriculumdto.Part
        };
        _context.Curriculums.Add(curriculum);
        await _context.SaveChangesAsync();
        curriculumdto.Id = curriculum.Id;

        return CreatedAtAction("GetCurriculum", new { id = curriculumdto.Id }, curriculumdto);
    }

    // DELETE: api/CurriculumDTO/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCurriculumDTO(int? id)
    {
        var curriculumdto = await _context.Curriculums.FindAsync(id);
        if (curriculumdto == null)
        {
            return NotFound();
        }

        _context.Curriculums.Remove(curriculumdto);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool CurriculumDTOExists(int? id)
    {
        return _context.Curriculums.Any(e => e.Id == id);
    }
    private bool CurriculumDTOExists(CurriculumDTO curriculum)
    {

        return _context.Curriculums.Any(c => c.SpecialtyId == curriculum.SpecialtyId
        && c.CourseId == curriculum.CourseId && c.SubjectId == curriculum.SubjectId);
    }
    private async Task<bool> CurriculumDTOExists(CurriculumDTO curriculum, int? id)
    {
        var c = await _context.Curriculums.FirstOrDefaultAsync(c => c.SpecialtyId == curriculum.SpecialtyId
        && c.CourseId == curriculum.CourseId && c.SubjectId == curriculum.SubjectId);
        if (c is null)
            return false;
        if (c is not null && c.Id == id)
            return false;
        return true;
    }
}
