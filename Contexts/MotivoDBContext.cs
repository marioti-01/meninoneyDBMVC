using meninoNey_mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace meninoNey_mvc.Contexts
{
    public class MotivoDBContext : DbContext
    {
        public MotivoDBContext(DbContextOptions<MotivoDBContext> options) : base(options) { }

        public DbSet<Motivo> Motivo { get; set; }
    }
}