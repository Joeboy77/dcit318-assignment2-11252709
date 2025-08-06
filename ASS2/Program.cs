using ASS2.AbstractClasses;
using ASS2.Inheritance;
using ASS2.Interfaces;

namespace ASS2 
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Demonstrating Inheritance and Method Overriding");

            Animal genericAnimal = new Animal();
            Dog myDog = new Dog();
            Cat myCat = new Cat();
            Console.Write("Generic Animal: ");
            genericAnimal.MakeSound();
            Console.Write("My Dog: ");
            myDog.MakeSound();
            Console.Write("My Cat: ");
            myCat.MakeSound();
            Console.WriteLine();

            Console.WriteLine("Demonstrating Abstract Classes and Methods");

            Circle myCircle = new Circle(5.0);
            Rectangle myRectangle = new Rectangle(4.0, 6.0);

            Console.WriteLine($"Area of Circle (radius 5): {myCircle.GetArea():F2}");
            Console.WriteLine($"Area of Rectangle (width 4, height 6): {myRectangle.GetArea():F2}");
            Console.WriteLine();

            Console.WriteLine("--- Demonstrating Interfaces ---");
            IMovable myCar = new Car(); 
            IMovable myBicycle = new Bicycle(); 
            

            Console.Write("Car: ");
            myCar.Move();
            Console.Write("Bicycle: ");
            myBicycle.Move();
            Console.WriteLine();

            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}