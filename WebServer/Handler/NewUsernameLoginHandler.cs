using EggLink.DanhengServer.Database.Account;
using EggLink.DanhengServer.WebServer.Objects;
using Microsoft.AspNetCore.Mvc;
using static EggLink.DanhengServer.WebServer.Objects.NewLoginResJson;

namespace EggLink.DanhengServer.WebServer.Handler;

public class NewUsernameLoginHandler
{
    public JsonResult Handle(string account, string password)
    {
        _ = password;

        var accountData = AccountHelper.GetOrCreateAccount(account);
        if (accountData == null)
            return new JsonResult(new NewLoginResJson { message = "Account not found", retcode = -201 });

        return new JsonResult(new NewLoginResJson
        {
            message = "OK",
            data = new VerifyData(accountData.Uid.ToString(), accountData.Username + "@egglink.me",
                accountData.GenerateDispatchToken())
        });
    }
}
