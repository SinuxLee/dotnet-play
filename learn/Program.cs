using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Numerics;
using System.Threading.Tasks;
using GridCore;

namespace learn
{
    public record Data
    {
        public int Age { get; init; }

        public void Say()
        {
            Console.WriteLine($"My age is {Age}");
        }
    }
    
    public class ThresholdReachedEventArgs : EventArgs
    {
        public int Threshold { get; set; }
        public DateTime TimeReached { get; set; }
    }
    
    public delegate void Func(int a, int b);
    
    public static class Program
    {
        private static EventHandler<ThresholdReachedEventArgs> _handler;
        private static Func Courser()
        {
            return (a, b) =>
            {
                Console.WriteLine($"{a}+{b}={a+b}");
            };
        }
        
        public static async Task Main(string [] args){
            Console.WriteLine(args.Length);
            
            Console.WriteLine("Hello, World!");
            ActivityBase a = new Ballon("123");
            a.NextRound();

            Console.WriteLine(a.GetType().Name);
            var num = Convert.ToInt32("123");
            Console.WriteLine(num);

            var l = new List<int>{1,2,3,4};
            Console.WriteLine(l.Count);
            var v = new Vector2(1.0f, 2.0f);

            var f = Courser();
            f(1, 2);


            var d = new Data()
            {
                Age = 10,
            };
            
            d.Say();
            
            
            // 2. 初始化模拟玩家列表
            var players = Enumerable.Range(1, 1).Select(i => new Player 
            { 
                Id = i, 
                Name = $"Player_{i}" 
            }).ToList();

            // 3. 创建并发任务列表
            var tasks = players.Select(player => player.Lunch()).ToList();
            await Task.WhenAll(tasks);
            
            foreach (var (key, value) in Player.Counter)
            {
                Console.WriteLine($"{key}:{value}");
            }

            var arr = new Array2D<int>(7, 9, 0);
            var pos = new GridPos(4, 4);
            arr[pos] = 100;
            arr[3, 4] = 99;

            Console.WriteLine(arr);
        }
    }
}