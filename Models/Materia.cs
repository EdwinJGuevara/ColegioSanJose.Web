using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ColegioSanJose.Web.Models
{
    public class Materia
    {
        public int MateriaId { get; set; }

        [Required, StringLength(150)]
        public string NombreMateria { get; set; }

        [StringLength(150)]
        public string Docente { get; set; }

        // Relación: una materia tiene muchos expedientes
        public ICollection<Expediente> Expedientes { get; set; }
    }
}
