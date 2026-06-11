namespace ControlEstudiantes.Models;

public class Docente
{
    public string? Nombre { get; set; }
    public List<Asignatura> Asignaturas { get; set; } = new();

    public void AgregarAsignatura(Asignatura asignatura)
    {
        Asignaturas.Add(asignatura);
    }

    public Asignatura? ObtenerAsignatura(string codigo)
    {
        return Asignaturas.FirstOrDefault(a => a.Codigo == codigo);
    }

    public override string ToString()
    {
        return $"Docente: {Nombre} - Asignaturas: {Asignaturas.Count}";
    }
}
