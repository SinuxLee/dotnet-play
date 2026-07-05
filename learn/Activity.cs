namespace learn
{
    /// <summary>
    /// 接口管理行为，约束实体行为
    /// </summary>
    public interface IActivity
    {
        bool Init();
        void NextRound();
    }
}