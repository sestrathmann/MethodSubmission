using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodSubmission
{
    internal class MathClass
    {
        //Create a class. In that class, create a method that takes two integers as parameters. Make one of them optional. Have the method do a math operation and return an integer result.
        public int AddNumbers(int a, int b = 0)
        {
            return a + b;
        }
    }
}
