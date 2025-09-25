using System.ComponentModel;

public class Operations
{
    public static int[] PlusElem(int[] a, int[] b)
    {
        if (a == null || b == null)
            throw new ArgumentException("Массивы не пустые");
        if (a.Length != b.Length)
            throw new ArgumentException("Длина массивов не равна");
        //int[] c = new int[a.Length];
        var c = new System.Collections.Generic.List<int>();
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] % 2 == 0 && b[i] % 2 == 0)
            {
                //c[i] = a[i] + b[i];
                c.Add(a[i] + b[i]);
            }
        }
        return c.ToArray();
    }

    public static void ShiftLeft(double[] array, int shift)
    {
        if (array is null)
            throw new ArgumentNullException("Массив не пустой");
        if (array.Length == 0)
            return;
        shift = shift % array.Length;
        //if (shift < 0)
        //    shift = array.Length;

        double[] temp = new double[array.Length];
        Array.Copy(array, shift, temp, 0, array.Length - shift);
        Array.Copy(array, 0, temp, array.Length - shift, shift);
        Array.Copy(temp, array, array.Length);
    }

    public static int Find(int[] seq, int[] vec)
    {
        if (seq == null || vec == null)
            throw new ArgumentException("Массивы не пустые");
        bool isFound;

        for (int i = 0;
            i <= vec.Length - seq.Length; 
            i++)
        {
            isFound = true;
            for (int j = 0; 
                j <= seq.Length; 
                j++)
            {
                if (vec[i+j] != seq[j])
                {
                    isFound = false;
                    break;
                }
                if (j == seq.Length - 1) {
                    return i;
                }
            }
        }
        return -1;
    }
}
class Program
{   
    static void Main(string[] args)
    {
        int[] a = { 2, 3, 4, 5 };
        int[] b = { 6, 7, 8, 9 };

        int[] sumeven = Operations.PlusElem(a, b);
        Console.WriteLine("Суммы четных элементов: " + string.Join(", ", sumeven));

        double[] array = { 1.2, 2.4, 3.5, 4.0, 5.6 };
        Operations.ShiftLeft(array, 52);
        Console.WriteLine("Сдвинутый массив: " + string.Join ("; ", array));

        int[] seq = { 2, 1, 10};
        int[] vec = { 3, 2, 1, 10, 5, 4, 2, 1, 10 };
        int index = Operations.Find(seq, vec);
        Console.WriteLine("Первый индекс вхоождения: " + index);
    }
}