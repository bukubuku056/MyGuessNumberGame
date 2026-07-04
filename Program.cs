namespace MyGames
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int value = Random.Shared.Next(0, 101);
          
            while (true)
            {
                Console.WriteLine("请输入 0-100 之间的数字");
                string Answer = Console.ReadLine()?.Trim() ?? "";
                bool Ans=int.TryParse(Answer, out int num);
                if (!Ans)
                {
                    Console.WriteLine("请输入正确的数字");
                }
                else if (num == value)
                {
                    Console.WriteLine("你在踩地雷了");
                    break;
                }
                else if (num < value)
                {
                    Console.WriteLine("小了");
                }
                else
                {
                    Console.WriteLine("大了");
                }
            }
            Console.WriteLine("按任意键退出...");
            Console.ReadKey(true);
        }
    }
}


