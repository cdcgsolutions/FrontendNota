using System.ComponentModel.DataAnnotations;

namespace WEB1.Module.DTOs
{
    public class NotaItemDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El texto del ítem es obligatorio.")]
        [MaxLength(250)]
        public string Texto { get; set; } = string.Empty;

        public bool Completado { get; set; }
        public int Orden { get; set; }
    }

    public class NotaDTO
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Contenido { get; set; }
        public bool EsChecklist { get; set; }
        public bool EsFijada { get; set; }
        public int UsuarioCreadorId { get; set; }
        public string UsuarioCreadorNombre { get; set; } = string.Empty;
        public bool EsMia { get; set; }
        public bool PuedoEditar { get; set; }
        public List<int> CompartidaConIds { get; set; } = new();
        public string? CompartidaConNombre { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime? FechaActualizacion { get; set; }
        public DateTime? FechaArchivado { get; set; }
        public bool EstaArchivada => FechaArchivado.HasValue;
        public List<NotaItemDTO> Items { get; set; } = new();
    }

    public class NotaCrearEditarDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título es obligatorio.")]
        [MaxLength(150)]
        public string Titulo { get; set; } = string.Empty;

        public string? Contenido { get; set; }
        public bool EsChecklist { get; set; } = true;
        public bool EsFijada { get; set; }
        public int? CompartirConUsuarioId { get; set; }
        public bool PuedeEditarCompartido { get; set; } = true;
        public List<NotaItemDTO> Items { get; set; } = new();
    }

    public class NotaAccionRapidaDTO
    {
        public int NotaId { get; set; }
        public int? ToggleItemId { get; set; }

        [MaxLength(250)]
        public string? NuevoItemTexto { get; set; }

        public bool ToggleFijar { get; set; }
        public bool ToggleArchivar { get; set; }
    }
}
