using System;
using System.Collections.Generic;
using System.Text;

namespace GenericExample
{
    internal static class CalculatorWithFractions
    {
            public static decimal Add(decimal a, decimal b) => a + b;

            public static decimal Sub(decimal a, decimal b) => a - b;

            public static decimal Mul(decimal a, decimal b) => a * b;
   
            public static decimal Div(decimal a, decimal b, out bool errorOccured)
            {
                if (b == 0)
                {
                    errorOccured = true;
                    return 0;
                }

                errorOccured = false;
                return a / b;
            }
    }
}
