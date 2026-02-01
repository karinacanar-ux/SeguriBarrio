using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SeguriBarrio.Models
{
    public class Barrio
    {
        public int BarrioId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Sector { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public ICollection<Camara> Camaras { get; set; } = new List<Camara>();
    }
}
