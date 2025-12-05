using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace B_U2_S1_G5_PROJECT.Models.Entities
{

    public class Polizia2DbContext:DbContext
    {
    public Polizia2DbContext(DbContextOptions<Polizia2DbContext> options) : base(options)
        {
        }
    public DbSet<Anagrafica> Anagrafiche { get; set; }
        public DbSet<TipoViolazione> TipiViolazioni { get; set; }
        public DbSet<Verbale> Verbali { get; set; }
    }
    }
