namespace AppMenuDigitalQR.Models.DTOs
{
    public class RegistroDTO : IRegistroDTO
    {
        public string CorreoElectronico { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string Telefono { get; set; } = null!;
        public string Contraseña { get; set; } = null!;
    }
}
