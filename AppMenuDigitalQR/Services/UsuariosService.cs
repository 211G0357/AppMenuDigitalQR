using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;
using AppMenuDigitalQR.Repositories;
using AppMenuDigitalQR.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;


namespace AppMenuDigitalQR.Services
{
    public class UsuariosService : IUsuariosService
    {
        private readonly IRepository<Usuarios> _usuariosRepository;
        private readonly IUsuariosRepository _usuariosRepositoryy; //Con este repositorio busco por correo
        private readonly IConfiguration _configuration;
        private readonly IEmailService _emailService;

        public UsuariosService(
            IRepository<Usuarios> usuariosRepository,
            IUsuariosRepository usuariosRepositoryy,
            IConfiguration configuration,
            IEmailService emailService)
        {
            _usuariosRepository = usuariosRepository;
            _usuariosRepositoryy = usuariosRepositoryy;
            _configuration = configuration;
            _emailService = emailService;
        }

        public async Task Registrar(RegistroDTO dto)
        {
            var usuario = new Usuarios
            {
                Nombre = dto.Nombre,
                CorreoElectronico = dto.CorreoElectronico,
                Contraseña = Helpers.EncriptacionHelper.GetHash(dto.Contraseña),
                Rol = "Restaurante", // Asignar rol por defecto
                FechaRegistro = DateTime.Now
            };

            _usuariosRepository.Insert(usuario);

            await _emailService.EnviarCredencialesAsync(
                dto.CorreoElectronico,
                dto.Nombre,
                dto.Contraseña
            );
        }


        // Login
        public string? Login(IniciarSesionDTO dto)
        {
            var usuario = _usuariosRepositoryy.ObtenerPorCorreo(dto.Correo);
            if (usuario == null) return null;

            var hash = EncriptacionHelper.GetHash(dto.Contraseña);

            if (hash != usuario.Contraseña)
                return null;

            return GenerarToken(usuario);
        }

        // 👤 Obtener perfil
        public Usuarios? ObtenerPerfil(int userId)
        {
            return _usuariosRepository.Get(userId);
        }

        // Actualizar perfil de usuario
        public bool ActualizarPerfil(int userId, EditarPerfilDTO dto, string? imagenPerfilUrl)
        {
            var usuario = _usuariosRepository.Get(userId);
            if (usuario == null)
                return false;

            // Validar que el correo no esté en uso por otro usuario
            if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico) && dto.CorreoElectronico != usuario.CorreoElectronico)
            {
                var usuarioExistente = _usuariosRepositoryy.ObtenerPorCorreo(dto.CorreoElectronico);
                if (usuarioExistente != null && usuarioExistente.IdUsuario != userId)
                {
                    return false; // El correo ya está en uso
                }
            }

            // Actualizar campos
            if (!string.IsNullOrWhiteSpace(dto.Nombre))
                usuario.Nombre = dto.Nombre.Trim();

            if (!string.IsNullOrWhiteSpace(dto.CorreoElectronico))
                usuario.CorreoElectronico = dto.CorreoElectronico.Trim();

            if (!string.IsNullOrWhiteSpace(imagenPerfilUrl))
                usuario.ImagenPerfil = imagenPerfilUrl;

            _usuariosRepository.Update(usuario);
            return true;
        }

        // ===============================
        // Helpers
        // ===============================

        private string GenerarToken(Usuarios usuario)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Email, usuario.CorreoElectronico),
                new Claim(ClaimTypes.Role, usuario.Rol)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["JwtSettings:SecretKey"] ?? "")
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(4),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
