namespace AppMenuDigitalQR.Models.DTOs
{
    public class UsuarioDTO
    {
        public string Nombre { get; set; } = null!;
        public string CorreoElectronico { get; set; } = null!;
        public string Rol { get; set; } = null!;

        public string Contraseña { get; set; } = null!;
    }
}
