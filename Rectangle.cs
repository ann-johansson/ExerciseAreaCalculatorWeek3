using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciseAreaCalculator
{
    public class Rectangle : Shape
    {
        public override void CalculateArea() // Abstract method from shape
        {
            Console.WriteLine("\nHow long is the first side of your rectangle? Write in cm: ");
            double side1 = Convert.ToInt32(Console.ReadLine()); // input for the calculation
            Console.WriteLine("How long is the second side: ");
            double side2 = Convert.ToInt32(Console.ReadLine()); // input for the calculation
            Console.WriteLine("The area is: " + (side1 * side2) + " cm\u00B2.");
        }
    }
}
