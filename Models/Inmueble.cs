using System.ComponentModel.DataAnnotations;

namespace InmoPortal.Models
{
    public class Inmueble
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string Codigo { get; set; } = null!;

        [Required, StringLength(100)]
        public string Titulo { get; set; } = null!;

        public string? Imagen { get; set; }

        [Required]
        public string Tipo { get; set; } = null!; // Departamento, Casa, Oficina, Local

        [Required]
        public string Ciudad { get; set; } = null!;

        [Required]
        public string Direccion { get; set; } = null!;

        [Range(1, 20)]
        public int Dormitorios { get; set; }

        [Range(1, 20)]
        public int Banos { get; set; }

        [Range(1, int.MaxValue)]
        public int MetrosCuadrados { get; set; }

        [Range(1, double.MaxValue)]
        public decimal Precio { get; set; }

        public bool Activo { get; set; } = true;
    }
}
