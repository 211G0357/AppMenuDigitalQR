using AppMenuDigitalQR.Models.DTOs;
using AppMenuDigitalQR.Models.Entities;

namespace AppMenuDigitalQR.Services
{
    public interface IUsuariosService
    {
        // Registro hecho por Admin (genera y envía contraseña)
        Task Registrar(RegistroDTO dto);

        // Login de usuario
        string? Login(IniciarSesionDTO dto);

        // Obtener perfil por Id (desde el token)
        Usuarios? ObtenerPerfil(int userId);

        // Actualizar perfil de usuario
        bool ActualizarPerfil(int userId, EditarPerfilDTO dto, string? imagenPerfilUrl);
    }
}
