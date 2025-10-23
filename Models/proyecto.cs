using System;
using System.ComponentModel.DataAnnotations;

namespace EVALUACIONPROYECTOMVC.Models
{
    public class Proyecto
    {
        [Key]
        public int ProyectoId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public string Estado { get; set; }
    }
}
