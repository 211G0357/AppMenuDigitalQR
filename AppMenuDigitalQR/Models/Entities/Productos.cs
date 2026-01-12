using System;
using System.Collections.Generic;

namespace AppMenuDigitalQR.Models.Entities;

public partial class Productos
{
    public int IdProducto { get; set; }

    public int IdCategoria { get; set; }

    public string NombreProducto { get; set; } = null!;

    public string? Descripcion { get; set; }

    public decimal Precio { get; set; }

    public string? ImagenUrl { get; set; }

    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;
}
