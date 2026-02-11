using System;

public class Class1
{
    public class Test
    {
        public int Mid;      // 期中考
        public int Final;   // 期末考
        // 物件方法: 計算平均成績
        public double GetAvg()
        {
            return (Mid + Final) / 2.0;
        }
        // 物件方法: 指定測驗成績
        public void SetGrade(int m, int f)
        {
            Mid = m;
            Final = f;
        }
    }
}
