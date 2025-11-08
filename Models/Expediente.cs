using System.ComponentModel.DataAnnotations;

namespace ColegioSanJose.Web.Models
{
    public class Expediente
    {
        public int ExpedienteId { get; set; }

        [Required]
        public int AlumnoId { get; set; }

        [Required]
        public int MateriaId { get; set; }

        [Range(0, 10)]
        public decimal NotaFinal { get; set; }

        [StringLength(500)]
        public string Observaciones { get; set; }

        // Relaciones de navegación
        public Alumno Alumno { get; set; }
        public Materia Materia { get; set; }
    }
}
