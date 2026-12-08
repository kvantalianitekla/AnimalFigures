namespace AnimalFigures.Figures
{
    public class Circle : Figure
    {
        public double Radius { get; set; }

        public Circle()
        {
            Name = "Circle";
            Radius = 5;
        }

        public override string GetVisual()
        {
            return "  ***\n *   *\n*     *\n *   *\n  ***";
        }
    }
}