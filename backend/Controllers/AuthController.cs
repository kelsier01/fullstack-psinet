using backend.Dtos.UsuarioDtos;
using backend.Models.Api;
using backend.Services.JwtService;
using backend.Services.UsuarioService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class AuthController : ControllerBase
    {
        private readonly JwtService _jwtService;
        private readonly IUsuarioService _usuarioService;
        public AuthController(JwtService jwtService, IUsuarioService usuarioService)
        {
            _jwtService = jwtService;
            _usuarioService = usuarioService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginRequestModel request)
        {
            var result = await _jwtService.Authenticate(request);
            if (result == null)
            {
                return Unauthorized();
            }
            return result;
        }

        [AllowAnonymous]
        [HttpPost("register")]
        
        public async Task<ActionResult<UsuarioDto>> Register(UsuarioCreateDto createDto)
        {
            var newUsuario = await _usuarioService.CreateUsuarioAsync(createDto);
            if (newUsuario == null)
            {
                return BadRequest("El email ya se encuentra registrado.");
            }
            return Ok(newUsuario);
        }
    }
}
