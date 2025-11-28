namespace MethodsFindMaxNumber
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BiggestElement();
        }

        static void BiggestElement()
        {
            int[] numbers = {-123, -12, 0, 1, 23, 234, 3456, 4324, 3, 234234, 1000 };
            int maxValue = numbers.Max();
            Console.WriteLine("The biggest number is: " + maxValue);

            int[] sortDescending = numbers.OrderByDescending(n => n).ToArray();
            foreach (int number in sortDescending)
            {
                Console.WriteLine(number);
            }

        }
    }
}
