using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.DTO;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class EquipmentsController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public EquipmentsController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Equipment
    [HttpGet]
    public async Task<ActionResult<IEnumerable<EquipmentDTO>>> GetEquipment()
    {
        return await _context.Equipments.Select(e=>new EquipmentDTO()
        {
            Id = e.Id,
            Name = e.Name
        }).ToListAsync();
    }

    // GET: api/Equipment/5
    [HttpGet("{id}")]
    public async Task<ActionResult<EquipmentDTO>> GetEquipment(int id)
    {
        var equipment = await _context.Equipments.FindAsync(id);

        if (equipment == null)
        {
            return NotFound();
        }

        return new EquipmentDTO()
        {
            Id = equipment.Id,
            Name = equipment.Name
        };
    }

    // PUT: api/Equipment/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutEquipment(int? id, EquipmentDTO equipmentdto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        if(EquipmentNameExists(equipmentdto.Name, id))
        {
            return BadRequest(new { message = "Такое название уже существует" });
        }

        Equipment equipment = await _context.Equipments.FirstOrDefaultAsync(e=>e.Id == id);
        if(equipment is null)
        {
            return NotFound();
        }

        equipment.Name = equipmentdto.Name;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!EquipmentExists(id))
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

    // POST: api/Equipment
    [HttpPost]
    public async Task<ActionResult<EquipmentDTO>> PostEquipment(EquipmentDTO equipmentdto)
    {
        if(!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        if (EquipmentNameExists(equipmentdto.Name))
        {
            return BadRequest(new { message = "Такое название уже существует" });
        }

        var eq = new Equipment()
        {
            Name = equipmentdto.Name
        };

        _context.Equipments.Add(eq);
        await _context.SaveChangesAsync();
        equipmentdto.Id = eq.Id;

        return CreatedAtAction("GetEquipment", new { id = equipmentdto.Id }, equipmentdto);
    }

    // DELETE: api/Equipment/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEquipment(int? id)
    {
        var equipment = await _context.Equipments.FindAsync(id);
        if (equipment == null)
        {
            return NotFound();
        }

        _context.Equipments.Remove(equipment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool EquipmentExists(int? id)
    {
        return _context.Equipments.Any(e => e.Id == id);
    }

    private bool EquipmentNameExists(string? name)
    {
        return _context.Equipments.Any(e => e.Name == name);
    }

    private bool EquipmentNameExists(string? name, int? id)
    {
        var eq = _context.Equipments.FirstOrDefault(e => e.Name == name);
        if (eq is null)
            return false;
        if (eq is not null && eq.Id == id)
            return false;
        return true;
    }
}
