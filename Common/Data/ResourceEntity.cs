namespace EggLink.DanhengServer.Data;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public class ResourceEntity : Attribute
{
    /// <summary>
    /// 初始化 <c>ResourceEntity</c> 实例。
    /// </summary>
    [Obsolete("No effect")]
    public ResourceEntity(string fileName, bool isCritical = false, bool isMultifile = false)
    {
        if (isMultifile)
            FileName = new List<string>(fileName.Split(','));
        else
            FileName = [fileName];
        IsCritical = isCritical;
    }


    /// <summary>
    /// 初始化 <c>ResourceEntity</c> 实例。
    /// </summary>
    public ResourceEntity(string fileName, bool isMultifile = false)
    {
        if (isMultifile)
            FileName = new List<string>(fileName.Split(','));
        else
            FileName = [fileName];
    }

    /// <summary>
    /// 初始化 <c>ResourceEntity</c> 实例。
    /// </summary>
    public ResourceEntity(string fileName)
    {
        FileName = [fileName];
    }

    public List<string> FileName { get; private set; }

    [Obsolete("No effect")] public bool IsCritical { get; private set; } // deprecated
}