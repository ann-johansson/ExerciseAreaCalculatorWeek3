namespace ExerciseAreaCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Let us calculate the area of some shapes!");

            Square mySquare = new Square(); //Calculating area of square
            mySquare.CalculateArea();

            Circle myCircle = new Circle(); // Calculating area of circle
            myCircle.CalculateArea();

            Rectangle myRectangle = new Rectangle(); //Calculating area of rectangle
            myRectangle.CalculateArea();

            Console.ReadLine(); // To make the program stay open until you click anything.
        }
    }
}
