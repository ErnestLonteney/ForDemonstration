namespace MWCloneExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var person1 = new Person
            {
                FirstName = "John",
                LastName = "Doe",
                Id = 1
            };

            var address1 = new Address
            {
                City = "New York",
                Street = "5th Avenue",
                Number = "123"
            };

            person1.Address = address1;

            var person2 = person1.Clone();


            Console.WriteLine(person1);
            Console.WriteLine(person2);

            person2.FirstName = "Jane";
            person2.Address.City = "Los Angeles";

            Console.WriteLine(person1);
            Console.WriteLine(person2);

            Console.WriteLine(person1.Address.City);


            Console.WriteLine(person1.Equals(person2));
        }
    }
}
