using AnimalFigures.Figures;

namespace AnimalFigures.Services
{
    public class FigureService
    {
        private readonly IOutputService _outputService;
        private readonly JsonFileService<Figure> _jsonService;
        private readonly XmlFileService<Figure> _xmlService;

        public FigureService(
            IOutputService outputService,
            JsonFileService<Figure> jsonService,
            XmlFileService<Figure> xmlService)
        {
            _outputService = outputService;
            _jsonService = jsonService;
            _xmlService = xmlService;
        }

        public void DisplayFigures(Figure[] figures)
        {
            foreach (var figure in figures)
            {
                _outputService.Write("Figure: " + figure.Name);
                _outputService.Write(figure.GetVisual());
            }
        }

        public void SaveFigures(Figure[] figures, string format)
        {
            if (format == "json")
            {
                _jsonService.Save(figures, "figures.json");
            }
            else
            {
                _xmlService.Save(figures, "figures.xml");
            }
        }

        public Figure[] LoadFigures(string format)
        {
            if (format == "json")
            {
                return _jsonService.Load("figures.json");
            }
            else
            {
                return _xmlService.Load("figures.xml");
            }
        }
    }
}