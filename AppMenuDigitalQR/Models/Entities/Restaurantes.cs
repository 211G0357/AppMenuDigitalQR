using System;
using System.Collections.Generic;

namespace AppMenuDigitalQR.Models.Entities;

public partial class Restaurantes
{
    public int IdRestaurante { get; set; }

    public int IdUsuario { get; set; }

    public string NombreRestaurante { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? UrlQr { get; set; }

    public virtual Usuarios IdUsuarioNavigation { get; set; } = null!;

    public virtual Menus? Menus { get; set; }
}
