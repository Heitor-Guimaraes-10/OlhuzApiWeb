using Microsoft.EntityFrameworkCore;
using OlhuzApiWeb.Model;
namespace OlhuzApiWeb.Data
{

        public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
            {
            }

            public DbSet<Usuario> Usuario { get; set; }
            public DbSet<Configuracao> Configuracao { get; set; }


        }
}



