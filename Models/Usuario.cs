using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SeguriBarrio.Models
{
    public class Usuario
    {
        public int UsuarioId { get; set; }

        [Required, StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(80)]
        public string Apellido { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        
        public string Email { get; set; } = string.Empty;

        [Required]
        public int BarrioId { get; set; }
        public Barrio? Barrio { get; set; }

        public ICollection<Alerta> Alertas { get; set; } = new List<Alerta>();
    }
}
