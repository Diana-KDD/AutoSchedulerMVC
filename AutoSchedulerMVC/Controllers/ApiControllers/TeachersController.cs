using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class TeachersController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public TeachersController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Teacher
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeacherGetDTO>>> GetTeacher()
    {
        var teachers = await _context.Teachers.AsNoTracking().Select(t => new TeacherGetDTO()
        {
            Id = t.Id,
            LastName = t.LastName,
            FirstName = t.FirstName,
            MiddleName = t.MiddleName,
            HoursAkademMinInWeek = t.HoursAkademMinInWeek,
            HoursAkademMaxInWeek = t.HoursAkademMaxInWeek,
        }).ToListAsync();

        foreach(var teacher in teachers)
        {
            var subj = await _context.TeacherSubjects.Where(ts => ts.TeacherId == teacher.Id)
                .Select(ts=> new SubjectDTO()
                {
                    Id = ts.Subject.Id,
                    Name = ts.Subject.Name,
                    TotalHours = ts.Subject.TotalHours,
                    PreviousSubjectId = ts.Subject.PreviousSubjectId
                }).ToListAsync();
            teacher.subjects.AddRange(subj);
        }

        return teachers;
    }

    // GET: api/Teacher/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TeacherDTO>> GetTeacher(int id)
    {
        var teacher = await _context.Teachers.FindAsync(id);

        if (teacher == null)
        {
            return NotFound();
        }

        return new TeacherDTO()
        {
            Id = teacher.Id,
            LastName = teacher.LastName,
            FirstName = teacher.FirstName,
            MiddleName = teacher.MiddleName,
            HoursAkademMinInWeek = teacher.HoursAkademMinInWeek,
            HoursAkademMaxInWeek = teacher.HoursAkademMaxInWeek,
        };
    }

    // PUT: api/Teacher/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTeacher(int? id, TeacherDTO teacherdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "ћодель невалидна" });
        }
        Teacher? teacherUpdate = await _context.Teachers.FirstOrDefaultAsync(s => s.Id == id);
        if (teacherUpdate is null)
        {
            return BadRequest(new { message = "Ётот предмет не был найдена" });
        }
        if(teacherdto.HoursAkademMinInWeek <= 0)
        {
            return BadRequest(new { message = "ћинимальное количество академических часов не может быть меньше или равно 0" });
        }
        if (teacherdto.HoursAkademMaxInWeek < teacherdto.HoursAkademMinInWeek)
        {
            return BadRequest(new { message = "ћаксимальное количество академических часов не может быть меньше минимального количества" });
        }

        teacherUpdate.LastName = teacherdto.LastName;
        teacherUpdate.FirstName = teacherdto.FirstName;
        teacherUpdate.MiddleName = teacherdto.MiddleName;
        teacherUpdate.HoursAkademMinInWeek = teacherdto.HoursAkademMinInWeek;
        teacherUpdate.HoursAkademMaxInWeek = teacherdto.HoursAkademMaxInWeek;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!TeacherExists(id))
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

    // POST: api/Teacher
    [HttpPost]
    public async Task<ActionResult<TeacherDTO>> PostTeacher(TeacherDTO teacherdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "ћодель невалидна" });
        }

        if (teacherdto.HoursAkademMinInWeek <= 0)
        {
            return BadRequest(new { message = "ћинимальное количество академических часов не может быть меньше или равно 0" });
        }
        if (teacherdto.HoursAkademMaxInWeek < teacherdto.HoursAkademMinInWeek)
        {
            return BadRequest(new { message = "ћаксимальное количество академических часов не может быть меньше минимального количества" });
        }

        Teacher teacher = new()
        {
            LastName = teacherdto.LastName,
            FirstName = teacherdto.FirstName,
            MiddleName = teacherdto.MiddleName,
            HoursAkademMinInWeek = teacherdto.HoursAkademMinInWeek,
            HoursAkademMaxInWeek = teacherdto.HoursAkademMaxInWeek
        };

        _context.Teachers.Add(teacher);

        await _context.SaveChangesAsync();
        teacherdto.Id = teacher.Id;
        return CreatedAtAction("GetTeacher", new { id = teacher.Id }, teacherdto);
    }

    // DELETE: api/Teacher/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTeacher(int? id)
    {
        var teacher = await _context.Teachers.FindAsync(id);
        if (teacher == null)
        {
            return NotFound();
        }

        _context.Teachers.Remove(teacher);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool TeacherExists(int? id)
    {
        return _context.Teachers.Any(e => e.Id == id);
    }

    // GET: api/Teacher/5/Subjects
    [HttpGet("{teacherId}/Subjects")]
    public async Task<ActionResult<IEnumerable<SubjectDTO>>> GetTeacherSubjects(int? teacherId)
    {
        if(teacherId is null)
        {
            return BadRequest(new { message = "ѕреподаватель не был получен" });
        }

        var subjects = await _context.TeacherSubjects
            .Where(ts => ts.TeacherId == teacherId)
            .Select(ts => new SubjectDTO()
            {
                Id = ts.Subject.Id,
                Name = ts.Subject.Name,
                TotalHours = ts.Subject.TotalHours,
                PreviousSubjectId = ts.Subject.PreviousSubjectId
            }).ToListAsync();
        return subjects;
    }

    // POST: api/Teacher/5/Subject/3
    [HttpPost("{teacherId}/Subject/{subjectId}")]
    public async Task<ActionResult<TeacherSubjectDTO>> PostTeacherSubject(int? teacherId, int? subjectId)
    {
        if(teacherId == null || subjectId == null)
        {
            return BadRequest(new { message = "ѕреподаватель или предмет не были получены" });
        }

        Teacher? teacher = await _context.Teachers.FindAsync(teacherId);
        Subject? subject = await _context.Subjects.FindAsync(subjectId);

        if(teacher == null || subject == null)
        {
            return BadRequest(new { message = "ѕреподаватель или предмет не были найдены" });
        }
        if (_context.TeacherSubjects.Any(ts => ts.TeacherId == teacherId && ts.SubjectId == subjectId))
        {
            return BadRequest(new { message = "—в€зь уже существует" });
        }

        _context.TeacherSubjects.Add(new TeacherSubject
        {
            TeacherId = (int)teacherId,
            Teacher = teacher,
            SubjectId = (int)subjectId,
            Subject = subject
        });
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetTeacherSubject", new { id = new { teacherId, subjectId } },
            new TeacherSubjectDTO() { TeacherId = (int)teacherId, SubjectId = (int)subjectId });
    }

    // POST: api/Teacher/5/Subjects
    [HttpPost("{teacherId}/Subjects")]
    public async Task<ActionResult<TeacherSubjectDTO>> PostTeacherSubjects(int? teacherId, List<SubjectDTO> subjects)
    {
        if (teacherId == null || subjects == null || subjects.Count <= 0)
        {
            return BadRequest(new { message = "ѕреподаватель или предмет не были получены" });
        }

        Teacher? teacher = await _context.Teachers.FindAsync(teacherId);
        List<TeacherSubject> teacherSubjects = new List<TeacherSubject>();
        foreach(var item in subjects)
        {
            Subject? subject = await _context.Subjects.FindAsync(item.Id);
            if (teacher == null || subject == null)
            {
                return NotFound();
            }
            if(!_context.TeacherSubjects.Any(ts=>ts.TeacherId == teacherId && ts.SubjectId == item.Id))
            {
                teacherSubjects.Add(new TeacherSubject
                {
                    TeacherId = (int)teacherId,
                    Teacher = teacher,
                    SubjectId = (int)item.Id,
                    Subject = subject
                });
            }
        }
        
        await _context.TeacherSubjects.AddRangeAsync(teacherSubjects);
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetTeacherSubjects", new { id = teacherId }, new {message = "Success"});
    }

    // DELETE: api/Teacher/5/Subject/3
    [HttpDelete("{teacherId}/Subject/{subjectId}")]
    public async Task<ActionResult<TeacherSubjectDTO>> DeleteTeacherSubject(int? teacherId, int? subjectId)
    {
        if (teacherId == null || subjectId == null)
        {
            return BadRequest(new { message = "ѕреподаватель или предмет не были получены" });
        }

        TeacherSubject? teacherSubject = await _context.TeacherSubjects
            .FirstOrDefaultAsync(ts=> ts.TeacherId == teacherId && ts.SubjectId == subjectId);

        if (teacherSubject == null)
        {
            return NotFound();
        }

        _context.Remove(teacherSubject);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
