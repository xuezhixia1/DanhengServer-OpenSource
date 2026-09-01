using EggLink.DanhengServer.Util;

namespace EggLink.DanhengServer.Database.Account;

public static class AccountHelper
{
    public static void CreateAccount(string username, int uid)
    {
        if (AccountData.GetAccountByUserName(username) != null) throw new Exception("Account already exists");
        if (uid != 0 && AccountData.GetAccountByUid(uid) != null)
            throw new Exception("UID already exists");

        var newUid = uid;
        if (uid == 0)
        {
            newUid = 10001; // start from 10001
            while (AccountData.GetAccountByUid(newUid) != null) newUid++;
        }

        var per = ConfigManager.Config.ServerOption.DefaultPermissions;
        var perStr = string.Join(",", per);
        var account = new AccountData
        {
            Uid = newUid,
            Username = username,
            Permissions = perStr
        };
        DatabaseHelper.SaveInstance(account);
    }

    public static AccountData? GetOrCreateAccount(string? username)
    {
        if (string.IsNullOrWhiteSpace(username)) return null;

        var name = username.Trim();
        var account = AccountData.GetAccountByUserName(name);
        if (account != null) return account;

        if (!ConfigManager.Config.ServerOption.AutoCreateUser) return null;

        CreateAccount(name, 0);
        return AccountData.GetAccountByUserName(name);
    }

    public static AccountData? GetAccountIfDispatchTokenValid(string? uid, string? token)
    {
        if (!TryParseUid(uid, out var id)) return null;
        var account = AccountData.GetAccountByUid(id);
        return account?.MatchesDispatchToken(token) == true ? account : null;
    }

    public static AccountData? GetAccountIfComboTokenValid(string? uid, string? token)
    {
        if (!TryParseUid(uid, out var id)) return null;
        var account = AccountData.GetAccountByUid(id);
        return account?.MatchesComboToken(token) == true ? account : null;
    }

    public static bool TryParseUid(string? uid, out int id)
    {
        return int.TryParse(uid, out id) && id > 0;
    }
}
