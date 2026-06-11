namespace ControlEstudiantes.Models;

public class EstudianteDistance : Estudiante
{
    public string? Plataforma { get; set; }

    public override string MostrarInfo()
    {
        return $"[A distancia] {base.MostrarInfo()} - Plataforma: {Plataforma}";
    }
}
