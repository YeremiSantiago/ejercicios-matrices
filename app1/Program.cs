public class Program
{
    public static void Main(string[] args)
    {
        int numEstudiantes = 4;
        int numAsignaturas = 3;
        string[] estudiantes = { "Estudiante 1", "Estudiante 2", "Estudiante 3", "Estudiante 4" };
        string[] asignaturas = { "Matemáticas", "Español", "Ciencias" };
        double[,] calificaciones = new double[numEstudiantes, numAsignaturas];

        // Ingreso de calificaciones
        Console.WriteLine("REGISTRO DE CALIFICACIONES");
        for (int i = 0; i < numEstudiantes; i++)
        {
            Console.WriteLine($"\n{estudiantes[i]}:");
            for (int j = 0; j < numAsignaturas; j++)
            {
                Console.Write($"  {asignaturas[j]}: ");
                calificaciones[i, j] = double.Parse(Console.ReadLine());
            }
        }

        // Promedio por estudiante
        Console.WriteLine("\nPROMEDIO POR ESTUDIANTE");
        for (int i = 0; i < numEstudiantes; i++)
        {
            double suma = 0;
            for (int j = 0; j < numAsignaturas; j++)
                suma += calificaciones[i, j];


            double promedio = suma / numAsignaturas;
            Console.WriteLine($"  {estudiantes[i]}: {promedio:F2}");
        }

        // Promedio por asignatura
        Console.WriteLine("\nPROMEDIO POR ASIGNATURA");
        for (int j = 0; j < numAsignaturas; j++)
        {
            double suma = 0;
            for (int i = 0; i < numEstudiantes; i++)
                suma += calificaciones[i, j];

            double promedio = suma / numEstudiantes;
            Console.WriteLine($"  {asignaturas[j]}: {promedio:F2}");
        }

        Console.WriteLine("\nPresiona una tecla para salir...");
        Console.ReadKey();
    }
}