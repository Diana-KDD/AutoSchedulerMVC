using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class SubjectsController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public SubjectsController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Subject
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SubjectGetDTO>>> GetSubject()
    {
        var subjects = await _context.Subjects.AsNoTracking().Select(s => new SubjectGetDTO()
        {
            Id = s.Id,
            Name = s.Name,
            TotalHours = s.TotalHours,
            PreviousSubject = s.PreviousSubject != null ? s.PreviousSubject.Name : ""
        }).ToListAsync();
        return subjects;
    }

    // GET: api/Subject/5
    [HttpGet("{id}")]
    public async Task<ActionResult<SubjectDTO>> GetSubject(int id)
    {
        var subject = await _context.Subjects.FindAsync(id);

        if (subject == null)
        {
            return NotFound();
        }

        return new SubjectDTO()
        {
            Id = subject.Id,
            Name = subject.Name,
            TotalHours = subject.TotalHours,
            PreviousSubjectId = subject.PreviousSubjectId
        };
    }

    // PUT: api/Subject/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSubject(int? id, SubjectDTO subjectdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        if (SubjectNameExists(subjectdto.Name, id))
        {
            return BadRequest(new { message = "Предмет с этим названием уже существует" });
        }
        if(subjectdto.TotalHours <= 0)
        {
            return BadRequest(new { message = "Количество всех часов не может быть меньше или равно 0" });
        }

        Subject? subject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == id);
        if (subject is null)
        {
            return NotFound();
        }

        if (subjectdto.PreviousSubjectId != null && subjectdto.PreviousSubjectId != 0)
        {
            Subject? previousSubject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == subjectdto.PreviousSubjectId);
            if (previousSubject is null)
            {
                return NotFound();
            }
            subject.PreviousSubjectId = subjectdto.PreviousSubjectId;
            subject.PreviousSubject = previousSubject;
        }
        subject.Name = subjectdto.Name;
        subject.TotalHours = subjectdto.TotalHours;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SubjectExists(id))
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

    // POST: api/Subject
    [HttpPost]
    public async Task<ActionResult<SubjectDTO>> PostSubject(SubjectDTO subjectdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        if (SubjectNameExists(subjectdto.Name))
        {
            return BadRequest(new { message = "Предмет с этим названием уже существует" });
        }
        if (subjectdto.TotalHours <= 0)
        {
            return BadRequest(new { message = "Количество всех часов не может быть меньше или равно 0" });
        }
        Subject subject = new Subject()
        {
            Name = subjectdto.Name,
            TotalHours = subjectdto.TotalHours,
        };
        if (subjectdto.PreviousSubjectId != null && subjectdto.PreviousSubjectId != 0)
        {
            Subject? previousSubject = await _context.Subjects.FirstOrDefaultAsync(s => s.Id == subjectdto.PreviousSubjectId);
            if (previousSubject is null)
            {
                return NotFound();
            }
            subject.PreviousSubjectId = subjectdto.PreviousSubjectId;
            subject.PreviousSubject = previousSubject;
        }
        
        _context.Subjects.Add(subject);
        await _context.SaveChangesAsync();
        subjectdto.Id = subject.Id;

        return CreatedAtAction("GetSubject", new { id = subject.Id }, subjectdto);
    }

    // DELETE: api/Subject/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSubject(int? id)
    {
        var subject = await _context.Subjects.FindAsync(id);
        if (subject == null)
        {
            return NotFound();
        }

        _context.Subjects.Remove(subject);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SubjectExists(int? id)
    {
        return _context.Subjects.Any(e => e.Id == id);
    }
    private bool SubjectNameExists(string? name)
    {
        return _context.Subjects.Any(e => e.Name == name);
    }
    private bool SubjectNameExists(string? name, int? id)
    {
        var s = _context.Subjects.FirstOrDefault(e => e.Name == name);
        if (s is null)
            return false;
        if (s is not null && s.Id == id)
            return false;
        return true;
    }
}
