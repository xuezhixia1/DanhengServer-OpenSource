using EggLink.DanhengServer.Database.Account;
using EggLink.DanhengServer.WebServer.Objects;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace EggLink.DanhengServer.WebServer.Handler;

public class ComboTokenGranterHandler
{
    public JsonResult Handle(int app_id, int channel_id, string data, string device, string sign)
    {
        _ = app_id;
        _ = channel_id;
        _ = device;
        _ = sign;

        var res = new ComboTokenResJson();
        var tokenData = JsonConvert.DeserializeObject<LoginTokenData>(data);
        if (tokenData == null || string.IsNullOrEmpty(tokenData.uid) || string.IsNullOrEmpty(tokenData.token))
        {
            res.retcode = -202;
            res.message = "Invalid login data";
            return new JsonResult(res);
        }

        var account = AccountHelper.GetAccountIfDispatchTokenValid(tokenData.uid, tokenData.token);
        if (account == null)
        {
            res.retcode = -201;
            res.message = "Game account cache information error";
            return new JsonResult(res);
        }

        res.message = "OK";
        res.data = new ComboTokenResJson.LoginData(account.Uid.ToString(), account.GenerateComboToken());
        return new JsonResult(res);
    }
}

public class LoginTokenData
{
    public string? uid { get; set; }
    public string? token { get; set; }
    public bool guest { get; set; }
}
