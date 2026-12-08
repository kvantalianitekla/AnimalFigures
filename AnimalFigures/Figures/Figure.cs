using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace AnimalFigures.Figures
{
    [XmlInclude(typeof(Circle))]
    [XmlInclude(typeof(Rectangle))]
    [XmlInclude(typeof(Triangle))]
    [JsonDerivedType(typeof(Circle), "Circle")]
    [JsonDerivedType(typeof(Rectangle), "Rectangle")]
    [JsonDerivedType(typeof(Triangle), "Triangle")]
    public abstract class Figure
    {
        public string Name { get; set; }

        public Figure()
        {
            Name = "";
        }

        public abstract string GetVisual();
    }
}