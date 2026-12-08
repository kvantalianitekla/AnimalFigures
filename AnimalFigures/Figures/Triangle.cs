namespace AnimalFigures.Figures
{
    public class Triangle : Figure
    {
        public double Side { get; set; }

        public Triangle()
        {
            Name = "Triangle";
            Side = 5;
        }

        public override string GetVisual()
        {
            return "  *\n ***\n*****";
        }
    }
}
