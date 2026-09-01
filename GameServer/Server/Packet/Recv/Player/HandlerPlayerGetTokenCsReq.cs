using EggLink.DanhengServer.Data;
using EggLink.DanhengServer.Database;
using EggLink.DanhengServer.Database.Account;
using EggLink.DanhengServer.Database.Player;
using EggLink.DanhengServer.GameServer.Game.Player;
using EggLink.DanhengServer.GameServer.Server.Packet.Send.Player;
using EggLink.DanhengServer.Kcp;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.GameServer.Server.Packet.Recv.Player;

[Opcode(CmdIds.PlayerGetTokenCsReq)]
public class HandlerPlayerGetTokenCsReq : Handler
{
    private readonly Logger _logger = new("GameServer");

    public override async Task OnHandle(Connection connection, byte[] header, byte[] data)
    {
        var req = PlayerGetTokenCsReq.Parser.ParseFrom(data);
        if (!AccountHelper.TryParseUid(req.AccountUid, out _))
        {
            await connection.SendPacket(new PacketPlayerGetTokenScRsp(0, Retcode.RetAccountParaError));
            return;
        }

        var uid = await ResolveAccountUid(req);
        if (uid == null)
        {
            await connection.SendPacket(new PacketPlayerGetTokenScRsp(0, Retcode.RetAccountVerifyError));
            return;
        }

        if (!ResourceManager.IsLoaded)
        {
            await connection.SendPacket(new PacketPlayerGetTokenScRsp(0, Retcode.RetWaitLogin));
            return;
        }

        var prev = Listener.GetActiveConnection(uid.Value);
        if (prev != null)
        {
            await prev.SendPacket(new PacketPlayerKickOutScNotify());
            prev.Stop();
        }

        connection.State = SessionStateEnum.WAITING_FOR_LOGIN;

        var pd = DatabaseHelper.Instance?.GetInstance<PlayerData>(uid.Value);
        connection.Player = pd == null ? new PlayerInstance(uid.Value) : new PlayerInstance(pd);

        connection.DebugFile = Path.Combine(ConfigManager.Config.Path.LogPath, "Debug/", $"{uid.Value}/",
            $"Debug-{DateTime.Now:yyyy-MM-dd HH-mm-ss}.log");

        await connection.Player.OnGetToken();
        connection.Player.Connection = connection;
        await connection.SendPacket(new PacketPlayerGetTokenScRsp(connection));

        if (ConfigManager.Config.GameServer.UsePacketEncryption)
        {
            connection.XorKey = Crypto.GenerateXorKey(connection.ClientSecretKeySeed);
            _logger.Info($"{connection.RemoteEndPoint} key exchange successful");
        }
    }

    private static async Task<int?> ResolveAccountUid(PlayerGetTokenCsReq req)
    {
        if (ConfigManager.Config.ServerOption.ServerConfig.RunDispatch ||
            string.IsNullOrEmpty(ConfigManager.Config.ServerOption.ServerConfig.FromDispatchBaseUrl))
        {
            var account = AccountHelper.GetAccountIfComboTokenValid(req.AccountUid, req.Token);
            return account?.Uid;
        }

        var dispatchUrl = ConfigManager.Config.ServerOption.ServerConfig.FromDispatchBaseUrl.TrimEnd('/');
        var targetUrl =
            $"{dispatchUrl}/get_account_info?accountUid={Uri.EscapeDataString(req.AccountUid)}&token={Uri.EscapeDataString(req.Token)}";
        var res = await HttpNetwork.SendGetRequest(targetUrl);
        if (res.Item1 != 200 || string.IsNullOrWhiteSpace(res.Item2) ||
            !AccountHelper.TryParseUid(res.Item2.Trim(), out var uid))
            return null;

        return uid;
    }
}
