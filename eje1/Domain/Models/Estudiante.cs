namespace eje1.Domain.Models;

public class Estudiante : Person
{
    public string Carrera { get; set; } = String.Empty;
    
    public int IdProfesor { get; set; }
    public Profesor Profesor { get; set; }
}