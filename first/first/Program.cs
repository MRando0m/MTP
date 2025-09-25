public class Operations
{
    public int Plus(int[] a, int[] b, int n)
    {
        int[] c = new int[n];
        for (int i = 0; i < n; i++)
        {
            c[i] = a[i] + b[i];
        }
        return c;
    }
}

class Program
{
    static void Main(string[] args)
    {
        int n = 5;
        int[] a, b = new int[n];
        for (int i = 0; i < n; i++)
        {
            a[i] = rnd.Next(1, 10);
            b[i] = rnd.Next(1, 10);
        }
        int[] sumeven = Operations.Plus(a, b, n);
        Console.WriteLine(Plus(a, b, n));
    }
}
