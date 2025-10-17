
namespace ConsoleApp6_task1_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //PrintHello();

            //PrintNameAndSurname("John", "Doe");

            //int result = SumTwoElements(5, 10);
            //Console.WriteLine($"Sum: {result}");

            //Console.WriteLine(SumThreeElements(4,6,7));

            //bool isAGreater = CompareTwoNumbers(5.5, 3);
            //Console.WriteLine(isAGreater);

            // int[] arr = { 1, 2, 3, 4, 5 };
            // Console.WriteLine(SumOfArrayElements(new int[] { 1, 2, 3, 4, 5 }));

            //Console.WriteLine(RemoveSpaceFromString("    Hello  Fatima"));

            //var result = AddElementToArray(new int[] { 33, 44 }, 55);

            //PrintArrayElements("salam", "fatima", "bye");

            //Sum(3);

            //int[] numbers = { 22, 33 };
            //ChangeArr(numbers);

            //int num;
            //ChangeNum(out num);
            //Console.WriteLine(num);

        }

        

        public static void PrintHello()
        {
            Console.WriteLine("Heloo...");  
        }

        public static void PrintNameAndSurname(string name, string surname)
        {
            Console.WriteLine($"Name: {name}, Surname: {surname}");
        }
         public static int SumTwoElements(int a, int b)
        {
            return a + b;
        }

        public static int SumThreeElements(int a, int b, int c)
        {
            //return a + b + c;
            return SumTwoElements(a,b) + c;
        }

        public static bool CompareTwoNumbers(double a, double b)
        {
            return a > b;
        }

        public static int SumOfArrayElements(int[] arr)
        {
            int sum = 0;
            foreach (var number in arr)
                sum += number;
            
            return sum;
        }

        public static string RemoveSpaceFromString(string word)
        {
            string newWord = string.Empty;
            foreach (var letter in word)
                if (letter != ' ')
                 newWord += letter;

            return newWord;
        }

        public static int[] AddElementToArray(int[] array, int num)
        {
            int[] newArray = new int[array.Length + 1];
            for(int i = 0; i < array.Length; i++)
                newArray[i] = array[i];
            newArray[newArray.Length - 1] = num;

            return newArray;
        }

        public static void PrintArrayElements(params string[] names)
        {
            foreach(var name in names)
                Console.WriteLine(name);
        }

        public static int Sum(int a, int b = 77)
        {
            return a + b;
        }

        public static void ChangeArr(int[] numbers)
        {
            numbers[0] = 100;
            Console.WriteLine(numbers[0]);
        }

        public static void ChangeNum(out int n)
        {
            n = 100;
            Console.WriteLine(n);
        }


    }
}
