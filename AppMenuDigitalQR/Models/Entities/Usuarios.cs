using System;
using System.Collections.Generic;

namespace AppMenuDigitalQR.Models.Entities;

public partial class Usuarios
{
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = null!;

    public string CorreoElectronico { get; set; } = null!;

    public string Contraseña { get; set; } = null!;

    public string Rol { get; set; } = null!;

    public DateTime? FechaRegistro { get; set; }

    public string? ImagenPerfil { get; set; }

    public virtual RefreshTokens? RefreshTokens { get; set; }

    public virtual ICollection<Restaurantes> Restaurantes { get; set; } = new List<Restaurantes>();
}
