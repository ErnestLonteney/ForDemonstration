using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace CatOperators
{
    internal class Cat 
    {
        public string Name { get; set; }

        public int Age { get; set; }

        public string Color { get; set; }

        public string Breed { get; set; }

        public Cat()
        {
            
        }

        public Cat(string name, int age, string color, string breed)
        {
            Name = name;
            Age = age;
            Color = color;
            Breed = breed;
        }

        public static Cat Add(Cat cat1, Cat cat2)
        {
            var newCat = new Cat();

            newCat.Age = cat1.Age + cat2.Age;
            newCat.Color = $"{cat1.Color} and {cat2.Color}";
            newCat.Breed = $"{cat1.Breed} and {cat2.Breed}";

            return newCat;
        }

        public static Cat operator +(Cat cat1, Cat cat2)
        {             
            return Cat.Add(cat1, cat2);
        }

        public static Cat operator ++(Cat cat)
        { 
            cat.Age++;

            return cat;
        }

        public static Cat operator --(Cat cat)
        {
            cat.Age--;

            return cat;
        }
    }
}
