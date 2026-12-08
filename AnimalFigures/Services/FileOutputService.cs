namespace AnimalFigures.Services
{
    public class FileOutputService : IOutputService
    {
        public void Write(string text)
        {
            File.AppendAllText("output.txt", text + Environment.NewLine);
        }
    }
}