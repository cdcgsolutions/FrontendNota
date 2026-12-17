using System.Text.Json;

namespace WEB1.Module.DTOs
{
    public class DispositivoBiometricoDTO
    {
        public int Id { get; set; }
        public string? NombreDispositivo { get; set; }
        public bool EstaActivo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? UltimoUso { get; set; }
    }

    public class BiometriaRegistrarConfirmarDTO
    {
        public string? NombreDispositivo { get; set; }
        public JsonElement AttestationResponse { get; set; }
    }

    public class BiometriaLoginOpcionesDTO
    {
        public string? NombreUsuario { get; set; }
    }

    public class BiometriaLoginOpcionesResponseDTO
    {
        public string ChallengeKey { get; set; } = string.Empty;
        public JsonElement Options { get; set; }
    }

    public class BiometriaLoginConfirmarDTO
    {
        public string ChallengeKey { get; set; } = string.Empty;
        public JsonElement AssertionResponse { get; set; }
    }
}
