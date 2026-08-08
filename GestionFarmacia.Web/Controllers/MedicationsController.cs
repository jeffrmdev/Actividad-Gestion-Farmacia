namespace GestionFarmacia.Web.Controllers;

using GestionFarmacia.Web.Data;
using GestionFarmacia.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class MedicationsController : ControllerBase
{
    private readonly PharmacyDbContext _context;

    public MedicationsController(PharmacyDbContext context)
    {
        _context = context;
    }

    // GET api/medications - obtener todas
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Medication>>> GetMedications()
    {
        var medications = await _context.Medications.ToListAsync();
        return Ok(medications);
    }

    // GET api/medications/{id} - obtener por id
    [HttpGet("{id}")]
    public async Task<ActionResult<Medication>> GetMedication(int id)
    {
        var medication = await _context.Medications.FindAsync(id);

        if (medication == null)
            return NotFound($"No se encontró el medicamento con Id {id}.");
    
        return Ok(medication);
    }

    // POST api/medications - crear nuevo
    [HttpPost]
    public async Task<ActionResult<Medication>> CreateMedication(Medication medication)
    {
        _context.Medications.Add(medication);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMedication), new { id = medication.Id }, medication);
    }

    // PUT api/medications/{id} - actualizar existente por id
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateMedication(int id, Medication medication)
    {
        var existing = await _context.Medications.FindAsync(id);
        if (existing == null)
            return NotFound($"No se encontró el medicamento con Id {id}.");

        existing.Name = medication.Name;
        existing.Description = medication.Description;
        existing.Price = medication.Price;
        existing.Stock = medication.Stock;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    // DELETE api/medications/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMedication(int id)
    {
        var medication = await _context.Medications.FindAsync(id);
        if (medication == null)
            return NotFound($"No se encontró el medicamento con Id {id}.");

        _context.Medications.Remove(medication);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("No se puede eliminar el medicamento porque tiene ventas asociadas.");
        }

        return Ok($"Medicamento con Id {id} eliminado correctamente.");
    }
}
