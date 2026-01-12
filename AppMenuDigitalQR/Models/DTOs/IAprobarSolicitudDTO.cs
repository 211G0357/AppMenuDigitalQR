namespace AppMenuDigitalQR.Models.DTOs
{
    public interface IAprobarSolicitudDTO
    {
        public int IdSolicitud { get; set; }
        public string NombreUsuario { get; set; }
        public string Contraseña { get; set; }
        public string? Telefono { get; set; }
        public string? Direccion { get; set; }
    }
}
