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
        foreach (var subject in subjects)
        {
            var eq = await _context.SubjectEquipments.Where(ae => ae.SubjectId == subject.Id)
                .Select(se => new EquipmentDTO()
                {
                    Id = se.Equipment.Id,
                    Name = se.Equipment.Name
                }).ToListAsync();
            subject.equipments.AddRange(eq);
        }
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

    // GET: api/Subject/5/Equipments
    [HttpGet("{subjectId}/Equipments")]
    public async Task<ActionResult<IEnumerable<EquipmentDTO>>> GetSubjectEquipments(int? subjectId)
    {
        if (subjectId is null)
        {
            return BadRequest(new { message = "Предмет не был получен" });
        }

        return await _context.SubjectEquipments
            .Where(ae => ae.SubjectId == subjectId)
            .Select(ae => new EquipmentDTO()
            {
                Id = ae.Equipment.Id,
                Name = ae.Equipment.Name
            }).ToListAsync();
    }

    // POST: api/Subject/5/Equipments/3
    [HttpPost("{subjectId}/Equipment/{equipmentId}")]
    public async Task<ActionResult<SubjectEquipmentsDTO>> PostSubjectEquipment(int? subjectId, int? equipmentId)
    {
        if (subjectId == null || equipmentId == null)
        {
            return BadRequest(new { message = "Предмет или оборудование не были получены" });
        }

        Subject? subject = await _context.Subjects.FindAsync(subjectId);
        Equipment? equipment = await _context.Equipments.FindAsync(equipmentId);

        if (subject == null || equipment == null)
        {
            return BadRequest(new { message = "Предмет или оборудование не были найдены" });
        }
        if (_context.SubjectEquipments.Any(ae => ae.SubjectId == subjectId && ae.EquipmentId == equipmentId))
        {
            return BadRequest(new { message = "Связь уже существует" });
        }

        _context.SubjectEquipments.Add(new SubjectEquipments
        {
            SubjectId = (int)subjectId,
            Subject = subject,
            EquipmentId = (int)equipmentId,
            Equipment = equipment
        });
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetSubjectEquipments", new { id = new { subjectId, equipmentId } },
            new SubjectEquipmentsDTO() { SubjectId = (int)subjectId, EquipmentId = (int)equipmentId });
    }

    // POST: api/Subject/5/Equipments
    [HttpPost("{subjectId}/Equipments")]
    public async Task<ActionResult<SubjectEquipmentsDTO>> PostSubjectEquipments(int? subjectId, List<int> equipments)
    {
        if (subjectId == null || equipments == null || equipments.Count <= 0)
        {
            return BadRequest(new { message = "Предмет или оборудования не были получены" });
        }

        Subject? subject = await _context.Subjects.FindAsync(subjectId);
        List<SubjectEquipments> subjectEquipments = new List<SubjectEquipments>();
        foreach (var item in equipments)
        {
            Equipment? equipment = await _context.Equipments.FindAsync(item);
            if (subject == null || equipment == null)
            {
                return NotFound();
            }
            if (!_context.SubjectEquipments.Any(se => se.SubjectId == subjectId && se.EquipmentId == item))
            {
                subjectEquipments.Add(new SubjectEquipments
                {
                    SubjectId = (int)subjectId,
                    Subject = subject,
                    EquipmentId = (int)item,
                    Equipment = equipment
                });
            }
        }

        await _context.SubjectEquipments.AddRangeAsync(subjectEquipments);
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetSubjectEquipments", new { id = subjectId }, new { message = "Success" });
    }

    // DELETE: api/Subject/5/Equipments/3
    [HttpDelete("{subjectId}/Equipment/{equipmentId}")]
    public async Task<ActionResult<TeacherSubjectDTO>> DeleteSubjectEquipment(int? subjectId, int? equipmentId)
    {
        if (subjectId == null || equipmentId == null)
        {
            return BadRequest(new { message = "Предмет или оборудование не были получены" });
        }

        SubjectEquipments? subjectEquipments = await _context.SubjectEquipments
            .FirstOrDefaultAsync(se => se.SubjectId == subjectId && se.EquipmentId == equipmentId);

        if (subjectEquipments == null)
        {
            return NotFound();
        }

        _context.Remove(subjectEquipments);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
