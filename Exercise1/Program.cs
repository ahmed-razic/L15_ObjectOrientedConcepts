namespace Exercise1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDate today = new MyDate();
            Console.WriteLine(today.day);
            Console.WriteLine(today.month);
            Console.WriteLine(today.year);
        }

        class MyDate
        {
            public int day = 7;
            public int month = 7;
            public int year = 2026;

            public int MyDay()
            {
                return day;
            }
            public int Month()
            {
                return month;
            }
            public int Year()
            {
                return year;
            }
        }
    }
}
