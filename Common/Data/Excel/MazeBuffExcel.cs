using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MazeBuff.json,AvatarMazeBuff.json,AvatarMazeBuffLD.json", true)]
public class MazeBuffExcel : ExcelResource
{
    public int ID { get; set; }
    public int Lv { get; set; }
    public string ModifierName { get; set; } = string.Empty;

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return ID * 10 + Lv;
    }

    /// <summary>
    /// 在当前资源加载后登记或补充派生数据。
    /// </summary>
    public override void Loaded()
    {
        GameData.MazeBuffData.TryAdd(GetId(), this);
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public BattleBuff ToProto()
    {
        return new BattleBuff
        {
            Id = (uint)ID,
            Level = (uint)Lv
        };
    }
}