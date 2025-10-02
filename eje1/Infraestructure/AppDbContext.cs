using eje1.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace eje1.Infraestructure;

public class AppDbContext : DbContext
{
    //esta capa es la conecta a la ORM o la que conecta con la base de datos
    //>>> dotnet add package Microsoft.EntityFrameworkCore
    //>>> dotnet add package Microsoft.EntityFrameworkCore.Design
    //>>> dotnet add package Pomelo.EntityFrameworkCore.MySql
    public DbSet<Estudiante> estudiantes { get; set; }
    public DbSet<Profesor> profesores { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySql(
            "server=localhost;" +
            "database=refuerzo_ef;" +
            "user=root;" +
            "password=Riwitactics123*",
            new MySqlServerVersion(new Version(8,0,49))
        );
    }
}