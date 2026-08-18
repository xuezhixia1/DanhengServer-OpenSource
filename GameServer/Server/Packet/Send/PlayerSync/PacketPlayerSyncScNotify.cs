using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Database.Avatar;
using EggLink.DanhengServer.Database.Inventory;
using EggLink.DanhengServer.Database.Message;
using EggLink.DanhengServer.Database.Quests;
using EggLink.DanhengServer.Enums.Item;
using EggLink.DanhengServer.GameServer.Game.Sync;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Send.PlayerSync;

public class PacketPlayerSyncScNotify : BasePacket
{
    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(List<BaseSyncData> datas) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify();

        foreach (var data in datas) data.SyncData(proto);

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(ItemData item) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify();
        AddItemToProto(item, proto);
        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(List<ItemData> item) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify();
        foreach (var i in item) AddItemToProto(i, proto);
        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(BaseAvatarInfo avatar) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            AvatarSync = new AvatarSync()
        };
        proto.AvatarSync.AvatarList.Add(avatar.ToProto());

        if (GameData.MultiplePathAvatarConfigData.ContainsKey(avatar.AvatarId) && avatar is FormalAvatarInfo formal)
            proto.MultiPathAvatarInfoList.Add(formal.ToAvatarPathProto());

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(List<BaseAvatarInfo> avatars) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            AvatarSync = new AvatarSync()
        };

        foreach (var avatar in avatars)
        {
            proto.AvatarSync.AvatarList.Add(avatar.ToProto());
            if (GameData.MultiplePathAvatarConfigData.ContainsKey(avatar.AvatarId) && avatar is FormalAvatarInfo formal)
                proto.MultiPathAvatarInfoList.Add(formal.ToAvatarPathProto());
        }

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(List<FormalAvatarInfo> avatars) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            AvatarSync = new AvatarSync()
        };

        foreach (var avatar in avatars)
        {
            proto.AvatarSync.AvatarList.Add(avatar.ToProto());
            if (GameData.MultiplePathAvatarConfigData.ContainsKey(avatar.AvatarId))
                proto.MultiPathAvatarInfoList.Add(avatar.ToAvatarPathProto());
        }

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(BaseAvatarInfo avatar, ItemData item) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify();
        AddItemToProto(item, proto);
        proto.AvatarSync = new AvatarSync();
        proto.AvatarSync.AvatarList.Add(avatar.ToProto());

        if (GameData.MultiplePathAvatarConfigData.ContainsKey(avatar.AvatarId) && avatar is FormalAvatarInfo formal)
            proto.MultiPathAvatarInfoList.Add(formal.ToAvatarPathProto());

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(MissionSync mission) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            MissionSync = mission
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(PlayerBasicInfo info) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            BasicInfo = info
        };

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(PlayerBasicInfo info, List<ItemData> item) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            BasicInfo = info
        };

        foreach (var i in item) AddItemToProto(i, proto);

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(MessageGroupData? groupData, MessageSectionData? sectionData) : base(
        CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify
        {
            SyncStatus = new SyncStatus()
        };

        if (groupData != null)
            proto.SyncStatus.MessageGroupStatus.Add(new GroupStatus
            {
                GroupId = (uint)groupData.GroupId,
                GroupStatus_ = groupData.Status,
                RefreshTime = groupData.RefreshTime
            });

        if (sectionData != null)
            proto.SyncStatus.SectionStatus.Add(new SectionStatus
            {
                SectionId = (uint)sectionData.SectionId,
                SectionStatus_ = sectionData.Status
            });

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(QuestInfo quest) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify();
        proto.QuestList.Add(quest.ToProto());

        SetData(proto);
    }

    /// <summary>
    /// 构造 <c>PlayerSyncScNotify</c> 通知包并写入协议数据。
    /// </summary>
    public PacketPlayerSyncScNotify(List<QuestInfo> quest) : base(CmdIds.PlayerSyncScNotify)
    {
        var proto = new PlayerSyncScNotify();
        proto.QuestList.Add(quest.Select(x => x.ToProto()));

        SetData(proto);
    }

    /// <summary>
    /// 添加 <c>ItemToProto</c>。
    /// </summary>
    private void AddItemToProto(ItemData item, PlayerSyncScNotify notify)
    {
        GameData.ItemConfigData.TryGetValue(item.ItemId, out var itemConfig);
        if (itemConfig == null) return;
        switch (itemConfig.ItemMainType)
        {
            case ItemMainTypeEnum.Equipment:
                if (item.Count > 0)
                    notify.EquipmentList.Add(item.ToEquipmentProto());
                else
                    notify.DelEquipmentList.Add((uint)item.UniqueId);
                break;
            case ItemMainTypeEnum.Relic:
                if (item.Count > 0)
                    notify.RelicList.Add(item.ToRelicProto());
                else
                    notify.DelRelicList.Add((uint)item.UniqueId);
                break;
            case ItemMainTypeEnum.Mission:
            case ItemMainTypeEnum.Material:
            case ItemMainTypeEnum.Pet:
            case ItemMainTypeEnum.Usable:
                notify.MaterialList.Add(item.ToMaterialProto());
                break;
        }
    }
}