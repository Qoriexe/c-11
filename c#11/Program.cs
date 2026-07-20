using System;

namespace c_11
{
    interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    class Array : IOutput2
    {
        private int[] numbers;

        public Array(int[] numbers)
        {
            this.numbers = numbers;
        }

        public void ShowEven()
        {
            Console.WriteLine("Even numbers:");

            foreach (int number in numbers)
            {
                if (number % 2 == 0)
                    Console.Write(number + " ");
            }

            Console.WriteLine();
        }

        public void ShowOdd()
        {
            Console.WriteLine("Odd numbers:");

            foreach (int number in numbers)
            {
                if (number % 2 != 0)
                    Console.Write(number + " ");
            }

            Console.WriteLine();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 5, 10, 7, 14, 3, 8, 21, 16 };

            Array array = new Array(nums);

            array.ShowEven();
            array.ShowOdd();
        }
    }
}
