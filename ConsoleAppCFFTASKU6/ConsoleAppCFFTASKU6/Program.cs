using System.Threading.Channels;

namespace ConsoleAppCFFTASKU6
{
    public class Program
    {
        public delegate bool NumberFilter(int n);
        public delegate int Compare(int n1, int n2);
        public delegate void Logger(string text);
        static void Main(string[] args)
        {

            //int[] numbers = { 1, 2, 3, 4, 5, 6, 7 };
            //NumberFilter even = x => x % 2 == 0;
            //NumberFilter odd = x => x % 2 == 1;
            //NumberFilter positivenum = x => x > 0;
            //NumberFilter negativenum = x => x < 0;
            //Console.WriteLine("Even Numbers: " + string.Join(", ", ApplyFilter(numbers, even)));
            //Console.WriteLine("Odd Numbers: " + string.Join(", ", ApplyFilter(numbers, odd)));
            //Console.WriteLine("Positive Numbers: " + string.Join(", ", ApplyFilter(numbers, positivenum)));
            //Console.WriteLine("Negative Numbers: " + string.Join(", ", ApplyFilter(numbers, negativenum)));
            //int[] numbers1 = { 3, -1, 4, 1, 5, -9, 2, 6 };

            //// Custom sort using ascending order
            //CustomSort(numbers1, Ascending);
            //Console.WriteLine("Ascending Order: " + string.Join(", ", numbers1));

            //// Custom sort using descending order
            //CustomSort(numbers1, Descending);
            //Console.WriteLine("Descending Order: " + string.Join(", ", numbers1));

            //// Custom sort with odd numbers first
            //CustomSort(numbers1, OddFirst);
            //Console.WriteLine("Odd First: " + string.Join(", ", numbers1));

            //// Custom sort by absolute value
            //CustomSort(numbers1, AbsoluteValue);
            //Console.WriteLine("Sorted by Absolute Value: " + string.Join(", ", numbers1));

            LogMessage("Salam Dünya", ConsoleLogger);
            LogMessage("Salam Dünya", TimeLogger);
            LogMessage("Salam Dünya", UppercaseLogger);
            LogMessage("Salam Dünya", FileLogger);

        }
        public static List<int> ApplyFilter(int[] numbers, NumberFilter filter)
        {
            var result = new List<int>();
            foreach (var number in numbers)
            {
                if (filter(number))
                {
                    result.Add(number);
                }
            }
            return result;
        }
        public static void CustomSort(int[] arr,Compare compare)
        {
            Array.Sort(arr,new Comparison<int>((n1,n2) => compare(n1,n2)));
        }
        public static int Ascending(int a,int b)
        {
            return a.CompareTo(b);
        }
        public static int Descending(int a, int b)
        {
            return b.CompareTo(a);  
        }
        public static int OddFirst(int a, int b)
        {
            if (a % 2 != 0 && b % 2 == 0) return -1;  
            if (a % 2 == 0 && b % 2 != 0) return 1;   
            return a.CompareTo(b);  
        }
        public static int AbsoluteValue(int a, int b)
        {
            return Math.Abs(a).CompareTo(Math.Abs(b));  
        }
        public static void LogMessage(string text, Logger logger)
        {
            logger(text);
        }
        public static void ConsoleLogger(string text)
        {
            Console.WriteLine(text);
        }
        public static void TimeLogger(string text)
        {
            Console.WriteLine($"[{DateTime.Now}] {text}");
        }
        public static void UppercaseLogger(string text)
        {
            Console.WriteLine(text.ToUpper());
        }
        public static void FileLogger(string text)
        {
            Console.WriteLine($"File yazıldı: {text}");
        }
    }
}
