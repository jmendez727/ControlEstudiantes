using System.Collections.Generic;
using System.Linq;

namespace ControlEstudiantes.Models;

public class Asignatura
{
    public string? Codigo { get; set; }
    public string? Nombre { get; set; }
    public List<Grupo> Grupos { get; set; } = new();

    public void AgregarGrupo(Grupo grupo)
    {
        Grupos.Add(grupo);
    }

    public Grupo? ObtenerGrupo(string codigo)
    {
        return Grupos.FirstOrDefault(g => g.Codigo == codigo);
    }

    public override string ToString()
    {
        return $"Asignatura: {Nombre} ({Codigo}) - Grupos: {Grupos.Count}";
    }
}
