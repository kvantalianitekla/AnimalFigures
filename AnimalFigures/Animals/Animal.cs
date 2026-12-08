using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace AnimalFigures.Animals
{
    [XmlInclude(typeof(Dog))]
    [XmlInclude(typeof(Cat))]
    [XmlInclude(typeof(Cow))]
    [JsonDerivedType(typeof(Dog), "Dog")]
    [JsonDerivedType(typeof(Cat), "Cat")]
    [JsonDerivedType(typeof(Cow), "Cow")]
    public abstract class Animal
    {
        public string Name { get; set; }

        public Animal()
        {
            Name = "";
        }

        public abstract string MakeSound();
    }
}