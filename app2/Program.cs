public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("MATRIZ BIDIMENSIONAL");

        Console.Write("\nIngresa el número de filas: ");
        int filas = int.Parse(Console.ReadLine());

        Console.Write("Ingresa el número de columnas: ");
        int columnas = int.Parse(Console.ReadLine());

        int[,] matriz = new int[filas, columnas];

        // Ingreso de valores
        Console.WriteLine("\nIngresa los valores de la matriz");
        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"  Elemento [{i}][{j}]: ");
                matriz[i, j] = int.Parse(Console.ReadLine());
            }
        }

        // Mostrar matriz
        Console.WriteLine("\nMATRIZ INGRESADA");
        for (int i = 0; i < filas; i++)
        {
            Console.Write("  ");
            for (int j = 0; j < columnas; j++)
            {
                Console.Write($"{matriz[i, j],6}");
            }
            Console.WriteLine();
        }

        // Buscar máximo y mínimo
        int max = matriz[0, 0], min = matriz[0, 0];
        int filMax = 0, colMax = 0;
        int filMin = 0, colMin = 0;

        for (int i = 0; i < filas; i++)
        {
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[i, j] > max)
                {
                    max = matriz[i, j];
                    filMax = i;
                    colMax = j;
                }
                if (matriz[i, j] < min)
                {
                    min = matriz[i, j];
                    filMin = i;
                    colMin = j;
                }
            }
        }

        // Resultados
        Console.WriteLine("\nRESULTADOS");
        Console.WriteLine($"  Valor MÁXIMO: {max}  →  Posición: fila {filMax}, columna {colMax}");
        Console.WriteLine($"  Valor MÍNIMO: {min}  →  Posición: fila {filMin}, columna {colMin}");

        Console.WriteLine("\nPresiona una tecla para salir...");
        Console.ReadKey();
    }
}
