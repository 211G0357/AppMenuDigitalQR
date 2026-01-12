using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AppMenuDigitalQR.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductosController : ControllerBase
    {
        private readonly MenusdigitalesContext _context;

        public ProductosController(MenusdigitalesContext context)
        {
            _context = context;
        }

        [HttpPost("Categorias")]
        public IActionResult Categorias([FromBody] CategoriasDTO categoriaDTO)
        {
            try
            {
                if (categoriaDTO == null)
                {
                    return BadRequest("El IdMenu es requerido");
                }

                // Validar que el menú existe
                var menuExiste = _context.Menus.Any(m => m.IdMenu == categoriaDTO.IdMenu);
                if (!menuExiste)
                {
                    return NotFound("El menú especificado no existe");
                }

                // Obtener todas las categorías del menú con todos sus datos
                var categorias = _context.Categorias
                    .Where(c => c.IdMenu == categoriaDTO.IdMenu)
                    .Select(c => new
                    {
                        c.IdCategoria,
                        c.IdMenu,
                        c.NombreCategoria
                    })
                    .ToList();

                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener las categorías", error = ex.Message });
            }
        }

        [HttpPost("PorCategoria")]
        public IActionResult PorCategoria([FromBody] PorCategoriaDTO categoriaDTO)
        {
            try
            {
                if (categoriaDTO == null)
                {
                    return BadRequest("El IdMenu y IdCategoria son requeridos");
                }

                // Validar que el menú existe
                var menuExiste = _context.Menus.Any(m => m.IdMenu == categoriaDTO.IdMenu);
                if (!menuExiste)
                {
                    return NotFound("El menú especificado no existe");
                }

                // Validar que la categoría existe y pertenece al menú
                var categoria = _context.Categorias
                    .FirstOrDefault(c => c.IdCategoria == categoriaDTO.IdCategoria && c.IdMenu == categoriaDTO.IdMenu);

                if (categoria == null)
                {
                    return NotFound("La categoría especificada no existe o no pertenece al menú indicado");
                }

                // Obtener todos los productos de la categoría con todos sus datos
                var productos = _context.Productos
                    .Where(p => p.IdCategoria == categoriaDTO.IdCategoria)
                    .Select(p => new
                    {
                        p.IdProducto,
                        p.IdCategoria,
                        p.NombreProducto,
                        p.Descripcion,
                        p.Precio,
                        p.ImagenUrl
                    })
                    .ToList();

                return Ok(productos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los productos", error = ex.Message });
            }
        }

        [HttpPost("MenuPorRestaurante")]
        public IActionResult MenuPorRestaurante([FromBody] VerMenusDTO restauranteDTO)
        {
            try
            {
                if (restauranteDTO == null)
                {
                    return BadRequest("El IdRestaurante es requerido");
                }

                var restaurante = _context.Restaurantes.FirstOrDefault(r => r.IdRestaurante == restauranteDTO.IdRestaurante);
                if (restaurante == null)
                {
                    return NotFound("El restaurante especificado no existe");
                }

                // Buscar el menú más reciente del restaurante
                var menu = _context.Menus
                    .Where(m => m.IdRestaurante == restauranteDTO.IdRestaurante)
                    .OrderByDescending(m => m.FechaCreacion)
                    .FirstOrDefault();

                // Si no tiene menús, crear uno por defecto (compatibilidad con restaurantes antiguos)
                if (menu == null)
                {
                    menu = new Menus
                    {
                        IdRestaurante = restaurante.IdRestaurante,
                        NombreMenu = "Menú principal",
                        FechaCreacion = DateTime.Now,
                        Activo = true
                    };

                    _context.Menus.Add(menu);
                    _context.SaveChanges();

                    // Crear categorías por defecto
                    var categoriasPorDefecto = new[] { "COMIDA", "REFRESCOS", "COMPLEMENTOS" };
                    foreach (var nombreCategoria in categoriasPorDefecto)
                    {
                        var categoria = new Categorias
                        {
                            IdMenu = menu.IdMenu,
                            NombreCategoria = nombreCategoria
                        };

                        _context.Categorias.Add(categoria);
                    }

                    _context.SaveChanges();
                }

                var resultado = new
                {
                    menu.IdMenu,
                    menu.IdRestaurante,
                    menu.NombreMenu,
                    menu.Activo
                };

                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el menú del restaurante", error = ex.Message });
            }
        }

        [HttpPost("PorId")]
        public IActionResult PorId([FromBody] PorIdProductoDTO productoDTO)
        {
            try
            {
                if (productoDTO == null)
                {
                    return BadRequest("El IdProducto es requerido");
                }

                // Obtener el producto con todos sus datos
                var producto = _context.Productos
                    .Where(p => p.IdProducto == productoDTO.IdProducto)
                    .Select(p => new
                    {
                        p.IdProducto,
                        p.IdCategoria,
                        p.NombreProducto,
                        p.Descripcion,
                        p.Precio,
                        p.ImagenUrl
                    })
                    .FirstOrDefault();

                if (producto == null)
                {
                    return NotFound("El producto especificado no existe");
                }

                return Ok(producto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el producto", error = ex.Message });
            }
        }

        [HttpPost("AgregarProducto")]
        public IActionResult AgregarProducto([FromBody] AgregarProductoDTO productoDTO)
        {
            try
            {
                if (productoDTO == null)
                {
                    return BadRequest("Los datos del producto son requeridos");
                }

                // Validar que ningún campo esté vacío
                if (string.IsNullOrWhiteSpace(productoDTO.NombreProducto))
                {
                    return BadRequest("El nombre del producto es requerido");
                }

                if (string.IsNullOrWhiteSpace(productoDTO.Descripcion))
                {
                    return BadRequest("La descripción es requerida");
                }

                if (string.IsNullOrWhiteSpace(productoDTO.ImagenUrl))
                {
                    return BadRequest("La URL de la imagen es requerida");
                }

                // Validar que el precio sea mayor que 0
                if (productoDTO.Precio <= 0)
                {
                    return BadRequest("El precio debe ser mayor que 0");
                }

                // Validar que la categoría exista
                var categoriaExiste = _context.Categorias.Any(c => c.IdCategoria == productoDTO.IdCategoria);
                if (!categoriaExiste)
                {
                    return BadRequest("La categoría especificada no existe");
                }

                // Crear nuevo producto
                var nuevoProducto = new Productos
                {
                    IdCategoria = productoDTO.IdCategoria,
                    NombreProducto = productoDTO.NombreProducto.Trim(),
                    Descripcion = productoDTO.Descripcion.Trim(),
                    Precio = productoDTO.Precio,
                    ImagenUrl = productoDTO.ImagenUrl.Trim()
                };

                _context.Productos.Add(nuevoProducto);
                _context.SaveChanges();

                return Ok(new { mensaje = "Producto creado exitosamente", idProducto = nuevoProducto.IdProducto });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al crear el producto", error = ex.Message });
            }
        }

        [HttpPut("EditarProducto")]
        public IActionResult EditarProducto([FromBody] EditarProductoDTO productoDTO)
        {
            try
            {
                if (productoDTO == null)
                {
                    return BadRequest("Los datos del producto son requeridos");
                }

                // Validar que el producto existe
                var producto = _context.Productos.FirstOrDefault(p => p.IdProducto == productoDTO.IdProducto);
                if (producto == null)
                {
                    return NotFound("El producto especificado no existe");
                }

                // Validar que ningún campo esté vacío
                if (string.IsNullOrWhiteSpace(productoDTO.NombreProducto))
                {
                    return BadRequest("El nombre del producto es requerido");
                }

                if (string.IsNullOrWhiteSpace(productoDTO.Descripcion))
                {
                    return BadRequest("La descripción es requerida");
                }

                if (string.IsNullOrWhiteSpace(productoDTO.ImagenUrl))
                {
                    return BadRequest("La URL de la imagen es requerida");
                }

                // Validar que el precio sea mayor que 0
                if (productoDTO.Precio <= 0)
                {
                    return BadRequest("El precio debe ser mayor que 0");
                }

                // Validar que la categoría exista
                var categoriaExiste = _context.Categorias.Any(c => c.IdCategoria == productoDTO.IdCategoria);
                if (!categoriaExiste)
                {
                    return BadRequest("La categoría especificada no existe");
                }

                // Actualizar los datos del producto
                producto.IdCategoria = productoDTO.IdCategoria;
                producto.NombreProducto = productoDTO.NombreProducto.Trim();
                producto.Descripcion = productoDTO.Descripcion.Trim();
                producto.Precio = productoDTO.Precio;
                producto.ImagenUrl = productoDTO.ImagenUrl.Trim();

                _context.SaveChanges();

                return Ok(new { mensaje = "Producto editado exitosamente", idProducto = producto.IdProducto });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al editar el producto", error = ex.Message });
            }
        }

        [HttpDelete("EliminarProducto")]
        public IActionResult EliminarProducto([FromBody] EliminarProductoDTO productoDTO)
        {
            try
            {
                if (productoDTO == null)
                {
                    return BadRequest("El IdProducto es requerido");
                }

                var producto = _context.Productos.FirstOrDefault(p => p.IdProducto == productoDTO.IdProducto);
                if (producto == null)
                {
                    return NotFound("El producto especificado no existe");
                }

                // Eliminar el producto sin restricciones
                _context.Productos.Remove(producto);
                _context.SaveChanges();

                return Ok(new { mensaje = "Producto eliminado exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al eliminar el producto", error = ex.Message });
            }
        }
    }
}
