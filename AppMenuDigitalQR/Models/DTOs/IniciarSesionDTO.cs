namespace AppMenuDigitalQR.Models.DTOs
{
    public class IniciarSesionDTO : IIniciarSesionDTO
    {
        public string Correo { get; set; } = null!;
        public string Contraseña { get; set; } = null!;
    }
}
