using EggLink.DanhengServer.Util;
using SqlSugar;

namespace EggLink.DanhengServer.Database.Account;

[SugarTable("Account")]
public class AccountData : BaseDatabaseDataHelper
{
    public string? Username { get; set; }

    [SugarColumn(IsNullable = true)] public string? ComboToken { get; set; }

    [SugarColumn(IsNullable = true)] public string? DispatchToken { get; set; }

    [SugarColumn(IsNullable = true)]
    public string? Permissions { get; set; } // type: permission1,permission2,permission3...

    public static AccountData? GetAccountByUserName(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) return null;

        foreach (var instances in DatabaseHelper.UidInstanceMap.Values)
        foreach (var inst in instances)
            if (inst is AccountData account &&
                string.Equals(account.Username, username, StringComparison.Ordinal))
                return account;

        return null;
    }

    public static AccountData? GetAccountByUid(int uid)
    {
        return DatabaseHelper.Instance?.GetInstance<AccountData>(uid);
    }

    public string GenerateDispatchToken()
    {
        DispatchToken = Crypto.CreateSessionKey(Uid.ToString());
        PersistTokens();
        return DispatchToken;
    }

    public string GenerateComboToken()
    {
        ComboToken = Crypto.CreateSessionKey(Uid.ToString());
        PersistTokens();
        return ComboToken;
    }

    public bool MatchesDispatchToken(string? token)
    {
        return !string.IsNullOrEmpty(token) &&
               !string.IsNullOrEmpty(DispatchToken) &&
               string.Equals(DispatchToken, token, StringComparison.Ordinal);
    }

    public bool MatchesComboToken(string? token)
    {
        return !string.IsNullOrEmpty(token) &&
               !string.IsNullOrEmpty(ComboToken) &&
               string.Equals(ComboToken, token, StringComparison.Ordinal);
    }

    private void PersistTokens()
    {
        DatabaseHelper.ToSaveUidList.SafeAdd(Uid);
        DatabaseHelper.SaveDatabaseType(this);
    }
}
