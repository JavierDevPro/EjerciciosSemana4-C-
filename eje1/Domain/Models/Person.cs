using System.ComponentModel.DataAnnotations;

namespace eje1.Domain.Models;

public abstract class Person
{
    [Key]
    public int Id { get; set; }
    public string Nombre { get; set; } = String.Empty;
    public string Apellido { get; set; } = String.Empty;
    public int edad { get; set; }
}