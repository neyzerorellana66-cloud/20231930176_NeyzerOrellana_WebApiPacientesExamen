using _20231930176_NeyzerOrellana_WebApiPacientesExamen.Models;
using Microsoft.EntityFrameworkCore;

namespace _20231930176_NeyzerOrellana_WebApiPacientesExamen.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Paciente> Pacientes { get; set; }
    }
}