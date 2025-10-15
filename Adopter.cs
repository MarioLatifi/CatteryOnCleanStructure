using Domain.Model.ValueObject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace cattery
{
    public class Adopter
    {
        public Adopter() { }
        public Adopter(string name, string surname, Address homeAddress, PhoneNumber celNumber) 
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("name cannot be null or empty", nameof(name));
            }
            if (string.IsNullOrWhiteSpace(surname))
            {
                throw new ArgumentException("surname cannot be null or empty", nameof(surname));
            }
            
            Name = name;
            Surname = surname;
            HomeAddress = homeAddress;
            CelNumber = celNumber;
        }
        [JsonInclude]//sennó con i private set non va il json deserializer
        public string Name { get; private set; }
        [JsonInclude]
        public string Surname { get; private set; }
        [JsonInclude]
        public Address HomeAddress { get; private set; }
        [JsonInclude]
        public PhoneNumber CelNumber { get; private set; }
    }
}
