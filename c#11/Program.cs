using System;

namespace c_11
{
    
    interface IOutput2
    {
        void ShowEven();
        void ShowOdd();
    }

    
    interface ICalc2
    {
        int CountDistinct();
        int EqualToValue(int valueToCompare);
    }

    
    class Array : IOutput2, ICalc2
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
                {
                    Console.Write(number + " ");
                }
            }

            Console.WriteLine();
        }

        public void ShowOdd()
        {
            Console.WriteLine("Odd numbers:");

            foreach (int number in numbers)
            {
                if (number % 2 != 0)
                {
                    Console.Write(number + " ");
                }
            }

            Console.WriteLine();
        }

        
        public int CountDistinct()
        {
            int count = 0;

            for (int i = 0; i < numbers.Length; i++)
            {
                bool duplicate = false;

                for (int j = 0; j < i; j++)
                {
                    if (numbers[i] == numbers[j])
                    {
                        duplicate = true;
                        break;
                    }
                }

                if (!duplicate)
                {
                    count++;
                }
            }

            return count;
        }

        public int EqualToValue(int valueToCompare)
        {
            int count = 0;

            foreach (int number in numbers)
            {
                if (number == valueToCompare)
                {
                    count++;
                }
            }

            return count;
        }
    }

    
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 5, 10, 7, 10, 3, 8, 5, 16 };

            Array array = new Array(nums);

            
            array.ShowEven();
            array.ShowOdd();

            Console.WriteLine();

            
            Console.WriteLine("Unique values: " + array.CountDistinct());
            Console.WriteLine("Number of 10s: " + array.EqualToValue(10));
            Console.WriteLine("Number of 5s: " + array.EqualToValue(5));
        }
    }
}