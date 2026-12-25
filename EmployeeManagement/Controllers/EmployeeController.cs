using EmployeeManagement.ServiceLayer.DTOs;
using EmployeeManagement.ServiceLayer.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Tags("Employees")]
    public sealed class EmployeeController(IEmployeeService employeeService) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(object), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] EmployeeRequest request, CancellationToken cancellationToken)
        {
            var result = await employeeService.CreateAsync(request, cancellationToken);
            if (!result.IsSuccess) return BadRequest(new { errors = result.Errors });
            return CreatedAtAction(nameof(GetById), new { id = result.Value }, new { employeeId = result.Value });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
            => Ok(await employeeService.GetAllAsync(pageNumber, pageSize, cancellationToken));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            if (id <= 0) return BadRequest(new { error = "Employee ID must be greater than zero." });
            var result = await employeeService.GetByIdAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : NotFound(new { errors = result.Errors });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmployeeRequest request, CancellationToken cancellationToken)
        {
            if (id <= 0) return BadRequest(new { error = "Employee ID must be greater than zero." });
            var result = await employeeService.UpdateAsync(id, request, cancellationToken);
            if (!result.IsSuccess) return result.Errors.Any(e => e.Contains("not found", StringComparison.OrdinalIgnoreCase))
                ? NotFound(new { errors = result.Errors }) : BadRequest(new { errors = result.Errors });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            if (id <= 0) return BadRequest(new { error = "Employee ID must be greater than zero." });
            var result = await employeeService.DeleteAsync(id, cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(new { errors = result.Errors });
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string name, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(name)) return BadRequest(new { error = "Search term is required." });
            return Ok(await employeeService.SearchAsync(name, cancellationToken));
        }
    }

}
