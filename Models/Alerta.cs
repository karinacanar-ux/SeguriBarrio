using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SeguriBarrio.Models
{
    public class Alerta
    {
        public int AlertaId { get; set; }

        [Required, StringLength(50)]
        public string TipoAlerta { get; set; } = string.Empty;

        [Required, StringLength(300)]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime FechaHora { get; set; } = DateTime.Now;

        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }

        public ICollection<Evento> Eventos { get; set; } = new List<Evento>();
    }
}
