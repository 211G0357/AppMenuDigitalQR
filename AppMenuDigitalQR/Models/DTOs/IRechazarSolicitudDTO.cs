namespace AppMenuDigitalQR.Models.DTOs
{
    public interface IRechazarSolicitudDTO
    {
        public int IdSolicitud { get; set; }
        public string? Observaciones { get; set; }
    }
}
