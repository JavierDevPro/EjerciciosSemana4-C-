using Microsoft.EntityFrameworkCore;
using neflizEF.Domain.Models;

namespace neflizEF.Data;

public class AppDbContext : DbContext
{
    public DbSet<Episodio> Episodios { get; set; }
    
    public DbSet<Serie> Series { get; set; }
    public DbSet<Pelicula> Peliculas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseMySql(
                connectionString: "server=localhost;" +
                                  "port=3306;" +
                                  "user=root;" +
                                  "password=Riwitactics123*;" +
                                  "database=netflix;",
                MySqlServerVersion.AutoDetect("server=localhost;" +
                                              "port=3306;" +
                                              "user=root;" +
                                              "password=Riwitactics123*;" +
                                              "database=netflix;")
            );
        }
    }
}