using eje1.Aplication.Services;
using eje1.Domain.Models;
using eje1.Infraestructure;

namespace eje1;

public class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();
        var serviceE = new EstudianteService(context);
        var serviceP = new ProfesorService(context);

        Console.WriteLine(serviceP.Delete(1).Result);
        // var profesor = new Profesor
        // {
        //     Especialidad = "Algoritmos"
        // };
        //
        // serviceP.Registrar(profesor);
        //
        // var estudiante = new Estudiante
        // {
        //     Carrera = "desarrollo",
        //     IdProfesor = 1
        // };
        //
        // serviceE.Registrar(estudiante);
    }
}