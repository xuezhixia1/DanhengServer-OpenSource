using System.Collections.Generic;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("GridFightItems.json")]
public class GridFightItemsExcel : ExcelResource
{
    public uint ID { get; set; }
    public HashName ItemName { get; set; } = new();

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return (int)ID;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.GridFightItemsData.TryAdd(ID, this);
    }
}