using AppMenuDigitalQR.Hubs;
using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using AppMenuDigitalQR.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using System.Security.Cryptography;
using System.Text;

namespace AppMenuDigitalQR.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SolicitudesController : ControllerBase
    {
        private readonly MenusdigitalesContext _context;
        private readonly IEmailService _emailService;
        private readonly IHubContext<SolicitudesHub> _hubContext;

        public SolicitudesController(MenusdigitalesContext context, IEmailService emailService, IHubContext<SolicitudesHub> hubContext)
        {
            _context = context;
            _emailService = emailService;
            _hubContext = hubContext;
        }

        // Endpoint público: Restaurantes envían solicitud de registro
        [HttpPost("SolicitarRegistro")]
        public IActionResult SolicitarRegistro([FromBody] SolicitudRegistroDTO solicitudDTO)
        {
            try
            {
                if (solicitudDTO == null)
                {
                    return BadRequest("Los datos de la solicitud son requeridos");
                }

                // Validar que el correo no esté ya registrado
                var correoExiste = _context.Usuarios.Any(u => u.CorreoElectronico.ToLower() == solicitudDTO.CorreoElectronico.ToLower());
                if (correoExiste)
                {
                    return BadRequest("El correo electrónico ya está registrado");
                }

                // Validar que no haya una solicitud pendiente con el mismo correo
                var solicitudPendiente = _context.Solicitudesregistro
                    .Any(s => s.CorreoElectronico.ToLower() == solicitudDTO.CorreoElectronico.ToLower() && s.Estado == "Pendiente");
                if (solicitudPendiente)
                {
                    return BadRequest("Ya existe una solicitud pendiente con este correo electrónico");
                }

                // Crear nueva solicitud
                var nuevaSolicitud = new Solicitudesregistro
                {
                    NombreRestaurante = solicitudDTO.NombreRestaurante,
                    CorreoElectronico = solicitudDTO.CorreoElectronico,
                    Telefono = solicitudDTO.Telefono,
                    FechaSolicitud = DateTime.Now,
                    Estado = "Pendiente"
                };

                _context.Solicitudesregistro.Add(nuevaSolicitud);
                _context.SaveChanges();


                // 🔔 Notificar a los administradores en tiempo real
                _hubContext.Clients.All.SendAsync("NuevaSolicitud", new
                {
                    idSolicitud = nuevaSolicitud.IdSolicitud,
                    nombreRestaurante = nuevaSolicitud.NombreRestaurante,
                    fechaSolicitud = nuevaSolicitud.FechaSolicitud
                });

                return Ok(new { mensaje = "Solicitud enviada correctamente. El administrador la revisará pronto.", idSolicitud = nuevaSolicitud.IdSolicitud });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al enviar la solicitud", error = ex.Message });
            }
        }

        // Endpoint para administrador: Ver solicitudes pendientes
        [HttpGet("SolicitudesPendientes")]
        public IActionResult SolicitudesPendientes()
        {
            try
            {
                var solicitudes = _context.Solicitudesregistro
                    .Where(s => s.Estado == "Pendiente")
                    .OrderByDescending(s => s.FechaSolicitud)
                    .Select(s => new
                    {
                        s.IdSolicitud,
                        s.NombreRestaurante,
                        s.CorreoElectronico,
                        s.Telefono,
                        s.FechaSolicitud,
                        s.Estado
                    })
                    .ToList();

                return Ok(solicitudes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al obtener las solicitudes", error = ex.Message });
            }
        }

        // Endpoint para administrador: Aprobar solicitud y crear usuario/restaurante
        [HttpPost("AprobarSolicitud")]
        public async Task<IActionResult> AprobarSolicitud([FromBody] AprobarSolicitudDTO aprobarDTO)
        {
            try
            {
                if (aprobarDTO == null)
                {
                    return BadRequest("Los datos son requeridos");
                }

                var solicitud = _context.Solicitudesregistro.FirstOrDefault(s => s.IdSolicitud == aprobarDTO.IdSolicitud);
                if (solicitud == null)
                {
                    return NotFound("La solicitud especificada no existe");
                }

                if (solicitud.Estado != "Pendiente")
                {
                    return BadRequest("La solicitud ya fue procesada");
                }

                // Validar que el correo no esté ya registrado
                var correoExiste = _context.Usuarios.Any(u => u.CorreoElectronico.ToLower() == solicitud.CorreoElectronico.ToLower());
                if (correoExiste)
                {
                    return BadRequest("El correo electrónico ya está registrado");
                }

                // Crear usuario
                var nuevoUsuario = new Usuarios
                {
                    Nombre = aprobarDTO.NombreUsuario,
                    CorreoElectronico = solicitud.CorreoElectronico,
                    Contraseña = Helpers.EncriptacionHelper.GetHash(aprobarDTO.Contraseña),
                    Rol = "Restaurante",
                    FechaRegistro = DateTime.Now
                };

                _context.Usuarios.Add(nuevoUsuario);
                _context.SaveChanges();

                // Crear restaurante
                var nuevoRestaurante = new Restaurantes
                {
                    IdUsuario = nuevoUsuario.IdUsuario,
                    NombreRestaurante = solicitud.NombreRestaurante,
                    Telefono = solicitud.Telefono
                };

                _context.Restaurantes.Add(nuevoRestaurante);
                _context.SaveChanges();

                // Asignar URL QR basada en el Id del restaurante
                nuevoRestaurante.UrlQr = $"rest-{nuevoRestaurante.IdRestaurante}";
                _context.SaveChanges();

                // Crear menú por defecto para el restaurante recién creado
                var nuevoMenu = new Menus
                {
                    IdRestaurante = nuevoRestaurante.IdRestaurante,
                    NombreMenu = "Menú principal",
                    FechaCreacion = DateTime.Now,
                    Activo = true
                };

                _context.Menus.Add(nuevoMenu);
                _context.SaveChanges();

                // Crear categorías por defecto para el menú recién creado
                var categoriasPorDefecto = new[]
                {
                    "COMIDA",
                    "REFRESCOS",
                    "COMPLEMENTOS"
                };

                foreach (var nombreCategoria in categoriasPorDefecto)
                {
                    var categoria = new Categorias
                    {
                        IdMenu = nuevoMenu.IdMenu,
                        NombreCategoria = nombreCategoria
                    };

                    _context.Categorias.Add(categoria);
                }

                _context.SaveChanges();

                // Actualizar estado de la solicitud
                solicitud.Estado = "Aprobada";
                _context.SaveChanges();

                // Enviar credenciales por correo
                await _emailService.EnviarCredencialesAsync(
                    solicitud.CorreoElectronico,
                    solicitud.NombreRestaurante,
                    aprobarDTO.Contraseña
                );

                return Ok(new
                {
                    mensaje = "Solicitud aprobada, menú creado y credenciales enviadas",
                    idUsuario = nuevoUsuario.IdUsuario,
                    idRestaurante = nuevoRestaurante.IdRestaurante,
                    urlQr = nuevoRestaurante.UrlQr
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al aprobar la solicitud", error = ex.Message });
            }
        }

        // Endpoint para administrador: Rechazar solicitud
        [HttpPost("RechazarSolicitud")]
        public IActionResult RechazarSolicitud([FromBody] IRechazarSolicitudDTO rechazarDTO)
        {
            try
            {
                if (rechazarDTO == null)
                {
                    return BadRequest("El IdSolicitud es requerido");
                }

                var solicitud = _context.Solicitudesregistro.FirstOrDefault(s => s.IdSolicitud == rechazarDTO.IdSolicitud);
                if (solicitud == null)
                {
                    return NotFound("La solicitud especificada no existe");
                }

                if (solicitud.Estado != "Pendiente")
                {
                    return BadRequest("La solicitud ya fue procesada");
                }

                // Actualizar estado de la solicitud
                solicitud.Estado = "Rechazada";
                solicitud.Observaciones = rechazarDTO.Observaciones;
                _context.SaveChanges();

                return Ok(new { mensaje = "Solicitud rechazada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error al rechazar la solicitud", error = ex.Message });
            }
        }

        //[HttpGet("ping")] //prueba de conexion
        //public IActionResult Ping()
        //{
        //    return Ok("SolicitudesController OK");
        //}

    }
}
