using EmployeeCrudApi.DTOs;
using EmployeeCrudApi.Models;
using EmployeeCrudApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace EmployeeCrudApi.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(EmployeeRepository repository) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var employees = await repository.GetAllAsync();
        return Ok(employees);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var employee = await repository.GetByIdAsync(id);
        if (employee == null)
            return NotFound("Employee not found");

        return Ok(employee);
    }

    [HttpPost]
    public async Task<IActionResult> Create(EmployeeRequest request)
    {
        if (!IsValid(request))
            return BadRequest("Invalid employee data");

        try
        {
            var created = await repository.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict("Email already exists");
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EmployeeRequest request)
    {
        if (!IsValid(request))
            return BadRequest("Invalid employee data");

        try
        {
            var updated = await repository.UpdateAsync(id, request);
            if (!updated)
                return NotFound("Employee not found");

            return Ok(new Employee
            {
                Id = id,
                FullName = request.FullName,
                Email = request.Email,
                Department = request.Department,
                Position = request.Position,
                Salary = request.Salary
            });
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            return Conflict("Email already exists");
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await repository.DeleteAsync(id);
        if (!deleted)
            return NotFound("Employee not found");

        return NoContent();
    }

    private static bool IsValid(EmployeeRequest request) =>
        !string.IsNullOrWhiteSpace(request.FullName) &&
        !string.IsNullOrWhiteSpace(request.Email) &&
        !string.IsNullOrWhiteSpace(request.Department) &&
        !string.IsNullOrWhiteSpace(request.Position) &&
        request.Salary >= 0;
}
