using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class AuditoriesController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public AuditoriesController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Auditory
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuditoryGetDTO>>> GetAuditory()
    {
        var auditories = await _context.Auditories.AsNoTracking().Select(a => new AuditoryGetDTO()
        {
            Id = a.Id,
            Name = a.Name,
            SeatsQuantity = a.SeatsQuantity
        }).ToListAsync();

        foreach (var au in auditories)
        {
            var eq = await _context.AuditoryEquipments.Where(ae => ae.AuditoryId == au.Id)
                .Select(ae => new EquipmentDTO()
                {
                    Id = ae.Equipment.Id,
                    Name = ae.Equipment.Name
                }).ToListAsync();
            au.equipments.AddRange(eq);
        }

        return auditories;
    }

    // GET: api/Auditory/5
    [HttpGet("{id}")]
    public async Task<ActionResult<AuditoryDTO>> GetAuditory(int id)
    {
        var auditory = await _context.Auditories.FindAsync(id);

        if (auditory == null)
        {
            return NotFound();
        }

        return new AuditoryDTO()
        {
            Id = auditory.Id,
            Name = auditory.Name,
            SeatsQuantity = auditory.SeatsQuantity
        };
    }

    // PUT: api/Auditory/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutAuditory(int? id, AuditoryDTO auditorydto)
    {
        if(!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }

        if(AuditoryNameExists(auditorydto.Name, id))
        {
            return BadRequest(new { message = "Такое название аудитории уже существует" });
        }

        if(auditorydto.SeatsQuantity <= 0)
        {
            return BadRequest(new { message = "Количество сидячих мест не может быть меньше или равно 0" });
        }

        Auditory auditory = await _context.Auditories.FirstOrDefaultAsync(au => au.Id == id);
        if(auditory is null)
        {
            return NotFound();
        }

        auditory.Name = auditorydto.Name;
        auditory.SeatsQuantity = auditorydto.SeatsQuantity;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!AuditoryExists(id))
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

    // POST: api/Auditory
    [HttpPost]
    public async Task<ActionResult<AuditoryDTO>> PostAuditory(AuditoryDTO auditorydto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }

        if (AuditoryNameExists(auditorydto.Name))
        {
            return BadRequest(new { message = "Такое название аудитории уже существует" });
        }

        if (auditorydto.SeatsQuantity <= 0)
        {
            return BadRequest(new { message = "Количество сидячих мест не может быть меньше или равно 0" });
        }
        var auditory = new Auditory()
        {
            Name = auditorydto.Name,
            SeatsQuantity = auditorydto.SeatsQuantity
        };
        _context.Auditories.Add(auditory);
        await _context.SaveChangesAsync();
        auditorydto.Id = auditory.Id;

        return CreatedAtAction("GetAuditory", new { id = auditorydto.Id }, auditorydto);
    }

    // DELETE: api/Auditory/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAuditory(int? id)
    {
        var auditory = await _context.Auditories.FindAsync(id);
        if (auditory == null)
        {
            return NotFound();
        }

        _context.Auditories.Remove(auditory);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool AuditoryExists(int? id)
    {
        return _context.Auditories.Any(e => e.Id == id);
    }

    private bool AuditoryNameExists(string? name)
    {
        return _context.Auditories.Any(e => e.Name == name);
    }

    private bool AuditoryNameExists(string? name, int? id)
    {
        var au = _context.Auditories.FirstOrDefault(e => e.Name == name);
        if (au is null)
            return false;
        if (au is not null && au.Id == id)
            return false;
        return true;
    }

    // GET: api/Auditory/5/Equipments
    [HttpGet("{auditoryId}/Equipments")]
    public async Task<ActionResult<IEnumerable<EquipmentDTO>>> GetAuditoryEquipments(int? auditoryId)
    {
        if (auditoryId is null)
        {
            return BadRequest(new { message = "Аудитория не была получена" });
        }

        return await _context.AuditoryEquipments
            .Where(ae => ae.AuditoryId == auditoryId)
            .Select(ae => new EquipmentDTO()
            {
                Id = ae.Equipment.Id,
                Name = ae.Equipment.Name
            }).ToListAsync();
    }

    // POST: api/Auditory/5/Equipments/3
    [HttpPost("{auditoryId}/Equipment/{equipmentId}")]
    public async Task<ActionResult<AuditoryEquipmentsDTO>> PostAuditoryEquipment(int? auditoryId, int? equipmentId)
    {
        if (auditoryId == null || equipmentId == null)
        {
            return BadRequest(new { message = "Аудитория или оборудование не были получены" });
        }

        Auditory? auditory = await _context.Auditories.FindAsync(auditoryId);
        Equipment? equipment = await _context.Equipments.FindAsync(equipmentId);

        if (auditory == null || equipment == null)
        {
            return BadRequest(new { message = "Аудитория или оборудование не были найдены" });
        }
        if (_context.AuditoryEquipments.Any(ae => ae.AuditoryId == auditoryId && ae.EquipmentId == equipmentId))
        {
            return BadRequest(new { message = "Связь уже существует" });
        }

        _context.AuditoryEquipments.Add(new AuditoryEquipments
        {
            AuditoryId = (int)auditoryId,
            Auditory = auditory,
            EquipmentId = (int)equipmentId,
            Equipment = equipment
        });
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetAuditoryEquipments", new { id = new { auditoryId, equipmentId } },
            new AuditoryEquipmentsDTO() { AuditoryId = (int)auditoryId, EquipmentId = (int)equipmentId });
    }

    // POST: api/Auditory/5/Equipments
    [HttpPost("{auditoryId}/Equipments")]
    public async Task<ActionResult<AuditoryEquipmentsDTO>> PostAuditoryEquipments(int? auditoryId, List<int> equipments)
    {
        if (auditoryId == null || equipments == null || equipments.Count <= 0)
        {
            return BadRequest(new { message = "Аудитория или оборудование не были получены" });
        }

        Auditory? auditory = await _context.Auditories.FindAsync(auditoryId);
        List<AuditoryEquipments> auditoryEquipments = new List<AuditoryEquipments>();
        foreach (var item in equipments)
        {
            Equipment? equipment = await _context.Equipments.FindAsync(item);
            if (auditory == null || equipment == null)
            {
                return NotFound();
            }
            if (!_context.AuditoryEquipments.Any(ts => ts.AuditoryId == auditoryId && ts.EquipmentId == item))
            {
                auditoryEquipments.Add(new AuditoryEquipments
                {
                    AuditoryId = (int)auditoryId,
                    Auditory = auditory,
                    EquipmentId = (int)item,
                    Equipment = equipment
                });
            }
        }

        await _context.AuditoryEquipments.AddRangeAsync(auditoryEquipments);
        await _context.SaveChangesAsync();
        return CreatedAtAction("GetAuditoryEquipments", new { id = auditoryId }, new { message = "Success" });
    }

    // DELETE: api/Auditory/5/Equipments/3
    [HttpDelete("{auditoryId}/Equipment/{equipmentId}")]
    public async Task<ActionResult<TeacherSubjectDTO>> DeleteAuditoryEquipment(int? auditoryId, int? equipmentId)
    {
        if (auditoryId == null || equipmentId == null)
        {
            return BadRequest(new { message = "Аудитория или оборудование не были получены" });
        }

        AuditoryEquipments? auditoryEquipments = await _context.AuditoryEquipments
            .FirstOrDefaultAsync(ae => ae.AuditoryId == auditoryId && ae.EquipmentId == equipmentId);

        if (auditoryEquipments == null)
        {
            return NotFound();
        }

        _context.Remove(auditoryEquipments);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
