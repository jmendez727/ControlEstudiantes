namespace ControlEstudiantes.Models;

public class EstudiantePresencial : Estudiante
{
    public string? Aula { get; set; }

    public override string MostrarInfo()
    {
        return $"[Presencial] {base.MostrarInfo()} - Aula: {Aula}";
    }
}
