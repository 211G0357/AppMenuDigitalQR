using AppMenuDigitalQR.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppMenuDigitalQR.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class RestaurantesController : ControllerBase
    {
        private readonly MenusdigitalesContext _context;

        public RestaurantesController(MenusdigitalesContext context)
        {
            _context = context;
        }

        // Obtener restaurante del usuario actual
        [HttpGet("MiRestaurante")]
        public IActionResult MiRestaurante()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
                {
                    return Unauthorized("Usuario no autenticado");
                }

                var restauranteEntidad = _context.Restaurantes.FirstOrDefault(r => r.IdUsuario == userId);

                if (restauranteEntidad == null)
                {
                    return NotFound("No se encontró un restaurante asociado a tu cuenta");
                }

                // Si no tiene UrlQr aún (restaurantes antiguos), asignarla basada en su Id
                if (string.IsNullOrWhiteSpace(restauranteEntidad.UrlQr))
                {
                    restauranteEntidad.UrlQr = $"rest-{restauranteEntidad.IdRestaurante}";
                    _context.SaveChanges();
                }

                var restaurante = new
                {
                    restauranteEntidad.IdRestaurante,
                    restauranteEntidad.NombreRestaurante,
                    restauranteEntidad.Direccion,
                    restauranteEntidad.Telefono,
                    restauranteEntidad.UrlQr
                };

                return Ok(restaurante);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el restaurante", error = ex.Message });
            }
        }
    }
}
