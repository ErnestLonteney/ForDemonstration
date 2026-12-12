using System;
using System.Collections.Generic;
using System.Text;

namespace MWCloneExample
{
    internal class Person
    {
        public int Id { get; set; }

        public required string FirstName { get; set; }

        public string? LastName { get; set; }

        public Address? Address { get; set; }


        public override string ToString()
        {
            return $"Person: {FirstName} {LastName}";
        }

        public override bool Equals(object? obj)
        {
            if (obj is Person other)
            {
                return Id == other.Id;
            }

            return false;
        }

        public override int GetHashCode()
        {
            return Id;
        }

        // Deep copy of the current instance
        public Person Clone()
        {
            var clonedPerson = MemberwiseClone() as Person; // Shellow copy of the current instance
            clonedPerson.Address = new Address
            {
                City = this.Address?.City,
                Street = this.Address?.Street,
                Number = this.Address?.Number
            };

            return clonedPerson;
        }
    }
}
