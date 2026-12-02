
using ContosoPizza.Data;
using ContosoPizza.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContosoPizza.Controllers;

[ApiController]
[Route("[controller]")]
public class PizzaController : ControllerBase
{
    private readonly PizzaDbContext _context;

    public PizzaController(PizzaDbContext context)
    {
        _context = context;
    }

    // GET: /Pizza
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Pizza>>> GetAll()
    {
        var pizzas = await _context.Pizzas.ToListAsync();
        return Ok(pizzas);
    }

    // GET: /Pizza/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Pizza>> Get(int id)
    {
        var pizza = await _context.Pizzas.FindAsync(id);

        if (pizza == null)
        {
            return NotFound();
        }

        return Ok(pizza);
    }

    // POST: /Pizza
    [HttpPost]
    public async Task<ActionResult<Pizza>> Create(Pizza pizza)
    {
        _context.Pizzas.Add(pizza);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = pizza.Id },
            pizza);
    }

    // PUT: /Pizza/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Pizza pizza)
    {
        if (id != pizza.Id)
        {
            return BadRequest();
        }

        var existingPizza = await _context.Pizzas.FindAsync(id);

        if (existingPizza == null)
        {
            return NotFound();
        }

        existingPizza.Name = pizza.Name;
        existingPizza.IsGlutenFree = pizza.IsGlutenFree;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: /Pizza/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var pizza = await _context.Pizzas.FindAsync(id);

        if (pizza == null)
        {
            return NotFound();
        }

        _context.Pizzas.Remove(pizza);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
