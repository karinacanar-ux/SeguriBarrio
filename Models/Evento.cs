using System;
using System.ComponentModel.DataAnnotations;

namespace SeguriBarrio.Models
{
    public class Evento
    {
        public int EventoId { get; set; }

        [Required, StringLength(120)]
        public string Titulo { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string Observacion { get; set; } = string.Empty;

        public DateTime FechaEvento { get; set; } = DateTime.Now;

        public int AlertaId { get; set; }
        public Alerta? Alerta { get; set; }
    }
}
