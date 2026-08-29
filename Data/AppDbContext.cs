using Microsoft.EntityFrameworkCore;

namespace Capacitacion.Entities;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Curso> Cursos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Curso>().HasData(
            new Curso{Id = 1, Nombre = "Curso de C#", Descripcion = "Aprende C# desde cero", Duracion = 40},
            new Curso{Id = 2, Nombre = "Curso de ASP.NET Core", Descripcion = "Desarrollo web con ASP.NET Core", Duracion = 60}
        );
    }
}