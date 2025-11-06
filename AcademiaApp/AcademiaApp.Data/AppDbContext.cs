using AcademiaApp.Models;
using Microsoft.EntityFrameworkCore;

namespace AcademiaApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Carrera> Carreras { get; set; }
        public DbSet<Estudiante> Estudiantes { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}

