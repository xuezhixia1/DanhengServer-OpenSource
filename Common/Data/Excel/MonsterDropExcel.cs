using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Util;
using Newtonsoft.Json;

namespace EggLink.DanhengServer.Data.Excel;

[ResourceEntity("MonsterDrop.json")]
public class MonsterDropExcel : ExcelResource
{
    public int MonsterTemplateID { get; set; }
    public int WorldLevel { get; set; }
    public int AvatarExpReward { get; set; }

    public List<MonsterDropItem> DisplayItemList { get; set; } = [];

    [JsonIgnore] public List<MonsterDropItem> DropItemList { get; set; } = [];

    /// <summary>
    /// 获取当前资源的唯一标识。
    /// </summary>
    public override int GetId()
    {
        return MonsterTemplateID * 10 + WorldLevel;
    }

    /// <summary>
    /// 在全部同类资源加载完成后执行收尾处理。
    /// </summary>
    public override void AfterAllDone()
    {
        foreach (var item in DisplayItemList)
        {
            GameData.ItemConfigData.TryGetValue(item.ItemID, out var config);
            if (config == null) continue;
            //double mod = config.Rarity switch
            //{
            //    Enums.ItemRarityEnum.NotNormal => 0.8,
            //    Enums.ItemRarityEnum.Rare => 0.3,
            //    Enums.ItemRarityEnum.VeryRare => 0.125,
            //    Enums.ItemRarityEnum.SuperRare => 0,
            //    _ => 1,
            //};
            double mod = 1; // TODO: Implement rarity
            double count = WorldLevel + 3;
            var maxCount = (int)(count * mod);
            var minCount = (int)(count * mod * 0.5);
            item.MinCount = minCount;
            item.MaxCount = maxCount;
            DropItemList.Add(item);
        }

        GameData.MonsterDropData.Add(GetId(), this);
    }

    /// <summary>
    /// 计算 <c>Drop</c>。
    /// </summary>
    public List<ItemData> CalculateDrop()
    {
        var result = new List<ItemData>();
        foreach (var item in DropItemList)
        {
            var count = Random.Shared.Next(item.MinCount, item.MaxCount + 1);
            result.Add(new ItemData
            {
                ItemId = item.ItemID,
                Count = count * ConfigManager.Config.ServerOption.ValidFarmingDropRate()
            });
        }

        return result;
    }
}

public class MonsterDropItem
{
    public int ItemID { get; set; }

    [JsonIgnore] public int MinCount { get; set; }

    [JsonIgnore] public int MaxCount { get; set; }
}