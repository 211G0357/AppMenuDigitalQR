using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AppMenuDigitalQR.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MenuController : ControllerBase
    {
        private readonly MenusdigitalesContext _context;

        public MenuController(MenusdigitalesContext context)
        {
            _context = context;
        }

        /*public IActionResult get(int)
        {

        }*/

        [HttpPost("AgregarMenu")]
        public IActionResult AgregarMenu([FromBody] IAgregarMenuDTO menuDTO)
        {
            try
            {
                if (menuDTO == null)
                {
                    return BadRequest("Los datos del menú son requeridos");
                }

                // Validar que el restaurante existe
                var restauranteExiste = _context.Restaurantes.Any(r => r.IdRestaurante == menuDTO.IdRestaurante);
                if (!restauranteExiste)
                {
                    return BadRequest("El restaurante especificado no existe");
                }

                // Validar que el restaurante no tenga ya un menú
                /* var menuExistente = _context.Menus.Any(m => m.IdRestaurante == menuDTO.IdRestaurante);
                 if (menuExistente)
                 {
                     return BadRequest("El restaurante ya tiene un menú registrado");
                 }*/
                //Asi para poder crear varios menus a un restaurante, quitar comentarios sino

                // Crear nuevo Menú
                var nuevoMenu = new Menus
                {
                    IdRestaurante = menuDTO.IdRestaurante,
                    NombreMenu = menuDTO.NombreMenu,
                    FechaCreacion = DateTime.Now,
                    Activo = true,
                    Categorias = new List<Categorias>()
                };

                // Agregar el menú primero para obtener el IdMenu
                _context.Menus.Add(nuevoMenu);
                _context.SaveChanges();

                // Crear categorías solo para los campos que tengan texto
                var categoriasTexto = new[]
                {
                    menuDTO.Categoria1,
                    menuDTO.Categoria2,
                    menuDTO.Categoria3,
                    menuDTO.Categoria4,
                    menuDTO.Categoria5
                };

                foreach (var nombreCategoria in categoriasTexto)
                {
                    if (!string.IsNullOrWhiteSpace(nombreCategoria))
                    {
                        var nuevaCategoria = new Categorias
                        {
                            IdMenu = nuevoMenu.IdMenu,
                            NombreCategoria = nombreCategoria.Trim()
                        };
                        _context.Categorias.Add(nuevaCategoria);
                    }
                }

                _context.SaveChanges();

                return Ok(new { mensaje = "Menú creado exitosamente", idMenu = nuevoMenu.IdMenu });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al crear el menú", error = ex.Message });
            }
        }

        [HttpPut("EditarMenu")]
        public IActionResult EditarMenu([FromBody] IEditarMenuDTO menuDTO)
        {
            try
            {
                if (menuDTO == null)
                {
                    return BadRequest("Los datos del menú son requeridos");
                }

                var menu = _context.Menus.FirstOrDefault(m => m.IdMenu == menuDTO.IdMenu);
                if (menu == null)
                {
                    return NotFound("El menú especificado no existe");
                }

                // Editar solo NombreMenu y Activo (IdRestaurante y FechaCreacion no se editan)
                menu.NombreMenu = menuDTO.NombreMenu;
                menu.Activo = menuDTO.Activo;

                // Verificar categorías existentes antes de eliminarlas
                var categoriasExistentes = _context.Categorias.Where(c => c.IdMenu == menuDTO.IdMenu).ToList();

                // Validar que ninguna categoría existente tenga productos antes de eliminarlas
                foreach (var categoria in categoriasExistentes)
                {
                    var tieneProductos = _context.Productos.Any(p => p.IdCategoria == categoria.IdCategoria);
                    if (tieneProductos)
                    {
                        return BadRequest($"No se puede editar el menú porque la categoría '{categoria.NombreCategoria}' tiene productos asociados");
                    }
                }

                // Si no hay productos, eliminar categorías existentes del menú
                _context.Categorias.RemoveRange(categoriasExistentes);

                // Crear nuevas categorías solo para los campos que tengan texto
                var categoriasTexto = new[]
                {
                    menuDTO.Categoria1,
                    menuDTO.Categoria2,
                    menuDTO.Categoria3,
                    menuDTO.Categoria4,
                    menuDTO.Categoria5
                };

                foreach (var nombreCategoria in categoriasTexto)
                {
                    if (!string.IsNullOrWhiteSpace(nombreCategoria))
                    {
                        var nuevaCategoria = new Categorias
                        {
                            IdMenu = menu.IdMenu,
                            NombreCategoria = nombreCategoria.Trim()
                        };
                        _context.Categorias.Add(nuevaCategoria);
                    }
                }

                _context.SaveChanges();

                return Ok(new { mensaje = "Menú editado exitosamente", idMenu = menu.IdMenu });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al editar el menú", error = ex.Message });
            }
        }

        [HttpDelete("EliminarMenu")]
        public IActionResult EliminarMenu([FromBody] IEliminarMenuDTO menuDTO)
        {
            try
            {
                if (menuDTO == null)
                {
                    return BadRequest("El IdMenu es requerido");
                }

                var menu = _context.Menus.FirstOrDefault(m => m.IdMenu == menuDTO.IdMenu);

                if (menu == null)
                {
                    return NotFound("El menú especificado no existe");
                }

                // Obtener todas las categorías del menú
                var categoriasDelMenu = _context.Categorias.Where(c => c.IdMenu == menuDTO.IdMenu).ToList();

                // Verificar si alguna categoría tiene productos
                foreach (var categoria in categoriasDelMenu)
                {
                    var tieneProductos = _context.Productos.Any(p => p.IdCategoria == categoria.IdCategoria);
                    if (tieneProductos)
                    {
                        return BadRequest($"No se puede eliminar el menú porque la categoría '{categoria.NombreCategoria}' tiene productos asociados");
                    }
                }

                // Si no hay productos, eliminar las categorías primero
                _context.Categorias.RemoveRange(categoriasDelMenu);

                // Eliminar el menú
                _context.Menus.Remove(menu);
                _context.SaveChanges();

                return Ok(new { mensaje = "Menú eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar el menú", error = ex.Message });
            }
        }

        [HttpPost("VerMenus")]
        public IActionResult VerMenus([FromBody] VerMenusDTO restauranteDTO)
        {
            try
            {
                if (restauranteDTO == null)
                {
                    return BadRequest("El IdRestaurante es requerido");
                }

                // Validar que el restaurante existe
                var restauranteExiste = _context.Restaurantes.Any(r => r.IdRestaurante == restauranteDTO.IdRestaurante);
                if (!restauranteExiste)
                {
                    return NotFound("El restaurante especificado no existe");
                }

                // Obtener todos los menús del restaurante con sus categorías
                var menus = _context.Menus
                    .Where(m => m.IdRestaurante == restauranteDTO.IdRestaurante)
                    .Select(m => new
                    {
                        m.IdMenu,
                        m.IdRestaurante,
                        m.NombreMenu,
                        m.FechaCreacion,
                        m.Activo,
                        Categorias = m.Categorias.Select(c => new
                        {
                            c.IdCategoria,
                            c.NombreCategoria
                        }).ToList()
                    })
                    .ToList();

                return Ok(menus);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los menús", error = ex.Message });
            }
        }
    }
}
