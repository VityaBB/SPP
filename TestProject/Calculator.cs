using System;
using System.Threading.Tasks;

namespace TestProject
{
    public class Calculator
    {
        public int Add(int a, int b) => a + b;
        public int Subtract(int a, int b) => a - b;
        public int Multiply(int a, int b) => a * b;
        public double Divide(int a, int b)
        {
            if (b == 0) throw new DivideByZeroException();
            return (double)a / b;
        }
        public async Task<int> SlowAddAsync(int a, int b)
        {
            await Task.Delay(100);
            return a + b;
        }
    }
}