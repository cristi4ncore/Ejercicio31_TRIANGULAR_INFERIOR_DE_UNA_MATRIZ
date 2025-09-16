using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese orden de la matriz: ");
        int n = int.Parse(Console.ReadLine());

        int[,] matriz = new int[n, n];

        // Llenar la matriz con la fórmula
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matriz[i, j] = i + j;
            }
        }

        //Console.WriteLine("\nMatriz completa:\n");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matriz[i, j] + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine();
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                if (j <= i)
                    Console.Write(matriz[i, j] + "\t");
                else
                    Console.Write("\t");
            }
            Console.WriteLine();
        }
    }
}
