namespace learn
{
   /// <summary>
   ///  抽象类 
   /// 1. 公共管理状态
   /// 2. 调用 virtual/abstract 方法来管理执行流程
   /// </summary>
    public abstract class ActivityBase
   {
       protected string _activityId;
       protected int _round;
       protected ActivityBase(string id)
       {
           _activityId = id;
           _round = 1;
       }

        public virtual void NextRound()
        {
            Reward();
        }

        protected abstract int Reward();
    }
}