using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace ExerciseAreaCalculator
{
    public abstract class Shape
    {
        public const double pi = 3.14159; // pi, for use when needed
        public abstract void CalculateArea(); // Method to calculate diffrent shapes
    }
}
