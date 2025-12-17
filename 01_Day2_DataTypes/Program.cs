namespace _01_Day2_DataTypes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Object ob1 = new object();
            double d = 13.89;

            int x = 13;
            ob1 = x;
            Console.WriteLine(ob1);//13
            x = Convert.ToInt32(d);//14
            ob1 = x;
            Console.WriteLine(x);//14

            String str1 = Convert.ToString(ob1);
            Console.WriteLine(str1);//'14'

            char c = 'A';
            Console.WriteLine("x:{0} d:{1} c:{2}", x, d, c);
                                                  //14  13.89 'A'

        }
    }
}
