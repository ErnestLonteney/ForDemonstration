namespace WhereImplementation
{
    internal class Program
    {
        delegate bool FilterDelegate(int number);

        static int[] Filter(int[] source, FilterDelegate filter)
        {
            List<int> result = new List<int>();

            foreach (var item in source)
            {
                if (filter.Invoke(item))
                {
                    result.Add(item);
                }
            }
            return result.ToArray();
        }

        static void Main(string[] args)
        {
            int[] numbers = { -50, -1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            int[] filteredNumbers = Filter(numbers, x => x > 0);
            int[] filteredNumbers2 = Filter(numbers, x => x % 2 == 0);

            foreach (var number in filteredNumbers2)
            {
                Console.WriteLine(number);
            }
        }
    }
}
