using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Solutech.Admin.Api.Models
{
    public partial class DetallePedido
    {
        public int IdDetalle { get; set; }

        [Required(ErrorMessage = "El IdPedido es obligatorio")]
        public int IdPedido { get; set; }

        [Required(ErrorMessage = "El IdProducto es obligatorio")]
        public int IdProducto { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor que 0")]
        public int Cantidad { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "El precio unitario debe ser mayor que 0")]
        public decimal PrecioUnitario { get; set; }

        [JsonIgnore]
        public virtual Pedido? IdPedidoNavigation { get; set; } = null!;

        public virtual Producto? IdProductoNavigation { get; set; } = null!;
    }
}
