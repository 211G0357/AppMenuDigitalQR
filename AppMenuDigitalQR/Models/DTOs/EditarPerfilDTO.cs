namespace AppMenuDigitalQR.Models.DTOs
{
    public class EditarPerfilDTO : IEditarPerfilDTO
    {
        public string? Nombre { get; set; }
        public string? CorreoElectronico { get; set; }
    }
}
