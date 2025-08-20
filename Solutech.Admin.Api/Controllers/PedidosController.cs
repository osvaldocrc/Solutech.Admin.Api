using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Solutech.Admin.Api.Models;

namespace Solutech.Admin.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly SolutechContext _solutechContext;

        public PedidosController(SolutechContext context)
        {
            _solutechContext = context;
        }


        /// <summary>
        /// Obtiene la lista completa de pedidos registrados en el sistema, incluyendo los detalles de cada pedido.
        /// </summary>
        /// <returns>
        /// Devuelve un objeto ActionResult que contiene un IEnumerable de <see cref="Pedido"/>.
        /// Retorna código HTTP 200 (OK) con la lista de pedidos y sus detalles.
        /// </returns>
        [HttpGet("ListarPedidos")]
        public async Task<ActionResult<IEnumerable<Pedido>>> ListarPedidos()
        {
            var pedidos = await _solutechContext.Pedidos
                .Include(p => p.DetallePedidos)
                .ToListAsync();

            return Ok(pedidos);
        }



        /// <summary>
        /// Obtiene un pedido específico por su Id, incluyendo sus detalles asociados.
        /// </summary>
        /// <param name="id">El identificador del pedido a buscar.</param>
        /// <returns>
        /// Devuelve un objeto ActionResult que contiene un <see cref="Pedido"/>.
        /// Retorna código HTTP 200 (OK) si el pedido existe, incluyendo sus detalles.
        /// Retorna código HTTP 404 (NotFound) si no se encuentra el pedido.
        /// </returns>
        [HttpGet("{id}", Name = "ObtenerPedido")]
        public async Task<ActionResult<Pedido>> GetPedido(int id)
        {
            var pedido = await _solutechContext.Pedidos
                .Include(p => p.DetallePedidos)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
                return NotFound();

            return Ok(pedido);
        }



        /// <summary>
        /// Crea un nuevo pedido en la base de datos.
        /// </summary>
        /// <param name="pedido">El objeto <see cref="Pedido"/> que se desea agregar.</param>
        /// <returns>
        /// Devuelve un objeto <see cref="ActionResult{Pedido}"/>.
        /// Retorna código HTTP 201 (Created) con el pedido agregado y la ubicación para obtenerlo mediante GetPedido.
        /// </returns>
        // POST: api/Pedidos
        [HttpPost("AgregarPedido")]
        public async Task<ActionResult<Pedido>> AgregarPedido(Pedido pedido)
        {
            _solutechContext.Pedidos.Add(pedido);
            await _solutechContext.SaveChangesAsync();

            return CreatedAtAction("GetPedido", new { id = pedido.IdPedido }, pedido);
        }


        /// <summary>
        /// Actualiza un pedido existente y sus detalles en la base de datos.
        /// </summary>
        /// <param name="id">El identificador del pedido que se desea actualizar.</param>
        /// <param name="pedido">El objeto <see cref="Pedido"/> con los datos actualizados.</param>
        /// <returns>
        /// Devuelve un <see cref="IActionResult"/>.
        /// - Retorna <see cref="BadRequestResult"/> si el ID del pedido en la URL no coincide con el ID del objeto.
        /// - Retorna <see cref="NotFoundResult"/> si el pedido no existe en la base de datos.
        /// - Retorna <see cref="OkObjectResult"/> con el pedido actualizado si la operación fue exitosa.
        /// </returns>
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarPedido(int id, Pedido pedido)
        {
            if (id != pedido.IdPedido)
            {
                return BadRequest();
            }

            var pedidoExistente = await _solutechContext.Pedidos
                .Include(p => p.DetallePedidos)
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedidoExistente == null)
            {
                return NotFound();
            }

            // Actualizar datos del pedido
            pedidoExistente.Cliente = pedido.Cliente;
            pedidoExistente.Estado = pedido.Estado;
            pedidoExistente.Fecha = pedido.Fecha;

            // Actualizar detalles existentes
            foreach (var detalle in pedido.DetallePedidos)
            {
                var detalleExistente = pedidoExistente.DetallePedidos
                    .FirstOrDefault(d => d.IdDetalle == detalle.IdDetalle);

                if (detalleExistente != null)
                {
                    detalleExistente.IdProducto = detalle.IdProducto;
                    detalleExistente.Cantidad = detalle.Cantidad;
                    detalleExistente.PrecioUnitario = detalle.PrecioUnitario;
                }
            }

            await _solutechContext.SaveChangesAsync();

            return Ok(pedidoExistente);
        }


        /// <summary>
        /// Verifica si un pedido con un ID específico existe en la base de datos.
        /// </summary>
        /// <param name="id">El identificador del pedido a verificar.</param>
        /// <returns>
        /// Devuelve <c>true</c> si el pedido existe; de lo contrario, <c>false</c>.
        /// </returns>
        private bool PedidoExists(int id)
        {
            return _solutechContext.Pedidos.Any(e => e.IdPedido == id);
        }



        /// <summary>
        /// Elimina un pedido y sus detalles asociados de la base de datos.
        /// </summary>
        /// <param name="id">El identificador del pedido a eliminar.</param>
        /// <returns>
        /// Devuelve <c>Ok</c> con un mensaje si el pedido y sus detalles se eliminaron correctamente,
        /// o <c>NotFound</c> si el pedido no existe.
        /// </returns>
        [HttpDelete("{id}", Name = "EliminarPedido")]
        public async Task<IActionResult> EliminarPedido(int id)
        {
            var pedido = await _solutechContext.Pedidos
                .Include(p => p.DetallePedidos) // Carga los detalles
                .FirstOrDefaultAsync(p => p.IdPedido == id);

            if (pedido == null)
                return NotFound();

            // Eliminar detalles primero
            _solutechContext.DetallePedidos.RemoveRange(pedido.DetallePedidos);

            // Luego eliminar el pedido
            _solutechContext.Pedidos.Remove(pedido);

            await _solutechContext.SaveChangesAsync();

            return Ok(new { mensaje = "Pedido y sus detalles eliminados correctamente" });
        }



        /// <summary>
        /// Realiza consultas avanzadas sobre los pedidos con filtrado, ordenamiento y paginación.
        /// </summary>
        /// <param name="cliente">Filtra los pedidos cuyo nombre del cliente contenga este valor (opcional).</param>
        /// <param name="estado">Filtra los pedidos por estado (opcional).</param>
        /// <param name="fechaDesde">Filtra los pedidos con fecha mayor o igual a esta fecha (opcional).</param>
        /// <param name="fechaHasta">Filtra los pedidos con fecha menor o igual a esta fecha (opcional).</param>
        /// <param name="pagina">Número de página a devolver (predeterminado: 1).</param>
        /// <param name="pageSize">Cantidad de registros por página (predeterminado: 10).</param>
        /// <param name="ordenarPor">Campo por el cual ordenar los resultados (predeterminado: "Fecha").</param>
        /// <param name="asc">Indica si el ordenamiento es ascendente (<c>true</c>) o descendente (<c>false</c>). Predeterminado: <c>true</c>.</param>
        /// <returns>
        /// Devuelve un objeto con metadatos de paginación y la lista de pedidos filtrados:
        /// <list type="bullet">
        /// <item><c>pagina</c>: Número de página actual.</item>
        /// <item><c>pageSize</c>: Tamaño de página.</item>
        /// <item><c>totalRegistros</c>: Total de registros que cumplen el filtro.</item>
        /// <item><c>totalPaginas</c>: Total de páginas disponibles.</item>
        /// <item><c>pedidos</c>: Lista de pedidos de la página actual.</item>
        /// </list>
        /// </returns>
        // GET: api/Pedidos/Avanzado
        [HttpGet("ConsultasAvanzadas")]
        public async Task<ActionResult<IEnumerable<Pedido>>> ConsultasAvanzadas(
            string? cliente = null,
            string? estado = null,
            DateTime? fechaDesde = null,
            DateTime? fechaHasta = null,
            int pagina = 1,
            int pageSize = 10,
            string ordenarPor = "Fecha",
            bool asc = true)
        {
            // Query base
            var query = _solutechContext.Pedidos
                .Include(p => p.DetallePedidos)
                .AsQueryable();

            // Filtrado
            if (!string.IsNullOrEmpty(cliente))
                query = query.Where(p => p.Cliente.Contains(cliente));

            if (!string.IsNullOrEmpty(estado))
                query = query.Where(p => p.Estado == estado);

            if (fechaDesde.HasValue)
                query = query.Where(p => p.Fecha >= fechaDesde.Value);

            if (fechaHasta.HasValue)
                query = query.Where(p => p.Fecha <= fechaHasta.Value);

            // Ordenamiento
            query = ordenarPor.ToLower() switch
            {
                "cliente" => asc ? query.OrderBy(p => p.Cliente) : query.OrderByDescending(p => p.Cliente),
                "estado" => asc ? query.OrderBy(p => p.Estado) : query.OrderByDescending(p => p.Estado),
                _ => asc ? query.OrderBy(p => p.Fecha) : query.OrderByDescending(p => p.Fecha),
            };

            // Paginación
            var totalRegistros = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling(totalRegistros / (double)pageSize);

            var pedidos = await query
                .Skip((pagina - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Resultado con metadatos
            var resultado = new
            {
                pagina,
                pageSize,
                totalRegistros,
                totalPaginas,
                pedidos
            };

            return Ok(resultado);
        }

    }
}
