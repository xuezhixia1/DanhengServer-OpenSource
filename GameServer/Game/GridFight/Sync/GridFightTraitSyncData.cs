using EggLink.DanhengServer.GameServer.Game.GridFight.Component;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Proto.ServerSide;

namespace EggLink.DanhengServer.GameServer.Game.GridFight.Sync;

public class GridFightTraitSyncData(GridFightSrc src, GridFightGameTraitEffectPb trait, uint groupId = 0, params uint[] syncParams) : BaseGridFightSyncData(src, groupId, syncParams)
{
    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public override GridFightSyncData ToProto()
    {
        return new GridFightSyncData
        {
            TraitSyncInfo = trait.ToSyncInfo()
        };
    }
}