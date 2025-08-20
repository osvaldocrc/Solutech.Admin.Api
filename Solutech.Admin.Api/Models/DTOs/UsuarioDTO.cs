using System.ComponentModel.DataAnnotations;

namespace Solutech.Admin.Api.Models.DTOs
{
    public class UsuarioDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; } = null!;

        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress(ErrorMessage = "Correo no tiene un formato válido")]
        public string Correo { get; set; } = null!;

        [Required(ErrorMessage = "La clave es obligatoria")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "La clave debe tener entre 6 y 50 caracteres")]
        public string Clave { get; set; } = null!;
    }
}
