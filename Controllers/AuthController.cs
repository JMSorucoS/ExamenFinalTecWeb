using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinalTecWeb.Entities.Dtos.Auth;
using ProyectoFinalTecWeb.Entities.Dtos.DriverDto;
using ProyectoFinalTecWeb.Entities.Dtos.PassengerDto;
using ProyectoFinalTecWeb.Services;
//prueba
namespace ProyectoFinalTecWeb.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _service;
        public AuthController(IAuthService service)
        {
            _service = service;
        }
        // POST: api/auth/driver
        [HttpPost("driver")]
        public async Task<IActionResult> RegisterDriver([FromBody] RegisterDriverDto dto)
        {
            var id = await _service.RegisterDriverAsync(dto);
            return CreatedAtAction(nameof(RegisterDriver), new { id }, null);
        }

        // POST: api/auth/passenger
        [HttpPost("passenger")]
        public async Task<IActionResult> RegisterPassenger([FromBody] RegisterPassengerDto dto)
        {
            var id = await _service.RegisterPassengerAsync(dto);
            return CreatedAtAction(nameof(RegisterPassenger), new { id }, null);
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var (ok, response) = await _service.LoginAsync(dto);
            if (!ok || response is null) return Unauthorized();
            return Ok(response);
        }

        // POST: api/auth/refresh
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
        {
            var (ok, response) = await _service.RefreshAsync(dto);
            if (!ok || response is null) return Unauthorized();
            return Ok(response);
        }

        //POST /auth/forgot-password
        [HttpPost("forgot-password")]
        public async Task<IActionResult> Forgot([FromBody] ForgotPasswordDto dto)
        {
            var (ok, response) = await _service.ForgotAsync(dto);
            if (!ok || response is null) return NotFound();
            return Ok(response);
        }
        /*
         * {"email":"adsfdsf"}
         */
        //POST /auth/reset-password
        
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var (ok, response) = await _service.ResetPasswordAsync(dto);
            if (!ok || response is null) return Unauthorized();
            return Ok(response);
        }
        /* {
         * "token": "tokengenerado"
         * "newPassword": "newPass" max 15 min after generating the token
         * }
         */
        /*
    dotnet tool install --global dotnet-ef
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    dotnet run
         */
    }
}
