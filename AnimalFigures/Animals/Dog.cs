namespace AnimalFigures.Animals
{
    public class Dog : Animal
    {
        public Dog()
        {
            Name = "Dog";
        }

        public override string MakeSound()
        {
            return "Woof!";
        }
    }
}