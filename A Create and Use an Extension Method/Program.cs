using System.Runtime.CompilerServices;

public class Program()
{
    static void Main()
    {
        Console.WriteLine("Enter a number");
        int number = int.Parse(Console.ReadLine());

        number.Even();

        
    }


}
public static class Extensions
{
    public static bool Even(this int number)
    {
        if (number % 2 == 0)
        {
            Console.WriteLine("Is even");
            return true;
        }
        Console.WriteLine("Is odd");
        return false;
        
    }

    
}