using AppMenuDigitalQR.Models.Entities;

namespace AppMenuDigitalQR.Repositories
{
    public interface IUsuariosRepository
    {
        Usuarios? ObtenerPorCorreo(string correo);
    }
}
