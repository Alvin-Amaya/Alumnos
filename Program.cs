// Alvin Asael Amaya Pineda | 20241930068

using Alumnos;

List<Alumno> alumnos = new List<Alumno>(8);

Alumno alumno0 = new Alumno("Alvin", "Amaya", new DateTime(2004, 06, 14), 85);
Alumno alumno1 = new Alumno("Brandon", "Cruz", new DateTime(2003, 11, 22), 90);
Alumno alumno2 = new Alumno("Carlos", "Cruz", new DateTime(2004, 01, 05), 78);
Alumno alumno3 = new Alumno("Diana", "Díaz", new DateTime(2003, 09, 30), 92);
Alumno alumno4 = new Alumno("Elena", "Espinoza", new DateTime(2004, 03, 18), 88);
Alumno alumno5 = new Alumno("Fernando", "Fernández", new DateTime(2003, 12, 10), 80);
Alumno alumno6 = new Alumno("Gabriela", "García", new DateTime(2004, 05, 25), 95);
Alumno alumno7 = new Alumno("Héctor", "Espinoza", new DateTime(2003, 08, 15), 82);

alumnos.Add(alumno0);
alumnos.Add(alumno1);
alumnos.Add(alumno2);
alumnos.Add(alumno3);
alumnos.Add(alumno4);
alumnos.Add(alumno5);
alumnos.Add(alumno6);
alumnos.Add(alumno7);

void MostrarAlumnos(List<Alumno> alumnos)
{
    foreach (Alumno alumno in alumnos)
    {
        Console.WriteLine("| Nombre | Apellido | Fecha Nacimiento | Nota");
        Console.WriteLine($"| {alumno.Nombre} | {alumno.Apellido} | {alumno.FechaNacimiento.ToShortDateString()} | {alumno.Nota}");
    }
}

// Al puro estilo programacion funcional. Funciones lambda y de orden superior :)
Console.WriteLine("\nFiltrar por apellido");
MostrarAlumnos(alumnos.Where(x => x.Apellido == "Cruz").ToList());
Console.WriteLine("\nFiltrar por fecha de nacimiento");
MostrarAlumnos(alumnos.Where(x => x.FechaNacimiento == new DateTime(2004, 6, 14)).ToList());
Console.WriteLine("\nFiltrar por nota");
MostrarAlumnos(alumnos.Where(x => x.Nota >= 90).ToList());

Console.WriteLine($"\nNota promedio: {alumnos.Sum(x => x.Nota) / alumnos.Count}");