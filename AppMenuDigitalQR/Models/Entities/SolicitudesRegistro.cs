using System;
using System.Collections.Generic;

namespace AppMenuDigitalQR.Models.Entities;

public partial class Solicitudesregistro
{
    public int IdSolicitud { get; set; }

    public string NombreRestaurante { get; set; } = null!;

    public string CorreoElectronico { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public DateTime FechaSolicitud { get; set; }

    public string Estado { get; set; } = null!;

    public string? Observaciones { get; set; }
}
