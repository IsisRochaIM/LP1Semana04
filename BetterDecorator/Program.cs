using System;

namespace BetterDecorator
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine(Decor("Good Morning", '*', 4));
            Console.WriteLine(Decor("Good Evening", '.',8));
            Console.WriteLine(Decor());
        }
        private static string Decor(string s, char dec, int i)
        {
           string ret ="";
           for(int j = 0; j <= i;j++)
            {
                ret += dec;
            }
            ret += $" {s} ";
            for(int j = 0; j <= i;j++)
            {
                ret += dec;
            }
            return ret;
        }
        private static string Decor()
        {
            return Decor("User did not specify args!", '=', 3);
        }
    }
}
