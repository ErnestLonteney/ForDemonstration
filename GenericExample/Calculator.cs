using System;
using System.Collections.Generic;
using System.Text;

namespace GenericExample
{
    internal static class Calculator<X> 
    {
        public static int Add(X a, X b)
        {
            switch (a)
            {
                case Int32:
                {
                   int res = (int)((object)a) + (int)b; 
                }
                break;
            }
        }

        public static int Sub(int a, int b) => a - b;

        public static int Mul(int a, int b) => a * b;

        public static int Div(int a, int b, out bool errorOccured)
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
