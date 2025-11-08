using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ColegioSanJose.Web.Models
{
    public class Alumno
    {
        public int AlumnoId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; }

        [Required, StringLength(100)]
        public string Apellido { get; set; }

        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [StringLength(50)]
        public string Grado { get; set; }

        // Relación: un alumno tiene muchos expedientes
        public ICollection<Expediente> Expedientes { get; set; }
    }
}
