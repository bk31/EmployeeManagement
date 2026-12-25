using EmployeeManagement.ServiceLayer.DTOs;
using EmployeeManagement.ServiceLayer.Interfaces;
using EmployeeManagement.WebAPI.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagement.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public sealed class AuthController(IAuthService authService, IJwtTokenService tokenService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [Produces("application/json")]
        [Tags("Authentication")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { error = "Username and password are required." });
            var user = await authService.ValidateCredentialsAsync(request, cancellationToken);
            if (user is null) return Unauthorized(new { error = "Invalid username or password." });
            return Ok(new { accessToken = tokenService.CreateToken(user), tokenType = "Bearer" });
        }
    }
}
