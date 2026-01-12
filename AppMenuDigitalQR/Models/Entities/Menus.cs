using System;
using System.Collections.Generic;

namespace AppMenuDigitalQR.Models.Entities;

public partial class Menus
{
    public int IdMenu { get; set; }

    public int IdRestaurante { get; set; }

    public string NombreMenu { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }

    public bool? Activo { get; set; }

    public virtual ICollection<Categorias> Categorias { get; set; } = new List<Categorias>();

    public virtual Restaurantes IdRestauranteNavigation { get; set; } = null!;
}
