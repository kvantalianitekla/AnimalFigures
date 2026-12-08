using AnimalFigures.Animals;
using AnimalFigures.Figures;
using AnimalFigures.Services;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

services.AddSingleton<IOutputService, ConsoleOutputService>();

services.AddSingleton<JsonFileService<Animal>>();
services.AddSingleton<XmlFileService<Animal>>();

services.AddSingleton<JsonFileService<Figure>>();
services.AddSingleton<XmlFileService<Figure>>();

services.AddSingleton<AnimalService>();
services.AddSingleton<FigureService>();

var serviceProvider = services.BuildServiceProvider();

var animalService = serviceProvider.GetRequiredService<AnimalService>();
var figureService = serviceProvider.GetRequiredService<FigureService>();

Animal[] animals =
{
    new Dog(),
    new Cat(),
    new Cow()
};

Figure[] figures =
{
    new Circle(),
    new Rectangle(),
    new Triangle()
};

Console.WriteLine("ANIMALS");

animalService.DisplayAnimals(animals);

animalService.SaveAnimals(animals, "json");
animalService.SaveAnimals(animals, "xml");

Console.WriteLine("\nANIMALS LOADED FROM JSON");

Animal[] loadedAnimals = animalService.LoadAnimals("json");
animalService.DisplayAnimals(loadedAnimals);

Console.WriteLine("\nFIGURES");

figureService.DisplayFigures(figures);

figureService.SaveFigures(figures, "json");
figureService.SaveFigures(figures, "xml");

Console.WriteLine("\nFIGURES LOADED FROM XML");

Figure[] loadedFigures = figureService.LoadFigures("xml");
figureService.DisplayFigures(loadedFigures);

