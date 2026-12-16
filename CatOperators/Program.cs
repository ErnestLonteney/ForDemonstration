namespace CatOperators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cat cat1 = new Cat("Whiskers", 3, "Gray", "Siamese");
            Cat cat2 = new Cat("Mittens", 5, "Black", "Persian");

            Cat cat3 = cat1 + cat2; // Using the overloaded + operator

            Cat cat4 = Cat.Add(cat1, cat2);

            Console.WriteLine(cat1.Age);
            Console.WriteLine(cat2.Age);
            Console.WriteLine(cat3.Age);
            Console.WriteLine(cat4.Age);

            cat3++;


            Console.WriteLine(cat3.Age );
        }
    }
}
