using System;

namespace WeAreCars.Models
{
    public class Customer
    {
        public string FirstName { get; }
        public string Surname { get; }
        public string Address { get; }
        public int Age { get; }
        public bool HasValidLicense { get; }

        public Customer(string firstName, string surname, string address, int age, bool hasValidLicense)
        {
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            Surname = surname ?? throw new ArgumentNullException(nameof(surname));
            Address = address ?? throw new ArgumentNullException(nameof(address));
            Age = age >= 18 ? age : throw new ArgumentException("Customer must be at least 18 years old", nameof(age));
            HasValidLicense = hasValidLicense;
        }

        public override string ToString() => $"{FirstName} {Surname}";

        public void Deconstruct(out string fullName, out int age, out bool hasValidLicense)
        {
            fullName = $"{FirstName} {Surname}";
            age = Age;
            hasValidLicense = HasValidLicense;
        }
    }
}