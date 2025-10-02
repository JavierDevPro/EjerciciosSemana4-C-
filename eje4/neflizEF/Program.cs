// See https://aka.ms/new-console-template for more information

using neflizEF.Data;
using neflizEF.Domain.Models;
using neflizEF.Services;

Console.WriteLine("Hello, World!");

var context = new AppDbContext();
var peliculaServices = new PeliculaServices();

peliculaServices.create(new Pelicula()
{
    Clasificacion = 18,
    Descripcion = "Esta mela",
    Titulo = "La ultima mirada del visco"
});