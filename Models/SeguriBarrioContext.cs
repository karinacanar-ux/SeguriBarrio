using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SeguriBarrio.Models;

namespace SeguriBarrio.Data
{
    public class SeguriBarrioContext : IdentityDbContext
    {
        public SeguriBarrioContext(DbContextOptions<SeguriBarrioContext> options)
            : base(options)
        {
        }

        public DbSet<Barrio> Barrio { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Alerta> Alerta { get; set; }
        public DbSet<Camara> Camara { get; set; }
        public DbSet<Evento> Evento { get; set; }
    }
}
