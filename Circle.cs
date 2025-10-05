using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciseAreaCalculator
{
    public class Circle : Shape
    {
        public override void CalculateArea() // Abstract method from shape
        {
            Console.WriteLine("\nHow long is the radius of your circle? Write in cm: ");
            double length = Convert.ToInt32(Console.ReadLine()); // input for the calculation
            Console.WriteLine("The area is: " + (pi * (length * length)) + " cm\u00B2.");
        }
    }
}
