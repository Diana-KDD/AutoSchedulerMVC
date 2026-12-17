using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class GroupsController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public GroupsController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Group
    [HttpGet]
    public async Task<ActionResult<IEnumerable<GroupGetDTO>>> GetGroup()
    {
        var groups = await _context.Groups.AsNoTracking().Select(g => new GroupGetDTO()
        {
            Id = g.Id,
            Name = g.Name,
            StudentNumber = g.StudentNumber,
            Course = g.Course != null ? g.Course.Number : null,
            Specialty = g.Specialty != null ? g.Specialty.Name : ""
        }).ToListAsync();

        return groups;
    }

    // GET: api/Group/5
    [HttpGet("{id}")]
    public async Task<ActionResult<GroupDTO>> GetGroup(int id)
    {
        var group = await _context.Groups.FindAsync(id);

        if (group == null)
        {
            return NotFound();
        }

        return new GroupDTO()
        {
            Id = group.Id,
            CourseId = group.CourseId,
            SpecialtyId = group.SpecialtyId,
            Name = group.Name,
            StudentNumber = group.StudentNumber
        };
    }

    // PUT: api/Group/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutGroup(int? id, GroupDTO groupdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        if (groupdto.StudentNumber <= 0)
        {
            return BadRequest(new { message = "Количество студентов не может быть меньше или равно 0" });
        }

        Group? group = await _context.Groups.FirstOrDefaultAsync(s => s.Id == id);
        if (group is null)
        {
            return BadRequest(new { message = "Эта группа не была найдена" });
        }
        if (GroupNameExists(groupdto.Name, id))
        {
            return BadRequest(new { message = "Группа с этим названием уже существует" });
        }

        Specialty specialty = await _context.Specialties.FindAsync(groupdto.SpecialtyId);
        Course course = await _context.Courses.FindAsync(groupdto.CourseId);
        if(specialty == null || course == null)
        {
            return BadRequest(new { message = "Специальность или курс не были найдены" });
        }
       
        group.CourseId = groupdto.CourseId;
        group.Course = course;
        group.SpecialtyId = groupdto.SpecialtyId;
        group.Specialty = specialty;
        group.Name = groupdto.Name;
        group.StudentNumber = groupdto.StudentNumber;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!GroupExists(id))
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

    // POST: api/Group
    [HttpPost]
    public async Task<ActionResult<GroupDTO>> PostGroup(GroupDTO groupdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }

        if (groupdto.StudentNumber <= 0)
        {
            return BadRequest(new { message = "Количество студентов не может быть меньше или равно 0" });
        }
        if(GroupNameExists(groupdto.Name))
        {
            return BadRequest(new { message = "Группа с этим названием уже существует" });
        }

        Course course = await _context.Courses.FirstOrDefaultAsync(c => c.Id == groupdto.CourseId);
        Specialty specialty = await _context.Specialties.FirstOrDefaultAsync(c => c.Id == groupdto.SpecialtyId);

        if(course == null || specialty == null)
        {
            return BadRequest(new { message = "Курс или специальность не были найдены" });
        }

        var group = new Group() {  
            CourseId = groupdto.CourseId,
            Course = course,
            SpecialtyId = groupdto.SpecialtyId,
            Specialty = specialty,
            Name = groupdto.Name,
            StudentNumber = groupdto.StudentNumber
        };

        _context.Groups.Add(group);
        await _context.SaveChangesAsync();
        groupdto.Id = group.Id;

        return CreatedAtAction("GetGroup", new { id = group.Id }, groupdto);
    }

    // DELETE: api/Group/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGroup(int? id)
    {
        var group = await _context.Groups.FindAsync(id);
        if (group == null)
        {
            return NotFound();
        }

        _context.Groups.Remove(group);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool GroupExists(int? id)
    {
        return _context.Groups.Any(e => e.Id == id);
    }
    private bool GroupNameExists(string? name)
    {
        return _context.Groups.Any(e => e.Name == name);
    }
    private bool GroupNameExists(string? name, int? id)
    {
        var g = _context.Groups.FirstOrDefault(e => e.Name == name);
        if (g is null)
            return false;
        if (g is not null && g.Id == id)
            return false;
        return true;
    }
}
