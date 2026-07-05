using System;

namespace learn
{
    /// <summary>
    /// 子类做填空题，完成上层约束
    /// </summary>
    public class Ballon : ActivityBase, IActivity
    {
        public Ballon(string id):base(id)
        {
            
        }
        
        public bool Init()
        {
            return true;
        }

        public override void NextRound()
        {
            Console.WriteLine("next round");
        }

        protected override int Reward()
        {
            return 100;
        }
    }
}