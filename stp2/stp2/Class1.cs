using System.ComponentModel;

public class Operations
{
    public static double SumMaxIndex(double[,] A)
    {
        if (A == null)
            throw new ArgumentNullException(nameof(A), "Массив не может быть null");

        int rows = A.GetLength(0);
        int cols = A.GetLength(1);

        if (rows == 0 || cols == 0)
            return 0;

        double sum = 0;
        int maxColumnIndex = cols - 1;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (i + j == maxColumnIndex)
                {
                    sum += A[i, j];
                }
            }
        }
        return sum;
    }

    public static void PrintArray(double[,] array)
    {
        if (array == null)
        {
            Console.WriteLine("Массив: null");
            return;
        }

        int rows = array.GetLength(0);
        int cols = array.GetLength(1);

        if (rows == 0 || cols == 0)
        {
            Console.WriteLine("Массив: пустой");
            return;
        }

        Console.WriteLine("Массив:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{array[i, j],8:F2}");
            }
            Console.WriteLine();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        double[,] array2x2 = { { 1.0, 2.0 }, { 3.0, 4.0 } };
        double result = Operations.SumMaxIndex(array2x2);
        Console.WriteLine("Массив 2x2:");
        Operations.PrintArray(array2x2);
        Console.WriteLine($"Результат: {result}");
    }
}
