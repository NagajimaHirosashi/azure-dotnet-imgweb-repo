using System;

namespace Web
{
    /// <summary>
    /// Simple calculator with integer addition only.
    /// </summary>
    public class Calculator
    {
        public Calculator() { }

        /// <summary>
        /// Adds two integers.
        /// </summary>
        public int Add(int a, int b) => a + b;

        // Subtract two integers.
        public int Subtract(int a, int b) => a - b;

        // Multiply two integers.
        public int Multiply(int a, int b) => a * b;

        // Divide two integers.
        public int Divide(int a, int b)
        {
            if (b == 0) throw new DivideByZeroException();
            return a / b;
        }
    }
}
