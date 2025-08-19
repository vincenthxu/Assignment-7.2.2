using System.Text;

namespace Assignment_7._2._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] words = { "hello", "avocado", "intelligent", "hEllo", "archAic", "google" };

            foreach (var item in words)
            {
                Console.WriteLine(ReverseVowels(item));
            }
        }

        static string ReverseVowels(string input)
        {
            Queue<char> queue = new Queue<char>();
            StringBuilder result = new();

            for (int i = input.Length - 1; i >= 0; i--)
            {
                if (IsVowel(input[i]))
                    queue.Enqueue(input[i]);
            }

            foreach (var item in input)
            {
                if (IsVowel(item))
                    result.Append(queue.Dequeue());
                else
                    result.Append(item);
            }

            return result.ToString();
        }

        static bool IsVowel(char c)
        {
            switch (c)
            {
                case 'a' or 'e' or 'i' or 'o' or 'u':
                case 'A' or 'E' or 'I' or 'O' or 'U':
                    return true;
                default:
                    return false;
            }
        }
    }
}
