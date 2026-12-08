using AnimalFigures.Animals;

namespace AnimalFigures.Services
{
    public class AnimalService
    {
        private readonly IOutputService _outputService;
        private readonly JsonFileService<Animal> _jsonService;
        private readonly XmlFileService<Animal> _xmlService;

        public AnimalService(
            IOutputService outputService,
            JsonFileService<Animal> jsonService,
            XmlFileService<Animal> xmlService)
        {
            _outputService = outputService;
            _jsonService = jsonService;
            _xmlService = xmlService;
        }

        public void DisplayAnimals(Animal[] animals)
        {
            foreach (var animal in animals)
            {
                _outputService.Write("Animal: " + animal.Name);
                _outputService.Write("Sound: " + animal.MakeSound());
            }
        }

        public void SaveAnimals(Animal[] animals, string format)
        {
            if (format == "json")
            {
                _jsonService.Save(animals, "animals.json");
            }
            else
            {
                _xmlService.Save(animals, "animals.xml");
            }
        }

        public Animal[] LoadAnimals(string format)
        {
            if (format == "json")
            {
                return _jsonService.Load("animals.json");
            }
            else
            {
                return _xmlService.Load("animals.xml");
            }
        }
    }
}