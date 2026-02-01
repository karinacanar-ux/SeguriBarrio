using System;
using System.ComponentModel.DataAnnotations;

namespace SeguriBarrio.Models
{
    public class Camara
    {
        public int CamaraId { get; set; }

        [Required, StringLength(150)]
        public string Ubicacion { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Estado { get; set; } = "Activa";

        public DateTime FechaInstalacion { get; set; } = DateTime.Now;

        public int BarrioId { get; set; }
        public Barrio? Barrio { get; set; }
    }
}
