namespace DelegateUsage
{
    delegate void GreetingDelegate(string name);

    internal class Program
    {
        static void HairNewWorkmate(string name, GreetingDelegate greetingMethod)
        {
            Console.WriteLine("Record to database");
            Console.WriteLine("Input to the calendar");
            greetingMethod.Invoke(name);
        }

        static void SimpleGreeting(string name)
        {
            Console.WriteLine($"Hello, {name}");
        }

        static void VIPGreeting(string name)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Hello, {name}");
            Console.ResetColor();
        }

        static void WideGreeting(string name)
        {
            Console.WriteLine("Our Company happy to have you here!");
            SimpleGreeting(name);
        }


        static void Main(string[] args)
        {
            Console.WriteLine("Input your name:");
            string name = Console.ReadLine() ?? "NONAME";

            HairNewWorkmate(name, SimpleGreeting);
            HairNewWorkmate(name, VIPGreeting);
            HairNewWorkmate(name, WideGreeting);


            GreetingDelegate greetingDelegate = (name) =>
            {
                Console.WriteLine($"Hello, {name}");
                Console.WriteLine("Welcome to our company!");
                Console.WriteLine("Are you happy with your new role?");
            };

            HairNewWorkmate(name, (name) => Console.WriteLine($"Hi, {name}!"));


        }


    }
}
