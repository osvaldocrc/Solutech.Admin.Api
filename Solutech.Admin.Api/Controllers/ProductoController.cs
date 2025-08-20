using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Solutech.Admin.Api.Custom;
using Solutech.Admin.Api.Models;
using Solutech.Admin.Api.Models.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Swashbuckle.AspNetCore.Annotations;

namespace Solutech.Admin.Api.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ProductoController : ControllerBase
    {
        private readonly SolutechContext? _solutechContext;
        public ProductoController(SolutechContext context)
        {
            _solutechContext = context;
        }


        /// <summary>
        /// Obtiene la lista completa de productos disponibles.
        /// </summary>
        /// <returns>
        /// Devuelve un código HTTP 200 con la lista de productos si existen.
        /// Devuelve un código HTTP 404 si no se encuentran productos.
        /// </returns>
        [HttpGet("ListarProductos")]
        public async Task<IActionResult> ListarProductos()
        {
            var productos = await _solutechContext.Productos.ToListAsync();
            if (productos == null || !productos.Any())
            {
                return NotFound("No se encontraron productos.");
            }
            return Ok(productos);
        }



        /// <summary>
        /// Obtiene un producto específico por su Id.
        /// </summary>
        /// <param name="id">Id del producto que se desea consultar.</param>
        /// <returns>
        /// Devuelve un código HTTP 200 con el producto si se encuentra.
        /// Devuelve un código HTTP 404 si el producto no existe.
        /// </returns>
        [HttpGet("{id}",  Name = "ObtenerProducto")]
        public async Task<ActionResult<Producto>> ObtenerProducto(int id)
        {
            var producto = await _solutechContext.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return Ok(producto);
        }



        /// <summary>
        /// Agrega un nuevo producto a la base de datos.
        /// </summary>
        /// <param name="producto">Objeto Producto que se desea agregar.</param>
        /// <returns>
        /// Devuelve un código HTTP 201 (Created) con el producto agregado.
        /// </returns>
        [HttpPost("AgregarProducto")]
        public async Task<ActionResult<Producto>> AgregarProducto(Producto producto)
        {
            _solutechContext.Productos.Add(producto);
            await _solutechContext.SaveChangesAsync();

            return CreatedAtAction(nameof(ObtenerProducto), new { id = producto.IdProducto }, producto);
        }



        /// <summary>
        /// Actualiza un producto existente en la base de datos.
        /// </summary>
        /// <param name="id">Id del producto que se desea actualizar.</param>
        /// <param name="producto">Objeto Producto con los datos actualizados.</param>
        /// <returns>
        /// Devuelve un código HTTP 200 (OK) con el producto actualizado si se realiza correctamente.
        /// Devuelve un código HTTP 400 (Bad Request) si el Id proporcionado no coincide con el Id del producto.
        /// Devuelve un código HTTP 404 (Not Found) si el producto no existe.
        /// </returns>
        [HttpPut("{id}", Name = "ActualizarProducto")]
        public async Task<IActionResult> ActualizarProducto(int id, Producto producto)
        {
            if (id != producto.IdProducto)
            {
                return BadRequest();
            }

            _solutechContext.Entry(producto).State = EntityState.Modified;

            try
            {
                await _solutechContext.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return Ok(producto);
        }


        /// <summary>
        /// Verifica si un producto existe en la base de datos por su Id.
        /// </summary>
        /// <param name="id">Id del producto a verificar.</param>
        /// <returns>
        /// Devuelve true si el producto existe; de lo contrario, devuelve false.
        /// </returns>
        private bool ProductoExists(int id)
        {
            return _solutechContext.Productos.Any(e => e.IdProducto == id);
        }



        /// <summary>
        /// Elimina un producto existente de la base de datos por su Id.
        /// </summary>
        /// <param name="id">Id del producto que se desea eliminar.</param>
        /// <returns>
        /// Devuelve un código HTTP 200 (OK) si el producto se elimina correctamente.
        /// Devuelve un código HTTP 404 (Not Found) si no se encuentra el producto.
        /// </returns>
        // DELETE: api/Productos/5
        [HttpDelete("{id}", Name = "EliminarProducto")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var producto = await _solutechContext.Productos.FindAsync(id);
            if (producto == null)
            {
                return NotFound();
            }

            _solutechContext.Productos.Remove(producto);
            await _solutechContext.SaveChangesAsync();

            return Ok();
        }

    }
}
