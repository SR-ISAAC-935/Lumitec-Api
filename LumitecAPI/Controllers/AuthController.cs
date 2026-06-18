using LumitecAPI.Models.DTOS;
using LumitecAPI.Services.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LumitecAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : Controller
    {
        private readonly ILogger<AuthController> _logger;
        private readonly AuthServices _authservices;
        public AuthController(ILogger<AuthController> logger, AuthServices authservices)
        {
            _logger = logger;
            _authservices = authservices;
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDTO dto)
        {
            if (dto.usuario == null || dto.password == null)
            {
                return BadRequest("falta usuario o contraseña");
            }
           var loginsuccess=await _authservices.Login(dto.usuario, dto.password);
            if (!loginsuccess.Success)
            {
                return Unauthorized(loginsuccess.Message);
            }
           return Ok(loginsuccess.Data);
        }

        [HttpPost("Register")]
        public async Task<IActionResult> register([FromBody] LoginDTO dto)
        {
            if (dto.usuario == null || dto.password == null)
            {
                return BadRequest("no se puede registrar sin usuario o contraseña");
            }
            var RegisterSuccess = await _authservices.Register(dto.usuario, dto.password);
            if (!RegisterSuccess.Success)
            {
                return Conflict(RegisterSuccess.Message);
            }
            return Ok(RegisterSuccess.Data);
        }
        [HttpPost("RefreshToken")]
        public async Task<IActionResult> RefreshToken([FromBody] TokensDTO tokenRefresh)
        {
            if (tokenRefresh.Token == null || tokenRefresh.RefreshToken == null)
            {
                return BadRequest("No hay token o no has iniciado sesion");
            }
            var refreshSuccess = await _authservices.RefreshToken(tokenRefresh.Token,tokenRefresh.RefreshToken);
            if (!refreshSuccess.Success)
            {
                return Unauthorized(refreshSuccess.Message);
            }
            return Ok(refreshSuccess.Data);
        }
        [Authorize]
        [HttpPost("Logout")]
        public async Task<IActionResult> Logout()
        {
            
            var logoutSuccess = await _authservices.Logout(User);
            if (!logoutSuccess.Success)
            {
                return Unauthorized(logoutSuccess.Message);
            }
            return Ok(logoutSuccess.Data);
        }
    }
}
