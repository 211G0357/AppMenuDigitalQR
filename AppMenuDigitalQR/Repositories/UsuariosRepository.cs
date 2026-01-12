using AppMenuDigitalQR.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AppMenuDigitalQR.Repositories
{
    public class UsuariosRepository
        : Repository<Usuarios>, IUsuariosRepository
    {
        public UsuariosRepository(MenusdigitalesContext context)
            : base(context)
        {
        }

        public Usuarios? ObtenerPorCorreo(string correo)
        {
            return Context.Set<Usuarios>()
                .AsNoTracking()
                .FirstOrDefault(u => u.CorreoElectronico == correo);
        }
    }
}
