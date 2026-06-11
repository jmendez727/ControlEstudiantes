using System.Collections.Generic;
using System.Linq;

namespace ControlEstudiantes.Models;

public class Grupo
{
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public List<Estudiante> Estudiantes { get; set; } = new();

    public void AgregarEstudiante(Estudiante estudiante)
    {
        Estudiantes.Add(estudiante);
    }

    public double PromedioGeneral()
    {
        return Estudiantes.Count == 0 ? 0 : Estudiantes.Average(e => e.Promedio());
    }

    public IEnumerable<string> MostrarInfoEstudiantes()
    {
        return Estudiantes.Select(e => e.MostrarInfo());
    }

    public double PorcentajeAprobados()
    {
        if (Estudiantes.Count == 0) return 0;

        var aprobados = Estudiantes.Count(e => e.EstaAprobado());
        return aprobados * 100.0 / Estudiantes.Count;
    }

    public override string ToString()
    {
        return $"Grupo {Nombre} - Estudiantes: {Estudiantes.Count} - Promedio general: {PromedioGeneral():0.00}";
    }
}
