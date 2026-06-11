using ControlEstudiantes.Models;
using System.Linq;

// Lista de docentes en el sistema
List<Docente> docentes = new();
Docente? docenteActual = null;
Asignatura? asignaturaActual = null;

while (true)
{
    Console.WriteLine("\n===== MENU PRINCIPAL =====");
    if (docenteActual != null)
    {
        Console.WriteLine($"Docente: {docenteActual.Nombre}");
        if (asignaturaActual != null)
        {
            Console.WriteLine($"Asignatura: {asignaturaActual.Nombre}");
        }
    }
    Console.WriteLine("1. Seleccionar/Crear Docente");
    Console.WriteLine("2. Crear Asignatura");
    Console.WriteLine("3. Seleccionar Asignatura");
    Console.WriteLine("4. Crear Grupo");
    Console.WriteLine("5. Agregar Estudiante");
    Console.WriteLine("6. Registrar Nota");
    Console.WriteLine("7. Mostrar Notas");
    Console.WriteLine("8. % Aprobados");
    Console.WriteLine("0. Salir");

    string? op = Console.ReadLine();

    switch (op)
    {
        case "1":
            SeleccionarDocente();
            break;
        case "2":
            CrearAsignatura();
            break;
        case "3":
            SeleccionarAsignatura();
            break;
        case "4":
            CrearGrupo();
            break;
        case "5":
            AgregarEstudiante();
            break;
        case "6":
            RegistrarNota();
            break;
        case "7":
            Mostrar();
            break;
        case "8":
            Porcentaje();
            break;
        case "0":
            return;
    }
}

void SeleccionarDocente()
{
    Console.WriteLine("\n--- Docentes Disponibles ---");
    for (int i = 0; i < docentes.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {docentes[i].Nombre}");
    }
    Console.WriteLine($"{docentes.Count + 1}. Crear Nuevo Docente");

    Console.Write("Seleccione opción: ");
    string? opcion = Console.ReadLine();

    if (int.TryParse(opcion, out int idx) && idx > 0 && idx <= docentes.Count)
    {
        docenteActual = docentes[idx - 1];
        asignaturaActual = null;
        Console.WriteLine(OperationResult.Ok($"Docente seleccionado: {docenteActual.Nombre}").Message);
    }
    else if (opcion == (docentes.Count + 1).ToString())
    {
        Console.Write("Nombre del docente: ");
        string? nombre = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine(OperationResult.Fail("El nombre no puede estar vacío").Message);
            return;
        }

        docenteActual = new Docente { Nombre = nombre };
        docentes.Add(docenteActual);
        asignaturaActual = null;
        Console.WriteLine(OperationResult.Ok("Docente creado").Message);
    }
    else
    {
        Console.WriteLine(OperationResult.Fail("Opción inválida").Message);
    }
}

void CrearAsignatura()
{
    if (docenteActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar un docente primero").Message);
        return;
    }

    Console.Write("Código de asignatura: ");
    string? codigo = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(codigo))
    {
        Console.WriteLine(OperationResult.Fail("El código no puede estar vacío").Message);
        return;
    }

    if (docenteActual.ObtenerAsignatura(codigo) != null)
    {
        Console.WriteLine(OperationResult.Fail("La asignatura ya existe").Message);
        return;
    }

    Console.Write("Nombre de asignatura: ");
    string? nombre = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine(OperationResult.Fail("El nombre no puede estar vacío").Message);
        return;
    }

    Asignatura asignatura = new Asignatura { Codigo = codigo, Nombre = nombre };
    docenteActual.AgregarAsignatura(asignatura);

    Console.WriteLine(OperationResult.Ok("Asignatura creada").Message);
}

void SeleccionarAsignatura()
{
    if (docenteActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar un docente primero").Message);
        return;
    }

    if (docenteActual.Asignaturas.Count == 0)
    {
        Console.WriteLine(OperationResult.Fail("No hay asignaturas creadas").Message);
        return;
    }

    Console.WriteLine("\n--- Asignaturas Disponibles ---");
    for (int i = 0; i < docenteActual.Asignaturas.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {docenteActual.Asignaturas[i].Nombre}");
    }

    Console.Write("Seleccione asignatura: ");
    string? opcion = Console.ReadLine();

    if (int.TryParse(opcion, out int idx) && idx > 0 && idx <= docenteActual.Asignaturas.Count)
    {
        asignaturaActual = docenteActual.Asignaturas[idx - 1];
        Console.WriteLine(OperationResult.Ok($"Asignatura seleccionada: {asignaturaActual.Nombre}").Message);
    }
    else
    {
        Console.WriteLine(OperationResult.Fail("Opción inválida").Message);
    }
}

void CrearGrupo()
{
    if (asignaturaActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar una asignatura primero").Message);
        return;
    }

    Console.Write("Código del grupo: ");
    string? codigo = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(codigo))
    {
        Console.WriteLine(OperationResult.Fail("El código no puede estar vacío").Message);
        return;
    }

    if (asignaturaActual.ObtenerGrupo(codigo) != null)
    {
        Console.WriteLine(OperationResult.Fail("El grupo ya existe").Message);
        return;
    }

    Grupo grupo = new Grupo { Codigo = codigo };
    asignaturaActual.AgregarGrupo(grupo);

    Console.WriteLine(OperationResult.Ok("Grupo creado").Message);
}

void AgregarEstudiante()
{
    if (asignaturaActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar una asignatura primero").Message);
        return;
    }

    if (asignaturaActual.Grupos.Count == 0)
    {
        Console.WriteLine(OperationResult.Fail("No hay grupos en esta asignatura").Message);
        return;
    }

    Console.WriteLine("\n--- Grupos Disponibles ---");
    for (int i = 0; i < asignaturaActual.Grupos.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {asignaturaActual.Grupos[i].Codigo}");
    }

    Console.Write("Seleccione grupo: ");
    string? opcion = Console.ReadLine();

    if (!int.TryParse(opcion, out int idx) || idx < 1 || idx > asignaturaActual.Grupos.Count)
    {
        Console.WriteLine(OperationResult.Fail("Opción inválida").Message);
        return;
    }

    Grupo grupo = asignaturaActual.Grupos[idx - 1];

    Console.Write("Nombre del estudiante: ");
    string? nombre = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(nombre))
    {
        Console.WriteLine(OperationResult.Fail("El nombre no puede estar vacío").Message);
        return;
    }

    Console.Write("Matrícula: ");
    string? matricula = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(matricula))
    {
        Console.WriteLine(OperationResult.Fail("La matrícula no puede estar vacía").Message);
        return;
    }

    if (grupo.Estudiantes.Any(e => e.Matricula == matricula))
    {
        Console.WriteLine(OperationResult.Fail("Ya existe un estudiante con esa matrícula").Message);
        return;
    }

    Console.Write("Tipo (1 presencial / 2 distancia): ");
    string? tipo = Console.ReadLine();

    Estudiante est;

    if (tipo == "1")
        est = new EstudiantePresencial();
    else
        est = new EstudianteDistance();

    est.Nombre = nombre;
    est.Matricula = matricula;

    grupo.AgregarEstudiante(est);

    Console.WriteLine(OperationResult.Ok("Estudiante agregado").Message);
}

void RegistrarNota()
{
    if (asignaturaActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar una asignatura primero").Message);
        return;
    }

    if (asignaturaActual.Grupos.Count == 0)
    {
        Console.WriteLine(OperationResult.Fail("No hay grupos en esta asignatura").Message);
        return;
    }

    Console.WriteLine("\n--- Grupos Disponibles ---");
    for (int i = 0; i < asignaturaActual.Grupos.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {asignaturaActual.Grupos[i].Codigo}");
    }

    Console.Write("Seleccione grupo: ");
    string? opcion = Console.ReadLine();

    if (!int.TryParse(opcion, out int idx) || idx < 1 || idx > asignaturaActual.Grupos.Count)
    {
        Console.WriteLine(OperationResult.Fail("Opción inválida").Message);
        return;
    }

    Grupo grupo = asignaturaActual.Grupos[idx - 1];

    Console.Write("Matrícula del estudiante: ");
    string? matricula = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(matricula))
    {
        Console.WriteLine(OperationResult.Fail("La matrícula no puede estar vacía").Message);
        return;
    }

    var est = grupo.Estudiantes.FirstOrDefault(e => e.Matricula == matricula);

    if (est == null)
    {
        Console.WriteLine(OperationResult.Fail("No existe estudiante con esa matrícula").Message);
        return;
    }

    Console.Write("Nota: ");
    string? notaStr = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(notaStr) || !double.TryParse(notaStr, out double nota))
    {
        Console.WriteLine(OperationResult.Fail("La nota debe ser un número válido").Message);
        return;
    }

    if (nota < 0 || nota > 100)
    {
        Console.WriteLine(OperationResult.Fail("La nota debe estar entre 0 y 100").Message);
        return;
    }

    est.AgregarNota(nota);

    Console.WriteLine(OperationResult.Ok("Nota registrada").Message);
}

void Mostrar()
{
    if (asignaturaActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar una asignatura primero").Message);
        return;
    }

    if (asignaturaActual.Grupos.Count == 0)
    {
        Console.WriteLine(OperationResult.Fail("No hay grupos en esta asignatura").Message);
        return;
    }

    Console.WriteLine($"\n===== LISTADO DE NOTAS - {asignaturaActual.Nombre} =====");

    foreach (var g in asignaturaActual.Grupos)
    {
        Console.WriteLine($"\n--- Grupo {g.Codigo} ---");
        if (g.Estudiantes.Count == 0)
        {
            Console.WriteLine("  No hay estudiantes");
        }
        else
        {
            foreach (var e in g.Estudiantes)
            {
                Console.WriteLine($"  {e.MostrarInfo()}");
            }
        }
    }
}

void Porcentaje()
{
    if (asignaturaActual == null)
    {
        Console.WriteLine(OperationResult.Fail("Debe seleccionar una asignatura primero").Message);
        return;
    }

    if (asignaturaActual.Grupos.Count == 0)
    {
        Console.WriteLine(OperationResult.Fail("No hay grupos en esta asignatura").Message);
        return;
    }

    Console.WriteLine($"\n===== PORCENTAJE DE APROBADOS - {asignaturaActual.Nombre} =====");

    foreach (var g in asignaturaActual.Grupos)
    {
        Console.WriteLine($"Grupo {g.Codigo}: {g.PorcentajeAprobados():0.00}% aprobados");
    }
}
