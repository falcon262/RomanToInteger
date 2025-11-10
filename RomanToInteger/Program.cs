namespace RomanToInteger
{
    public class Program
    {
        // Static readonly dictionary - initialized once, reused for all calls
        private static readonly Dictionary<char, int> RomanMapping = new Dictionary<char, int>
        {
            { 'I', 1 },
            { 'V', 5 },
            { 'X', 10 },
            { 'L', 50 },
            { 'C', 100 },
            { 'D', 500 },
            { 'M', 1000 }
        };

        static void Main(string[] args)
        {
            RomanToInt("XL");
        }

        public static int RomanToInt(string s)
        {
            // Input validation
            if (string.IsNullOrEmpty(s) || s.Length > 15)
            {
                Console.WriteLine("Invalid Input");
                return 0;
            }

            // Validate all characters in a single pass - O(n) instead of O(n*m)
            for (int i = 0; i < s.Length; i++)
            {
                if (!RomanMapping.ContainsKey(s[i]))
                {
                    Console.WriteLine("Invalid Input");
                    return 0;
                }
            }

            Console.WriteLine($"Input: s = {s}");

            int result = 0;

            // Algorithmic approach: if current value < next value, subtract; otherwise add
            // This replaces all the hardcoded if-else chains
            for (int i = 0; i < s.Length; i++)
            {
                int currentValue = RomanMapping[s[i]];

                // If not the last character and current value is less than next value
                if (i < s.Length - 1 && currentValue < RomanMapping[s[i + 1]])
                {
                    result -= currentValue;
                }
                else
                {
                    result += currentValue;
                }
            }

            Console.WriteLine($"Output: {result}");

            return result;
        }


    }
}