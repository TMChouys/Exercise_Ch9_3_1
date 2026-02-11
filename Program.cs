using static Class1;

namespace Exercise_Ch9_3_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 物件變數宣告
            Test joe, tom, mary;
            // 建立物件實例
            joe = new Test();
            mary = new Test();
            tom = joe;
            // 設定joe物件的成員變數
            joe.Mid = 80;
            joe.Final = 76;
            Console.WriteLine("Joe平均成績: " + joe.GetAvg());
            // 設定mary物件的成員變數
            mary.SetGrade(78, 92);
            Console.WriteLine("Mary平均成績: " + mary.GetAvg());
            Console.WriteLine("Tom平均成績: " + tom.GetAvg());
            Console.Read();
        }
    }
}
