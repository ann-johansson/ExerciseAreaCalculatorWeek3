using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciseAreaCalculator
{
    public class Square : Shape
    {
        public override void CalculateArea() // Abstract method from shape
        {
            Console.WriteLine("\nHow long is the side of your square? Write in cm: ");
            double length = Convert.ToInt32(Console.ReadLine()); // input for the calculation
            Console.WriteLine("The area is: " + (length * length) + " cm\u00B2.");
        }
    }
}
