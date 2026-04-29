using SistemaFinanceiro.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaFinanceiro.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Lancamento> Lancamentos { get; set; }
    }
}
