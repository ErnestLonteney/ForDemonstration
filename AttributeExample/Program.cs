using System.Reflection;

namespace AttributeExample
{
    delegate void MyDel(int n);
    internal class Program
    {
        static byte CalculateDiscauntSize(Product product)
        {
            Type methadataOfProduct = product.GetType();
            IEnumerable<DiscauntAttribute> attributes = methadataOfProduct.GetCustomAttributes<DiscauntAttribute>();

            if (!attributes.Any())
                return 0;

            bool isAddable = attributes.First()?.IsAddable ?? false;
            return isAddable ?  (byte)attributes.Sum(atrr => atrr.Value) : attributes.Max(atrr => atrr.Value);
        }

        static decimal CalculateSum(Product[] products, bool hasDiscountAccepted)
        {
            decimal sum = 0;

            foreach (Product p in products)
            {
                if (hasDiscountAccepted)
                {
                    var discountSize = CalculateDiscauntSize(p);
                    sum += p.Price - (p.Price * discountSize / 100);
                }
                else
                {
                    sum += p.Price;
                }
            }

            return sum;
        }

        static void Main()
        {

            var product1 = new EssencialProduct
            {
                Id = 1,
                ExpirationDate = DateTime.Now.AddDays(30),
                Name = "Appels",
                Price = 15.67m
            };

            var product2 = new HardwereProduct
            {
                Id = 2,
                IsHiFi = true,
                Name = "Soundbar 5.1",
                Price = 456.67m
            };

            var prouct3 = new SubscriptionProduct
            {
                Duration = 30,
                Id = 3,
                Name = "SvitTv Ligth",
                Price = 2.5m
            };


            Product[] basket = [product1, product2, prouct3];

            var sum = CalculateSum(basket, hasDiscountAccepted: true);

            Console.WriteLine($"Sum {sum}");
        }
    }
}
