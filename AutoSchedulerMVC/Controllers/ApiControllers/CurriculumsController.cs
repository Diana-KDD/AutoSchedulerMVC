using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.Models;
using AutoSchedulerMVC.Models.Enums;
using System.Threading.Tasks;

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
            HoursPerWeek = c.HoursPerWeek,
            HalfYear = (int)c.HalfYear,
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
            HoursPerWeek = curriculum.HoursPerWeek,
            HalfYear = (int)curriculum.HalfYear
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
        if(curriculumdto.HoursPerWeek <= 0)
        {
            return BadRequest(new { message = "Количество часов в неделю не может быть меньше или равно 0" });
        }
        if (await CurriculumDTOExists(curriculumdto, id))
        {
            return BadRequest(new { message = "Такой план уже существует" });
        }
        if(curriculumdto.HalfYear != 0 && curriculumdto.HalfYear != 1)
        {
            return BadRequest(new { message = "Такого полугодия нет" });
        }

        c.SpecialtyId = curriculumdto.SpecialtyId;
        c.Specialty = specialty;
        c.CourseId = curriculumdto.CourseId;
        c.Course = course;
        c.SubjectId = curriculumdto.SubjectId;
        c.Subject = subject;
        c.HoursPerWeek = curriculumdto.HoursPerWeek;
        c.HalfYear = curriculumdto.HalfYear == 0? HalfYearType.First:HalfYearType.Second;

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
        if (curriculumdto.HoursPerWeek <= 0)
        {
            return BadRequest(new { message = "Количество часов в неделю не может быть меньше или равно 0" });
        }
        if (CurriculumDTOExists(curriculumdto))
        {
            return BadRequest(new { message = "Такой план уже существует" });
        }
        if (curriculumdto.HalfYear != 0 && curriculumdto.HalfYear != 1)
        {
            return BadRequest(new { message = "Такого полугодия нет" });
        }

        Curriculum curriculum = new Curriculum()
        {
            SpecialtyId = curriculumdto.SpecialtyId,
            Specialty = specialty,
            CourseId = curriculumdto.CourseId,
            Course = course,
            SubjectId = curriculumdto.SubjectId,
            Subject = subject,
            HoursPerWeek = curriculumdto.HoursPerWeek,
            HalfYear = curriculumdto.HalfYear == 0 ? HalfYearType.First : HalfYearType.Second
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
