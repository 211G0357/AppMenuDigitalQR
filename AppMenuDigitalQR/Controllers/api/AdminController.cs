using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using AppMenuDigitalQR.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace AppMenuDigitalQR.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly MenusdigitalesContext _context;
        private readonly IEmailService _emailService;

        public AdminController(MenusdigitalesContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // Endpoint para administrador: Recuperar/reenviar contraseña
        [HttpPost("RecuperarPassword")]
        public async Task<IActionResult> RecuperarPassword([FromBody] IRecuperarPasswordDTO recuperarDTO)
        {
            try
            {
                if (recuperarDTO == null)
                {
                    return BadRequest("Los datos son requeridos");
                }

                var usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == recuperarDTO.IdUsuario);
                if (usuario == null)
                {
                    return NotFound("El usuario especificado no existe");
                }

                // Actualizar contraseña
                usuario.Contraseña = Helpers.EncriptacionHelper.GetHash(recuperarDTO.NuevaContraseña);
                _context.SaveChanges();

                // Enviar nueva contraseña por correo
                await _emailService.EnviarCredencialesAsync(
                    usuario.CorreoElectronico,
                    usuario.Nombre,
                    recuperarDTO.NuevaContraseña
                );

                return Ok(new { mensaje = "Contraseña actualizada y enviada por correo" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al recuperar la contraseña", error = ex.Message });
            }
        }

        // Endpoint para administrador: Listar todos los restaurantes
        [HttpGet("Restaurantes")]
        public IActionResult ListarRestaurantes()
        {
            try
            {
                var restaurantes = _context.Restaurantes
                    .Select(r => new
                    {
                        r.IdRestaurante,
                        r.NombreRestaurante,
                        r.Direccion,
                        r.Telefono,
                        r.UrlQr,
                        Usuario = new
                        {
                            r.IdUsuarioNavigation.IdUsuario,
                            r.IdUsuarioNavigation.Nombre,
                            r.IdUsuarioNavigation.CorreoElectronico,
                            ImagenPerfil = r.IdUsuarioNavigation.ImagenPerfil ?? ""
                        }
                    })
                    .ToList();

                return Ok(restaurantes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener los restaurantes", error = ex.Message });
            }
        }

        // Endpoint para administrador: Eliminar restaurante (sin restricciones, elimina en cascada)
        [HttpDelete("EliminarRestaurante")]
        public IActionResult EliminarRestaurante([FromBody] EliminarRestauranteDTO eliminarDTO)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                if (eliminarDTO == null)
                {
                    return BadRequest(new { mensaje = "El IdRestaurante es requerido" });
                }

                var restaurante = _context.Restaurantes.FirstOrDefault(r => r.IdRestaurante == eliminarDTO.IdRestaurante);
                if (restaurante == null)
                {
                    return NotFound(new { mensaje = "El restaurante especificado no existe" });
                }

                // Obtener el IdUsuario antes de eliminar el restaurante
                var idUsuario = restaurante.IdUsuario;

                // Obtener todos los menús del restaurante
                var menus = _context.Menus.Where(m => m.IdRestaurante == eliminarDTO.IdRestaurante).ToList();

                // Para cada menú, eliminar productos y categorías
                foreach (var menu in menus)
                {
                    var categorias = _context.Categorias.Where(c => c.IdMenu == menu.IdMenu).ToList();
                    
                    foreach (var categoria in categorias)
                    {
                        // Eliminar todos los productos de la categoría
                        var productos = _context.Productos.Where(p => p.IdCategoria == categoria.IdCategoria).ToList();
                        if (productos.Any())
                        {
                            _context.Productos.RemoveRange(productos);
                        }
                        
                        // Eliminar la categoría
                        _context.Categorias.Remove(categoria);
                    }
                    
                    // Eliminar el menú
                    _context.Menus.Remove(menu);
                }

                // Eliminar RefreshTokens del usuario antes de eliminar el usuario
                // Nota: Según el modelo, RefreshTokens.Id es la PK y FK hacia Usuarios.IdUsuario
                // Buscar por Id (que es la FK hacia Usuarios.IdUsuario)
                var refreshToken = _context.RefreshTokens.FirstOrDefault(rt => rt.Id == idUsuario);
                if (refreshToken != null)
                {
                    _context.RefreshTokens.Remove(refreshToken);
                }

                // Eliminar el restaurante
                _context.Restaurantes.Remove(restaurante);

                // Eliminar el usuario también
                var usuario = _context.Usuarios.FirstOrDefault(u => u.IdUsuario == idUsuario);
                if (usuario != null)
                {
                    _context.Usuarios.Remove(usuario);
                }

                // Guardar todos los cambios en una sola transacción
                _context.SaveChanges();
                transaction.Commit();

                return Ok(new { mensaje = "Restaurante eliminado exitosamente" });
            }
            catch (DbUpdateException dbEx)
            {
                try
                {
                    transaction.Rollback();
                }
                catch { }
                var innerException = dbEx.InnerException?.Message ?? dbEx.Message;
                return StatusCode(500, new { mensaje = "Error al eliminar el restaurante", error = innerException });
            }
            catch (Exception ex)
            {
                try
                {
                    transaction.Rollback();
                }
                catch { }
                return StatusCode(500, new { mensaje = "Error al eliminar el restaurante", error = ex.Message, detalle = ex.InnerException?.Message });
            }
        }
    }
}
