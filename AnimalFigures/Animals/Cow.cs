namespace AnimalFigures.Animals
{
    public class Cow : Animal
    {
        public Cow()
        {
            Name = "Cow";
        }

        public override string MakeSound()
        {
            return "Moo!";
        }
    }
}