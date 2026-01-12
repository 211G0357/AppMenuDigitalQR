using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AppMenuDigitalQR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuariosService service;

        public UsuariosController(IUsuariosService service)
        {
            this.service = service;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> RegistrarUsuario([FromBody]RegistroDTO dto)
        {
            if (dto == null)
                return BadRequest("Datos inválidos");
            await service.Registrar(dto);
            return Ok(new { mensaje = "Usuario registrado correctamente" });
        }

        [HttpPost("login")]
        public IActionResult IniciarSesion([FromBody] IniciarSesionDTO dto)
        {
            if (dto == null)
            {
                return BadRequest("Los datos son requeridos");
            }

            var token = service.Login(dto);
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("Correo electronico o contraseña incorrecta");
            }
            return Ok(token);
        }

        [HttpGet("perfil")]
        [Authorize]
        public IActionResult ObtenerPerfil()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("Token inválido");
                }

                var usuario = service.ObtenerPerfil(userId);
                if (usuario == null)
                {
                    return NotFound("Usuario no encontrado");
                }

                return Ok(new
                {
                    idUsuario = usuario.IdUsuario,
                    nombre = usuario.Nombre,
                    correoElectronico = usuario.CorreoElectronico,
                    rol = usuario.Rol,
                    imagenPerfil = usuario.ImagenPerfil ?? ""
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener el perfil", error = ex.Message });
            }
        }

        [HttpPut("perfil")]
        [Authorize]
        public async Task<IActionResult> ActualizarPerfil([FromForm] string? nombre, [FromForm] string? correoElectronico, IFormFile? imagenPerfil)
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
                {
                    return Unauthorized("Token inválido");
                }

                string? imagenPerfilUrl = null;

                // Subir imagen si se proporciona
                if (imagenPerfil != null && imagenPerfil.Length > 0)
                {
                    // Validar tipo de archivo
                    var extensionesPermitidas = new[] { ".jpg", ".jpeg", ".png" };
                    var extension = Path.GetExtension(imagenPerfil.FileName).ToLowerInvariant();
                    
                    if (!extensionesPermitidas.Contains(extension))
                    {
                        return BadRequest("Solo se permiten archivos JPG, JPEG o PNG");
                    }

                    // Validar tamaño (máximo 5MB)
                    if (imagenPerfil.Length > 5 * 1024 * 1024)
                    {
                        return BadRequest("La imagen no puede superar los 5MB");
                    }

                    // Crear directorio si no existe
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Images", "Perfiles");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Generar nombre único para el archivo
                    var nombreArchivo = $"{userId}_{DateTime.Now:yyyyMMddHHmmss}{extension}";
                    var rutaArchivo = Path.Combine(uploadsFolder, nombreArchivo);

                    // Guardar archivo
                    using (var stream = new FileStream(rutaArchivo, FileMode.Create))
                    {
                        await imagenPerfil.CopyToAsync(stream);
                    }

                    // Obtener la URL relativa para almacenar en la base de datos
                    imagenPerfilUrl = $"/Images/Perfiles/{nombreArchivo}";

                    // Eliminar imagen anterior si existe
                    var usuarioActual = service.ObtenerPerfil(userId);
                    if (usuarioActual != null && !string.IsNullOrEmpty(usuarioActual.ImagenPerfil))
                    {
                        var rutaAnterior = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", usuarioActual.ImagenPerfil.TrimStart('/'));
                        if (System.IO.File.Exists(rutaAnterior))
                        {
                            try
                            {
                                System.IO.File.Delete(rutaAnterior);
                            }
                            catch
                            {
                                // Ignorar errores al eliminar archivo anterior
                            }
                        }
                    }
                }

                // Crear DTO
                var dto = new EditarPerfilDTO
                {
                    Nombre = nombre,
                    CorreoElectronico = correoElectronico
                };

                // Actualizar perfil
                var resultado = service.ActualizarPerfil(userId, dto, imagenPerfilUrl);
                
                if (!resultado)
                {
                    return BadRequest("No se pudo actualizar el perfil. El correo electrónico puede estar en uso.");
                }

                // Obtener usuario actualizado
                var usuario = service.ObtenerPerfil(userId);
                return Ok(new
                {
                    mensaje = "Perfil actualizado exitosamente",
                    usuario = new
                    {
                        idUsuario = usuario!.IdUsuario,
                        nombre = usuario.Nombre,
                        correoElectronico = usuario.CorreoElectronico,
                        rol = usuario.Rol,
                        imagenPerfil = usuario.ImagenPerfil ?? ""
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al actualizar el perfil", error = ex.Message });
            }
        }
    }
}
