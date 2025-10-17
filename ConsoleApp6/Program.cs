using System;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task1
            //FactorialofArr(1, 2, 3, 4, 5); 
            #endregion

            #region Task2
            //int[] arr = { 1, 2, 3, -4, 8, 9 };
            //PrintMinNumInArray(arr);
            #endregion

            #region Task3
            //MinCountOfLetter("Salaaam"); 
            #endregion

            #region Task4
            //FindPrimeOrCompositeNumber(15); 
            #endregion

            #region Task5
            //PolindromeNum(10, 50); 
            #endregion

            #region Task6
            //MostRepeatedChar("Hello Fatimaaa"); 
            #endregion

            #region Task7
            //FindTypeOfTriangle(4, 4, 5);  
            #endregion

            #region Task8
            //MidLetter("processing"); 
            #endregion

            #region Task9
            //SumOfPrimeDigits(977); 
            #endregion

            #region Task10
            //GreaterNum(101); 
            #endregion

            #region Task11
            //IncreasingOrder(4553); 
            #endregion

            #region Task12
            //SameDigitInNum(333333); 
            #endregion

        }


        public static void FactorialofArr(params int[] arr) //Task1
        {
            int factorial = 1;
            foreach (int num in arr)
            {
                factorial = 1;
                for (int i = num; i != 0; i--)
                {
                    factorial *= i;
                }
                Console.WriteLine(factorial);
            }
        }
        public static void PrintMinNumInArray(params int[] arr) //Task2
        {
            int minNum = arr[0];
            foreach (int num in arr)
            {
                if (num < minNum)
                {
                    minNum = num;
                }

            }
            int[] newArr = new int[arr.Length - 1];
            int index = 0;
            foreach (int num in arr)
            {
                if (num != minNum)
                {
                    newArr[index] = num;
                    index++;
                }
            }
            foreach (int num in newArr)
            {
                Console.WriteLine(num); 
            }

        }
        public static void MinCountOfLetter(string word) //Task3 
        {
            bool found = false;
            for (int i = 0; i < word.Length; i++)
            {
                char current = word[i];
                int count = 0;

                for (int j = 0; j < word.Length; j++)
                {
                    if (word[j] == current)
                    {
                        count++;
                    }
                }

                if (count == 1)
                {
                    Console.WriteLine(current);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Tək keçən simvol yoxdur.");
            }

        }
        public static void FindPrimeOrCompositeNumber(int number) //Task4
        {
            bool isPrime = true;
            if (number < 2)
            {
                Console.WriteLine("This number is neither prime nor composite.");
                return;
            }
            for (int i = 2; i <= number / 2; i++)
            {
                if (number % i == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            if (isPrime) Console.WriteLine("This number is prime.");
            else Console.WriteLine("This number is composite.");
        }
        public static void PolindromeNum(int n, int m)  //Task5
        {

            for (int i = n; i <= m; i++)
            {
                int reversedNum = 0;
                int originalNum = i;
                while (originalNum != 0)
                {
                    int digit = originalNum % 10;
                    reversedNum = reversedNum * 10 + digit;
                    originalNum /= 10;
                }
                if (reversedNum == i) Console.WriteLine(i);

            }

        }
        public static void MostRepeatedChar(string word) //Task6
        {
            char mostRepeatedChar = ' ';
            int maxCount = 0;

            foreach (char c in word)
            {
                int count = 0;
                foreach (char ch in word)
                {
                    if (ch == c)
                    {
                        count++;
                    }
                }
                if (count > maxCount)
                {
                    maxCount = count;
                    mostRepeatedChar = c;
                }

            }

            Console.WriteLine("Most repeated char: '" + mostRepeatedChar + "'");
            Console.WriteLine("Repeated Count: " + maxCount);
        }
        public static void FindTypeOfTriangle(int a, int b, int c) //Task7
        {
            if (a + b > c && a + c > b && b + c > a)
            {
                if (a * a + b * b == c * c || a * a + c * c == b * b || b * b + c * c == a * a)
                {
                    Console.WriteLine("Right triangle");
                }
                else if (a == b || b == c || a == c)
                {
                    Console.WriteLine("Isosceles triangle");
                }
                else if (a == b && b == c)
                {
                    Console.WriteLine("Equilateral triangle");
                }
                else
                {
                    Console.WriteLine("Scalene triangle");
                }
            }
            else
            {
                Console.WriteLine("Not a triangle");
            }
        }
        public static void MidLetter(string word) //Task8
        {
            int midlen = word.Length / 2;
            if (word.Length % 2 == 0) Console.WriteLine(word[midlen - 1].ToString() + word[midlen].ToString());
            else Console.WriteLine(word[midlen]);
        }
        public static void SumOfPrimeDigits(int number) //Task9
        {
            int sum = 0;
            int[] PrimeDigits = { 2, 3, 5, 7 };
            foreach (char digit in number.ToString())
            {
                for (int i = 0; i < PrimeDigits.Length; i++)
                {
                    if (digit.ToString() == PrimeDigits[i].ToString()) sum += PrimeDigits[i];
                }
            }
            Console.WriteLine(sum);
        }
        public static void GreaterNum(int number) //Task10
        {
           if (number >= 100 && number < 1000)
                {
                    int firstDigit = number / 100;
                    int secondDigit = (number / 10) % 10;
                    int thirdDigit = number % 10;

                  
                    int newNum1 = firstDigit * 100 + secondDigit * 10 + thirdDigit;
                    int newNum2 = firstDigit * 100 + thirdDigit * 10 + secondDigit;
                    int newNum3 = secondDigit * 100 + firstDigit * 10 + thirdDigit;
                    int newNum4 = secondDigit * 100 + thirdDigit * 10 + firstDigit;
                    int newNum5 = thirdDigit * 100 + firstDigit * 10 + secondDigit;
                    int newNum6 = thirdDigit * 100 + secondDigit * 10 + firstDigit;

                    int max = newNum1;
                    if (newNum2 > max) max = newNum2;
                    if (newNum3 > max) max = newNum3;
                    if (newNum4 > max) max = newNum4;
                    if (newNum5 > max) max = newNum5;
                    if (newNum6 > max) max = newNum6;

                    Console.WriteLine(max);
                }
                else Console.WriteLine("The number is not a three - digit number");
        }
        public static void IncreasingOrder(int number) //Task11
        {
            string numberStr = number.ToString();

            if (numberStr.Length < 2)
            {
                Console.WriteLine("This order is not increasing");
                return;
            }

            bool isIncreasing = true;
            for (int i = 1; i < numberStr.Length; i++)
            {
                if (numberStr[i] <= numberStr[i - 1])
                {
                    isIncreasing = false;
                    break;
                }
            }

            if (isIncreasing) Console.WriteLine("This order is increasing");
            else Console.WriteLine("This order is not increasing");
        }
        public static void SameDigitInNum(int number) //Task12
        {
            int lastDigit = number % 10;
            bool samenums = true;

            while (number > 0)
            {
                int currentDigit = number % 10;
                if (currentDigit != lastDigit)
                {
                    samenums = false;
                    break;
                }
                number /= 10;
            }

            if (samenums)
                Console.WriteLine("Bütün reqemleri eynidir");
            else
                Console.WriteLine("Bütün reqemleri eyni deyil");
        }
    }

}
