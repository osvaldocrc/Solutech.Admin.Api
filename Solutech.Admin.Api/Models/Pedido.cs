using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Solutech.Admin.Api.Models
{
    public partial class Pedido
    {
        public int IdPedido { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "El cliente es obligatorio")]
        [StringLength(150, ErrorMessage = "El nombre del cliente no puede exceder 150 caracteres")]
        public string Cliente { get; set; } = null!;

        [Required(ErrorMessage = "El estado es obligatorio")]
        [RegularExpression("Pendiente|Pagado|Enviado|Cancelado",
            ErrorMessage = "El estado debe ser 'Pendiente', 'Pagado', 'Enviado' o 'Cancelado'")]
        public string? Estado { get; set; }

        public virtual ICollection<DetallePedido> DetallePedidos { get; set; } = new List<DetallePedido>();
    }
}
