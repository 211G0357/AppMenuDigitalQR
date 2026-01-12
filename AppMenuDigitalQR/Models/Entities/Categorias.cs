using System;
using System.Collections.Generic;

namespace AppMenuDigitalQR.Models.Entities;

public partial class Categorias
{
    public int IdCategoria { get; set; }

    public int IdMenu { get; set; }

    public string NombreCategoria { get; set; } = null!;

    public virtual Menus IdMenuNavigation { get; set; } = null!;

    public virtual ICollection<Productos> Productos { get; set; } = new List<Productos>();
}
