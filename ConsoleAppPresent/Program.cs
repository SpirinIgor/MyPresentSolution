using ClassLibraryPresent;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");

        Console.WriteLine("Сумма = " + Calculate.Add(10, 15));
        Console.ReadKey();
    }
}