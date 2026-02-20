using _20251900152_Iván_Machado_Ejercicio5_Listado_de_Alumnos;

Console.WriteLine("Iván Ernesto Machado Obando 20251900152");
List<Alumno> alumnos = new List<Alumno>();

Alumno alumno1 = new Alumno
{
    Nombre = "Ana",
    Apellido = "Machado",
    Nacimiento = new DateTime(2008, 01, 31),
    Nota1 = 85,
};
Alumno alumno2 = new Alumno
{
    Nombre = "Gabriela",
    Apellido = "Pérez",
    Nacimiento = new DateTime(2008, 02, 20),
    Nota1 = 80,
};
Alumno alumno3 = new Alumno
{
    Nombre = "Jacinto",
    Apellido = "Machado",
    Nacimiento = new DateTime(2008, 03, 11),
    Nota1 = 90,
};
Alumno alumno4 = new Alumno
{
    Nombre = "Jonas",
    Apellido = "Machado",
    Nacimiento = new DateTime(2008, 04, 05),
    Nota1 = 95,
};
Alumno alumno5 = new Alumno
{
    Nombre = "Roberto",
    Apellido = "Pérez",
    Nacimiento = new DateTime(2008, 04, 05),
    Nota1 = 71,
};
Alumno alumno6 = new Alumno
{
    Nombre = "Ana",
    Apellido = "Pérez",
    Nacimiento = new DateTime(2008, 01, 11),
    Nota1 = 70,
};
Alumno alumno7 = new Alumno
{
    Nombre = "Andre",
    Apellido = "Machado",
    Nacimiento = new DateTime(2008, 07, 08),
    Nota1 = 100,
};
Alumno alumno8 = new Alumno
{
    Nombre = "Ramon",
    Apellido = "Machado",
    Nacimiento = new DateTime(2008, 04, 10),
    Nota1 = 89,
};

alumnos.Add(alumno1);
alumnos.Add(alumno2);
alumnos.Add(alumno3);
alumnos.Add(alumno4);
alumnos.Add(alumno5);
alumnos.Add(alumno6);
alumnos.Add(alumno7);
alumnos.Add(alumno8);

//Filtros

//Por Apellido
string FiltroApellido = "Pérez";

List<Alumno> ApellidosFiltrados = alumnos.Where(x => x.Apellido == FiltroApellido).ToList();

if (!ApellidosFiltrados.Any())
{
    Console.WriteLine($"\nNo se han encontrado alumnos con el apellido\n");
}
else
{
    Console.WriteLine("\nFiltrando por apellido\n");
    foreach (var alumno in ApellidosFiltrados)
    {
        Console.WriteLine($"Nombre: {alumno.Nombre}, " +
            $"Apellido: {alumno.Apellido}, " +
            $"Fecha de Nacimiento: {alumno.Nacimiento:dd/MM/yyyy}, " +
            $"Notas: Primer parcial {alumno.Nota1}");
    }
}

//Fecha de Nacimiento
DateTime filtroFecha = new DateTime(2008, 05, 01);
List<Alumno> maestrosConFiltroDeFecha =
    alumnos.Where(x => x.Nacimiento > filtroFecha).ToList();
Console.WriteLine("\nFiltrando por fecha de nacimiento\n");
foreach (var alumno in maestrosConFiltroDeFecha)
{
    Console.WriteLine($"Nombre: {alumno.Nombre}, " +
        $"Apellido: {alumno.Apellido}, " +
        $"Fecha de Nacimiento: {alumno.Nacimiento:dd/MM/yyyy}, " +
        $"Notas: Primer parcial {alumno.Nota1}");
}

//Filtro por Notas
int filtroNota1 = 80;
List<Alumno> NotasFiltradas1 = alumnos.Where(x => x.Nota1 >= filtroNota1).ToList();
Console.WriteLine("\nFiltrando por notas\n");
foreach (var alumno in NotasFiltradas1)
{
    Console.WriteLine($"Nombre: {alumno.Nombre}, " +
        $"Apellido: {alumno.Apellido}, " +
        $"Fecha de Nacimiento: {alumno.Nacimiento:dd/MM/yyyy}, " +
        $"Notas: Primer parcial {alumno.Nota1}");
}

//Promedio por alumno
int Sumatoria= 0;
foreach (var alumno in alumnos)
{
    Sumatoria= Sumatoria + alumno.Nota1;
}
double PromedioNotas = Sumatoria / 8;
Console.WriteLine($"\nPromedio de notas de los alumnos es de: {PromedioNotas}\n");