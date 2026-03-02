using EmployeeRegistrationAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeRegistrationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {

      /// <summary>
      /// private readonly IRecipeService _recipeService;
      /// </summary>

        private readonly EmployeesDbContext _ctx;
        public EmployeesController(EmployeesDbContext ctx)
        {
            _ctx = ctx;
         // _recipeService = recipeService;
        }

        [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _ctx.Employees.ToListAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var emp = await _ctx.Employees.FindAsync(id);
        return emp is null ? NotFound() : Ok(emp);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Employee emp)
    {
          emp.CreatedAt = DateTime.UtcNow;
          emp.UpdatedAt = DateTime.UtcNow;

        _ctx.Employees.Add(emp);
        await _ctx.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = emp.empId }, emp);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Employee emp)
    {
        if (id != emp.empId) return BadRequest();
        emp.UpdatedAt = DateTime.UtcNow;
        _ctx.Entry(emp).State = EntityState.Modified;
        await _ctx.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var emp = await _ctx.Employees.FindAsync(id);
        if (emp is null) return NotFound();
        _ctx.Employees.Remove(emp);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }


    }
}
