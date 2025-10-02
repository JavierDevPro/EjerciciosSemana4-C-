namespace eje1.Domain.Models;

public class Profesor : Person
{
    public string Especialidad { get; set; } = String.Empty;

    public ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
}