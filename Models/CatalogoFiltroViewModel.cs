using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace InmoPortal.Models
{
    public class CatalogoFiltroViewModel
    {
        public string? Ciudad { get; set; }
        public string? Tipo { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Precio mínimo no puede ser negativo")]
        public decimal? PrecioMin { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Precio máximo no puede ser negativo")]
        public decimal? PrecioMax { get; set; }

        [Range(0, 20, ErrorMessage = "Dormitorios no puede ser negativo")]
        public int? Dormitorios { get; set; }

        public int Pagina { get; set; } = 1;
        public int TamanoPagina { get; set; } = 5;

        public IEnumerable<Inmueble>? Resultados { get; set; }

        public IEnumerable<string>? CiudadesDisponibles { get; set; }
        public IEnumerable<string>? TiposDisponibles { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (PrecioMin.HasValue && PrecioMax.HasValue && PrecioMin > PrecioMax)
            {
                yield return new ValidationResult("El precio mínimo no puede ser mayor al máximo",
                    new[] { nameof(PrecioMin), nameof(PrecioMax) });
            }
        }
    }
}