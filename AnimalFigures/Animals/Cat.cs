namespace AnimalFigures.Animals
{
    public class Cat : Animal
    {
        public Cat()
        {
            Name = "Cat";
        }

        public override string MakeSound()
        {
            return "Meow!";
        }
    }
}