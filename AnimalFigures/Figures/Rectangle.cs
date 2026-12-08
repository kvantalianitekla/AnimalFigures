namespace AnimalFigures.Figures
{
    public class Rectangle : Figure
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle()
        {
            Name = "Rectangle";
            Width = 6;
            Height = 3;
        }

        public override string GetVisual()
        {
            return "******\n*    *\n******";
        }
    }
}