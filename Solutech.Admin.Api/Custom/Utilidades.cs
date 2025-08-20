using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Solutech.Admin.Api.Models;

namespace Solutech.Admin.Api.Custom
{
    public class Utilidades
    {
        private readonly IConfiguration _configuration;

        public Utilidades(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        /// <summary>
        /// Encripta un texto usando el algoritmo SHA256.
        /// </summary>
        /// <param name="texto">El texto que se desea encriptar.</param>
        /// <returns>Una cadena hexadecimal que representa el hash SHA256 del texto proporcionado.</returns>
        public string encriptarSHA256(string texto)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(texto);
                var hash = sha256.ComputeHash(bytes);

                StringBuilder buider = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    buider.Append(hash[i].ToString("x2"));
                }
                return buider.ToString();
            }
        }


        /// <summary>
        /// Genera un token JWT para un usuario autenticado.
        /// </summary>
        /// <param name="usuario">El objeto Usuario que contiene la información del usuario.</param>
        /// <returns>Un string que representa el token JWT generado para el usuario.</returns>
        public string GenerarToken(Usuario usuario)
        {
            var userclaims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Email, usuario.Correo!)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
                //issuer: _configuration["Jwt:Issuer"],
                //audience: _configuration["Jwt:Audience"],
                claims: userclaims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
