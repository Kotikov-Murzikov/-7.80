
using System;
class Program
{
    static void Main()
    {
        /*Console.Write("Skolko uchenikov: ");
        int n = int.Parse(Console.ReadLine());

        int h5 = 0, h4 = 0, h3 = 0, h2 = 0;*/

        for (int i = 1; i <= 20; i++)
        {
            Console.Write($"igra {i}: ");
            int a = int.Parse(Console.ReadLine());
            int b = int.Parse(Console.ReadLine());



            if (a > b)
                Console.WriteLine($"igra {i}: pobeda");
            else if (a < b)
                Console.WriteLine($"igra {i}: proigrish");
            else
                Console.WriteLine($"igra {i}: nichia");

        }



    }
}