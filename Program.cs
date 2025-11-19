namespace leetcode_1108
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            string str1 = Console.ReadLine();

            Console.WriteLine(DefangIPaddr(str1));
        }

        static string DefangIPaddr(string address)

        {
            string result = "";

            for (int i = 0; i < address.Length; i++) // IPv4 最長(含數字與.)共有 16，所以除了 address.Length 之外，還可以使用 16
            {
                if (address[i] == '.')
                {
                    result += "[.]"; // result = result + "[.]"
                }
                else
                {
                    result += address[i].ToString();
                }
            }

            return result;
        }
    }
}
