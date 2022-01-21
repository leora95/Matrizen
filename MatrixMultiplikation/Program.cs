using System;

namespace MatrixMultiplikation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Multiplikation zweier Matrizen");
            Console.WriteLine("----------------------------");
            Console.WriteLine("----------------------------");
            //Eingabe Matrix 1
            Console.Write("Zeilenanzahl der ersten Matrix: ");
            int m1lines = int.Parse(Console.ReadLine());
            Console.Write("Spaltenanzahl der ersten Matrix: ");
            int m1columns = int.Parse(Console.ReadLine());
            double[,] matrix1 = CreateMatrix(m1lines, m1columns);
            //mit Werten füllen
            for (int i = 0; i < matrix1.GetLength(0); i++)
            {
                for (int j = 0; j < matrix1.GetLength(1); j++)
                {
                    Console.Write("Zeile {0},  Spalte {1} : ", i + 1, j + 1);
                    matrix1[i, j] = double.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("----------------------------");
            //Eingabe Matrix 2
            Console.Write("Zeilenanzahl der zweiten Matrix: ");
            int m2lines = int.Parse(Console.ReadLine());
            Console.Write("Spaltenanzahl der zweiten Matrix: ");
            int m2columns = int.Parse(Console.ReadLine());
            //Prüfen auf Gültigkeit der Dimensionen
            while (m1columns != m2lines || m1lines != m2columns)
            {
                Console.WriteLine("Die Spaltenanzahl in Matrix 1 ist ungleich der Zeilenanzahl in Matrix 2");
                Console.WriteLine("Daher ist die Multiplikation der Matrizen nicht möglich");
                Console.WriteLine("Bitte Matrix 2 erneut eingeben");
                Console.Write("Zeilenanzahl der zweiten Matrix: ");
                m2lines = int.Parse(Console.ReadLine());
                Console.Write("Spaltenanzahl der zweiten Matrix: ");
                m2columns = int.Parse(Console.ReadLine());
            }
            double[,] matrix2 = CreateMatrix(m2lines, m2columns);
            //mit Werten füllen
            for (int i = 0; i < matrix2.GetLength(0); i++)
            {
                for (int j = 0; j < matrix2.GetLength(1); j++)
                {
                    Console.Write("Zeile {0},  Spalte {1} : ", i + 1, j + 1);
                    matrix2[i, j] = double.Parse(Console.ReadLine());
                }
            }
            Console.WriteLine("----------------------------");
            //Ergebnis ausgeben
            double[,] result = MultiplyMatrixes(matrix1, matrix2);
            Console.WriteLine();
            Console.WriteLine("Erste Matrix: ");
            PrintMatrix(matrix1);
            Console.WriteLine();
            Console.WriteLine("Zweite Matrix: ");
            PrintMatrix(matrix2);
            Console.WriteLine();
            Console.WriteLine("Produkt: ");
            PrintMatrix(result);
            Console.WriteLine();
        }

        static double[,] CreateMatrix(int lines, int columns)
        {
            double[,] matrix = new double[lines, columns];
            return matrix;
        }

        static void PrintMatrix(double[,] m)
        {
            for (int i = 0; i < m.GetLength(0); i++)
            {
                for (int j = 0; j < m.GetLength(1); j++)
                {
                    Console.Write(m[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }

        static double[,] MultiplyMatrixes(double[,] m, double[,] n)
        {
            double[,] result = new double[m.GetLength(0), n.GetLength(1)];
            double temp = 0;
            if (m.GetLength(1) != n.GetLength(0))
                return result;
            else
            {
                for (int i = 0; i < m.GetLength(0); i++)
                {
                    for (int j = 0; j < n.GetLength(1); j++)
                    {
                        temp = 0;
                        for (int k = 0; k < m.GetLength(1); k++)
                        {
                            temp += m[i, k] * n[k, j];
                        }
                        result[i, j] = temp;
                    }
                }
                return result;
            }
        }
    }
}
