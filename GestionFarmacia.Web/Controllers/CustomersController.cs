namespace GestionFarmacia.Web.Controllers;

using GestionFarmacia.Web.Data;
using GestionFarmacia.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly PharmacyDbContext _context;

    public CustomersController(PharmacyDbContext context)
    {
        _context = context;
    }

    // GET api/customers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Customer>>> GetCustomers()
    {
        var customers = await _context.Customers.ToListAsync();
        return Ok(customers);
    }

    // GET api/customers/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<Customer>> GetCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);

        if (customer == null)
            return NotFound($"No se encontró el cliente con Id {id}.");

        return Ok(customer);
    }

    // POST api/customers
    [HttpPost]
    public async Task<ActionResult<Customer>> CreateCustomer(Customer customer)
    {
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    // PUT api/customers/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCustomer(int id, Customer customer)
    {
        var existing = await _context.Customers.FindAsync(id);
        if (existing == null)
            return NotFound($"No se encontró el cliente con Id {id}.");

        existing.Name = customer.Name;
        existing.Email = customer.Email;
        existing.PhoneNumber = customer.PhoneNumber;
        existing.IdentificationNumber = customer.IdentificationNumber;

        await _context.SaveChangesAsync();
        return Ok(existing);
    }

    // DELETE api/customers/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
            return NotFound($"No se encontró el cliente con Id {id}.");

        _context.Customers.Remove(customer);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return BadRequest("No se puede eliminar el cliente porque tiene ventas asociadas.");
        }

        return Ok($"Cliente con Id {id} eliminado correctamente.");
    }
}
