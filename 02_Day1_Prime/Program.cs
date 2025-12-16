namespace _02_Day1_Prime
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter a Number");
            int n = Convert.ToInt32(Console.ReadLine());

            if (isPrime(n))
            {
                Console.WriteLine("number is a prime");

            }
            else
            {
                Console.WriteLine("number is not prime");
            }
                

        }
        static bool isPrime(int n)
        {
            if (n <= 1)
            {
                return false;
            }
            else
            {
                for(int i = 2; i * i <= n; i++)
                {
                    if (n % i == 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
