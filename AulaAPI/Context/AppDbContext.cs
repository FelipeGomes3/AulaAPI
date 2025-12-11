using AulaAPI.Models;
using Microsoft.EntityFrameworkCore;
namespace AulaAPI.Context
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions options):base(options) 
        { }
        public DbSet<Plano> Planos { get; set; }

        public DbSet<Exercicio> Exercicios { get; set; }

    }
}
