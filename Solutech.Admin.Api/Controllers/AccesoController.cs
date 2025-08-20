using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Solutech.Admin.Api.Custom;
using Solutech.Admin.Api.Models;
using Solutech.Admin.Api.Models.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Solutech.Admin.Api.Controllers
{
    [Route("api/[controller]")]
    [AllowAnonymous]
    [ApiController]
    public class AccesoController : ControllerBase
    {
        private readonly SolutechContext? _context;
        private readonly Utilidades? _utilidades;

        public AccesoController(SolutechContext solutechContext, Utilidades utilidades)
        {
            _context = solutechContext;
            _utilidades = utilidades;
        }


        /// <summary>
        /// Registra un nuevo usuario en la base de datos.
        /// </summary>
        /// <param name="usuarioDTO">Objeto DTO que contiene los datos del usuario a registrar.</param>
        /// <returns>
        /// Devuelve un objeto JSON indicando si el registro fue exitoso:
        /// - isSuccess = true: registro exitoso.
        /// - isSuccess = false: registro fallido.
        /// Devuelve un código HTTP 400 (Bad Request) si los datos del usuario no son válidos.
        /// </returns>
        [HttpPost("Registrarse")]
        public async Task<IActionResult> Registrarse([FromBody] UsuarioDTO usuarioDTO)
        {
            if (usuarioDTO == null)
            {
                return BadRequest("Datos de usuario no válidos.");
            }
            var usuario = new Usuario
            {
                Nombre = usuarioDTO.Nombre,
                Correo = usuarioDTO.Correo,
                Clave = _utilidades.encriptarSHA256(usuarioDTO.Clave)
            };
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
            
            if(usuario.IdUsuario != 0)
                return StatusCode(StatusCodes.Status200OK, new {isSuccess = true });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = false });
        }


        /// <summary>
        /// Autentica a un usuario en la aplicación y genera un token JWT si las credenciales son válidas.
        /// </summary>
        /// <param name="usuarioDTO">Objeto DTO que contiene el correo y la clave del usuario.</param>
        /// <returns>
        /// Devuelve un objeto JSON con los siguientes campos:
        /// - isSuccess: indica si la autenticación fue exitosa.
        /// - token: token JWT generado si la autenticación es exitosa; vacío si falla.
        /// - message: mensaje de error si la autenticación falla.
        /// Retorna código HTTP 200 si la autenticación es exitosa, y 401 (Unauthorized) si falla.
        /// </returns>
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UsuarioDTO usuarioDTO)
        {
            var usuarioEncontrado = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == usuarioDTO.Correo && 
                                          u.Clave == _utilidades.encriptarSHA256(usuarioDTO.Clave));
        
            if(usuarioEncontrado == null) 
                return Unauthorized(new { isSuccess = false, token = "", message = "Credenciales inválidas." });
            else
                return StatusCode(StatusCodes.Status200OK, new { isSuccess = true, token = _utilidades.GenerarToken(usuarioEncontrado) });
        }


    }
}
