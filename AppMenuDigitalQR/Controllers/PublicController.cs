using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace AppMenuDigitalQR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PublicController : ControllerBase
    {
        private readonly MenusdigitalesContext _context;

        public PublicController(MenusdigitalesContext context)
        {
            _context = context;
        }

        // Endpoint público: Ver menú mediante URL del QR
        [HttpPost("VerMenu")]
        public IActionResult VerMenu([FromBody] IVerMenuPublicoDTO menuDTO)
        {
            try
            {
                if (menuDTO == null || string.IsNullOrWhiteSpace(menuDTO.UrlQr))
                {
                    return BadRequest("La URL del QR es requerida");
                }

                // Buscar restaurante por URL QR
                var restaurante = _context.Restaurantes
                    .FirstOrDefault(r => r.UrlQr == menuDTO.UrlQr);

                if (restaurante == null)
                {
                    return NotFound("El menú especificado no existe");
                }

                // Obtener todos los menús activos del restaurante con sus categorías y productos
                var menus = _context.Menus
                    .Where(m => m.IdRestaurante == restaurante.IdRestaurante && m.Activo == true)
                    .Select(m => new
                    {
                        m.IdMenu,
                        m.NombreMenu,
                        Restaurante = new
                        {
                            restaurante.IdRestaurante,
                            restaurante.NombreRestaurante,
                            restaurante.Direccion,
                            restaurante.Telefono
                        },
                        Categorias = m.Categorias.Select(c => new
                        {
                            c.IdCategoria,
                            c.NombreCategoria,
                            Productos = c.Productos.Select(p => new
                            {
                                p.IdProducto,
                                p.NombreProducto,
                                p.Descripcion,
                                p.Precio,
                                p.ImagenUrl
                            }).ToList()
                        }).ToList()
                    })
                    .ToList();

                if (!menus.Any())
                {
                    return NotFound("No hay menús disponibles para este restaurante");
                }

                return Ok(menus);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el menú", error = ex.Message });
            }
        }

        // Endpoint alternativo usando GET para facilitar acceso desde QR
        [HttpGet("Menu/{urlQr}")]
        public IActionResult VerMenuPorUrl(string urlQr)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(urlQr))
                {
                    return BadRequest("La URL del QR es requerida");
                }

                // Buscar restaurante por URL QR
                var restaurante = _context.Restaurantes
                    .FirstOrDefault(r => r.UrlQr == urlQr);

                if (restaurante == null)
                {
                    return NotFound("El menú especificado no existe");
                }

                // Obtener todos los menús activos del restaurante con sus categorías y productos
                var menus = _context.Menus
                    .Where(m => m.IdRestaurante == restaurante.IdRestaurante && m.Activo == true)
                    .Select(m => new
                    {
                        m.IdMenu,
                        m.NombreMenu,
                        Restaurante = new
                        {
                            restaurante.IdRestaurante,
                            restaurante.NombreRestaurante,
                            restaurante.Direccion,
                            restaurante.Telefono
                        },
                        Categorias = m.Categorias.Select(c => new
                        {
                            c.IdCategoria,
                            c.NombreCategoria,
                            Productos = c.Productos.Select(p => new
                            {
                                p.IdProducto,
                                p.NombreProducto,
                                p.Descripcion,
                                p.Precio,
                                p.ImagenUrl
                            }).ToList()
                        }).ToList()
                    })
                    .ToList();

                if (!menus.Any())
                {
                    return NotFound("No hay menús disponibles para este restaurante");
                }

                return Ok(menus);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el menú", error = ex.Message });
            }
        }
    }
}
