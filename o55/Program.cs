internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine(Sum(10));
    }

    static int Sum(int number)
    {
        if (number == 1)
        {
            return number; 
        }

        return number + Sum(number - 1);
    }
}