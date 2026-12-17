using System.ComponentModel.DataAnnotations;

namespace WEB1.Module.DTOs
{
    public class PushSuscribirDTO
    {
        [Required]
        public string Endpoint { get; set; } = string.Empty;

        [Required]
        public string P256dh { get; set; } = string.Empty;

        [Required]
        public string Auth { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? NombreDispositivo { get; set; }
    }

    public class DispositivoPushDTO
    {
        public int Id { get; set; }
        public string? NombreDispositivo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? UltimoEnvio { get; set; }
    }

    public class VapidKeyResponseDTO
    {
        public string PublicKey { get; set; } = string.Empty;
        public bool Habilitado { get; set; }
    }

    public class NotaEventoTiempoRealDTO
    {
        public string Accion { get; set; } = "actualizada";
        public int NotaId { get; set; }
        public string ActorNombre { get; set; } = string.Empty;
        public NotaDTO? Nota { get; set; }
    }
}
