namespace EggLink.DanhengServer.Data;

public abstract class ExcelResource
{
    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public abstract int GetId();

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public virtual void Loaded()
    {
    }

    /// <summary>
    /// 完成当前资源的加载后处理。
    /// </summary>
    public virtual void Finalized()
    {
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public virtual void AfterAllDone()
    {
    }
}