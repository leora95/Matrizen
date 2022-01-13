using System;

namespace MatrixMultiplikation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Multiplikation zweier Matrizen");
            Console.WriteLine("----------------------------");
            //Eingabe Dimensionen
            double[,] matrix1 = CreateMatrix(3, 3);
            double[,] matrix2 = CreateMatrix(3, 3);
            //Eingabe der Matrizen
            //Überprüfen auf Gültigkeit (nur dann,  wenn Spaltenanzahl der 1. Matrix gleich Zeilenanzahl der 2. Matrix)
            double[,] result = MultiplyMatrixes(matrix1, matrix2);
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
                //Console.WriteLine("{0,3}  {1,3}", m[0, i], m[0, i]);
                for (int j = 0; j < m.GetLength(1); j++)
                    Console.WriteLine("{0,3}", m[i, j]);
        }

        //static bool IsQuadratical(double[,] m)
        //{
        //    if (m.GetLength(0) == m.GetLength(1))
        //        return true;
        //    else
        //        return false;
        //}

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
