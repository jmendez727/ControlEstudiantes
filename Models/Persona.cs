namespace ControlEstudiantes.Models;

public abstract class Persona
{
    public string? Nombre { get; set; }
    public string? Matricula { get; set; }

    public abstract string MostrarInfo();
}
