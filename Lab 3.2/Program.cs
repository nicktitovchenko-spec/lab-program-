namespace Lab_3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введіть оператор");

            char o = Console.ReadKey().KeyChar;
            
            Console.WriteLine("Введіть перше число");

            int arg1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Введіть друге число");

            int arg2 = int.Parse(Console.ReadLine());
            if (o == '+')
            {
                Console.WriteLine(arg1 + arg2);
            } else if (o == '-')
            {
                Console.WriteLine(arg1 - arg2);
            }
            else if (o == '*')
            {
                Console.WriteLine(arg1 * arg2);
            }
            else if (o == '/')
            {
                Console.WriteLine(arg1 *1.0/ arg2);
            }
            else if (o == '%')
            {
                Console.WriteLine(arg1 % arg2);
            }


            Console.WriteLine(o);
        }
    }
}
