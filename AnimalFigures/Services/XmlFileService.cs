using System.Xml.Serialization;

namespace AnimalFigures.Services
{
    public class XmlFileService<T>
    {
        public void Save(T[] items, string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T[]));

            using (FileStream file = File.Create(fileName))
            {
                serializer.Serialize(file, items);
            }
        }

        public T[] Load(string fileName)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T[]));

            using (FileStream file = File.OpenRead(fileName))
            {
                return (T[])serializer.Deserialize(file)!;
            }
        }
    }
}
