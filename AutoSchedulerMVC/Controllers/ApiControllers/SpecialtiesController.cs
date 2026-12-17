using AutoSchedulerMVC.Data;
using AutoSchedulerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

[Authorize(Roles = "Admin")]
[Route("api/[controller]")]
[ApiController]
public class SpecialtiesController : ControllerBase
{
    private readonly DbContextScheduler _context;
    public SpecialtiesController(DbContextScheduler context)
    {
        _context = context;
    }

    // GET: api/Specialty
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Specialty>>> GetSpecialty()
    {
        return await _context.Specialties.ToListAsync();
    }

    // GET: api/Specialty/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Specialty>> GetSpecialty(int id)
    {
        var specialty = await _context.Specialties.FindAsync(id);

        if (specialty == null)
        {
            return NotFound();
        }

        return specialty;
    }

    // PUT: api/Specialty/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutSpecialty(int? id, Specialty specialty)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        Specialty? specialtyUpdate = await _context.Specialties.FirstOrDefaultAsync(s => s.Id == id);
        if (specialtyUpdate is null)
        {
            return NotFound();
        }
        if (await SpecialtyNameExists(specialty.Name, id))
        {
            Console.WriteLine(await SpecialtyNameExists(specialty.Name, id));
            return BadRequest(new { message = "Специальность с этим названием уже существует" });
        }

        specialtyUpdate.Name = specialty.Name;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!SpecialtyExists(id))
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

    // POST: api/Specialty
    [HttpPost]
    public async Task<ActionResult<Specialty>> PostSpecialty(Specialty specialty)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { message = "Модель невалидна" });
        }
        if (SpecialtyNameExists(specialty.Name))
        {
            return BadRequest(new { message = "Специальность с этим названием уже существует" });
        }

        _context.Specialties.Add(specialty);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetSpecialty", new { id = specialty.Id }, specialty);
    }

    // DELETE: api/Specialty/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSpecialty(int? id)
    {
        var specialty = await _context.Specialties.FindAsync(id);
        if (specialty == null)
        {
            return NotFound();
        }

        _context.Specialties.Remove(specialty);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool SpecialtyExists(int? id)
    {
        return _context.Specialties.Any(e => e.Id == id);
    }
    private async Task<bool> SpecialtyNameExists(string? name, int? id)
    {
        Specialty? s = await _context.Specialties.FirstOrDefaultAsync(e => e.Name == name);
        if (s is null)
            return false;
        if (s is not null && s.Id == id)
            return false;
        return true;
    }
    private bool SpecialtyNameExists(string? name)
    {
        return _context.Specialties.Any(e => e.Name == name);
    }
}
