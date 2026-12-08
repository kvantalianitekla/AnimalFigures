namespace AnimalFigures.Services
{
    public class ConsoleOutputService : IOutputService
    {
        public void Write(string text)
        {
            Console.WriteLine(text);
        }
    }
}