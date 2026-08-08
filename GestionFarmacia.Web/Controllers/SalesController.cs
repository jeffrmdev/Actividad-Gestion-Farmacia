namespace GestionFarmacia.Web.Controllers;

using GestionFarmacia.Web.Data;
using GestionFarmacia.Web.Models;
using GestionFarmacia.Web.Models.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly PharmacyDbContext _context;

    public SalesController(PharmacyDbContext context)
    {
        _context = context;
    }

    // GET api/sales
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Sale>>> GetSales()
    {
        var sales = await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Items)
                .ThenInclude(i => i.Medication)
            .ToListAsync();

        return Ok(sales);
    }

    // GET api/sales/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Sale>> GetSale(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Customer)
            .Include(s => s.Items)
                .ThenInclude(i => i.Medication)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null)
            return NotFound($"No se encontró la venta con Id {id}.");

        return Ok(sale);
    }

    // POST api/sales
    [HttpPost]
    public async Task<ActionResult<Sale>> CreateSale(CreateSaleDto request)
    {
        if (request.Items.Count == 0)
            return BadRequest("La venta debe incluir al menos un medicamento.");

        // Validación de clave foránea: el cliente debe existir antes de registrar la venta.
        var customer = await _context.Customers.FindAsync(request.CustomerId);
        if (customer == null)
            return BadRequest($"No existe un cliente con Id {request.CustomerId}.");

        var sale = new Sale { CustomerId = customer.Id, Customer = customer };

        foreach (var itemRequest in request.Items)
        {
            // Validación de clave foránea: cada medicamento debe existir antes de registrar el ítem.
            var medication = await _context.Medications.FindAsync(itemRequest.MedicationId);
            if (medication == null)
                return BadRequest($"No existe un medicamento con Id {itemRequest.MedicationId}.");

            try
            {
                sale.AddItem(medication, itemRequest.Quantity);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, sale);
    }

    // PUT api/sales/{id}
    // Solo permite reasignar el cliente y la fecha; los ítems no se editan porque son un registro histórico.
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSale(int id, UpdateSaleDto request)
    {
        var sale = await _context.Sales.FindAsync(id);
        if (sale == null)
            return NotFound($"No se encontró la venta con Id {id}.");

        // Validación de clave foránea: el nuevo cliente debe existir.
        var customerExists = await _context.Customers.AnyAsync(c => c.Id == request.CustomerId);
        if (!customerExists)
            return BadRequest($"No existe un cliente con Id {request.CustomerId}.");

        sale.CustomerId = request.CustomerId;
        sale.SaleDate = request.SaleDate;

        await _context.SaveChangesAsync();
        return Ok(sale);
    }

    // DELETE api/sales/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSale(int id)
    {
        var sale = await _context.Sales
            .Include(s => s.Items)
                .ThenInclude(i => i.Medication)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (sale == null)
            return NotFound($"No se encontró la venta con Id {id}.");

        // Al anular la venta se devuelve el stock de cada medicamento vendido.
        foreach (var item in sale.Items)
        {
            if (item.Medication != null)
                item.Medication.Stock += item.Quantity;
        }

        _context.Sales.Remove(sale);
        await _context.SaveChangesAsync();

        return Ok($"Venta con Id {id} eliminada correctamente.");
    }
}
