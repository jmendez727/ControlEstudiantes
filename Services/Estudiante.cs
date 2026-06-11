using System.Collections.Generic;
using System.Linq;

namespace ControlEstudiantes.Models;

public abstract class Estudiante : Persona
{
    public List<double> Calificaciones { get; set; } = new();

    public void AgregarNota(double nota)
    {
        Calificaciones.Add(nota);
    }

    public double Promedio()
    {
        return Calificaciones.Count == 0 ? 0 : Calificaciones.Average();
    }

    public bool EstaAprobado()
    {
        return Promedio() >= 70;
    }

    public override string MostrarInfo()
    {
        return $"{Nombre} - {Matricula} - Promedio: {Promedio():0.00}";
    }
}
