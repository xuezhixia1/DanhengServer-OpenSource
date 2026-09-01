using EggLink.DanhengServer.Database.Account;
using EggLink.DanhengServer.WebServer.Objects;
using Microsoft.AspNetCore.Mvc;
using static EggLink.DanhengServer.WebServer.Objects.LoginResJson;

namespace EggLink.DanhengServer.WebServer.Handler;

public class UsernameLoginHandler
{
    public JsonResult Handle(string account, string password, bool isCrypto)
    {
        _ = password;
        _ = isCrypto;

        var accountData = AccountHelper.GetOrCreateAccount(account);
        if (accountData == null)
            return new JsonResult(new LoginResJson { message = "Account not found", retcode = -201 });

        return new JsonResult(new LoginResJson
        {
            message = "OK",
            data = new VerifyData(accountData.Uid.ToString(), accountData.Username + "@egglink.me",
                accountData.GenerateDispatchToken())
        });
    }
}
