namespace GenericExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 10, b = 29;

            var res = Calculator<int>.Add(a, b);

            decimal s = 23.0m, l = 45.0m;

            var res2 = Calculator<decimal>.Add(s, l);

            long w = 23, u = 45;

            var res3 = Calculator<string>.Add("w", "u");


            Console.WriteLine(res);

        }
    }
}
