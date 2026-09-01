using EggLink.DanhengServer.Database.Account;
using EggLink.DanhengServer.Util;
using Microsoft.AspNetCore.Mvc;

namespace EggLink.DanhengServer.WebServer.Controllers;

[ApiController]
[Route("/")]
public class ServerExchangeRoutes
{
    [HttpGet("/get_account_info")]
    public async ValueTask<ContentResult> GetAccountInfo([FromQuery] string accountUid, [FromQuery] string? token)
    {
        if (!ConfigManager.Config.ServerOption.ServerConfig.RunDispatch)
            return new ContentResult
            {
                StatusCode = 404
            };

        if (!AccountHelper.TryParseUid(accountUid, out var uid))
            return new ContentResult
            {
                StatusCode = 400
            };

        var account = string.IsNullOrEmpty(token)
            ? AccountData.GetAccountByUid(uid)
            : AccountHelper.GetAccountIfComboTokenValid(accountUid, token);

        if (account == null)
            return new ContentResult
            {
                StatusCode = string.IsNullOrEmpty(token) ? 404 : 401,
                Content = "Account not found"
            };

        await ValueTask.CompletedTask;

        return new ContentResult
        {
            Content = account.Uid.ToString(),
            StatusCode = 200,
            ContentType = "plain/text; charset=utf-8"
        };
    }
}
