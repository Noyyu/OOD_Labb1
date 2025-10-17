namespace OOP_Labb_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle circle1 = new Circle(5);
            Circle circle2 = new Circle(6);

            Console.WriteLine("The area for one of the circles is " + circle1.GetArea().ToString("F2"));
            Console.WriteLine("The area of the other circlie is " + circle2.GetArea().ToString("F2"));
        }
    }
}
