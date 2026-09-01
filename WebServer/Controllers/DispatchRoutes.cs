using EggLink.DanhengServer.Configuration;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Util;
using EggLink.DanhengServer.WebServer.Handler;
using EggLink.DanhengServer.WebServer.Objects;
using Google.Protobuf;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace EggLink.DanhengServer.WebServer.Controllers;

[ApiController]
[EnableCors("AllowAll")]
[Route("/")]
public class DispatchRoutes
{
    public static ConfigContainer Config = ConfigManager.Config;
    public static Logger Logger = new("DispatchServer");

    [HttpGet("query_dispatch")]
    public string QueryDispatch()
    {
        if (!Config.ServerOption.ServerConfig.RunDispatch)
            return "";

        var data = new Dispatch();

        if (Config.ServerOption.ServerConfig.RunGateway)
            data.RegionList.Add(new RegionInfo
            {
                Name = Config.GameServer.GameServerId,
                DispatchUrl = $"{Config.HttpServer.GetDisplayAddress()}/query_gateway",
                EnvType = "21",
                DisplayName = Config.GameServer.GameServerName
            });

        foreach (var region in Config.ServerOption.ServerConfig.Regions)
            data.RegionList.Add(new RegionInfo
            {
                Name = region.GameServerId,
                DisplayName = region.GameServerName,
                EnvType = region.EnvType.ToString(),
                DispatchUrl = region.GateWayAddress
            });

        Logger.Info("Client request: query_dispatch");
        return Convert.ToBase64String(data.ToByteArray());
    }

    [HttpPost("/account/risky/api/check")]
    public ContentResult RiskyCheck()
    {
        return Json(SdkStaticResponses.RiskyCheck);
    }

    // === AUTHENTICATION ===
    [HttpPost("/hkrpg_global/mdk/shield/api/login")]
    [HttpPost("/hkrpg_cn/mdk/shield/api/login")]
    public JsonResult Login([FromBody] LoginReqJson req)
    {
        return new UsernameLoginHandler().Handle(req.account!, req.password!, req.is_crypto);
    }

    [HttpPost("/hkrpg_global/account/ma-passport/api/appLoginByPassword")]
    [HttpPost("/account/ma-cn-passport/app/loginByPassword")]
    public JsonResult Login([FromBody] NewLoginReqJson req)
    {
        return new NewUsernameLoginHandler().Handle(req.account!, req.password!);
    }

    [HttpPost("/hkrpg_global/mdk/shield/api/verify")]
    [HttpPost("/hkrpg_cn/mdk/shield/api/verify")]
    public JsonResult Verify([FromBody] VerifyReqJson req)
    {
        return new TokenLoginHandler().Handle(req.uid!, req.token!);
    }

    [HttpPost("/hkrpg_global/combo/granter/login/v2/login")]
    [HttpPost("/hkrpg_cn/combo/granter/login/v2/login")]
    public JsonResult LoginV2([FromBody] LoginV2ReqJson req)
    {
        return new ComboTokenGranterHandler().Handle(req.app_id, req.channel_id, req.data!, req.device!, req.sign!);
    }

    [HttpGet("/hkrpg_global/combo/granter/api/getConfig")]
    [HttpGet("/hkrpg_cn/combo/granter/api/getConfig")]
    public ContentResult GetConfig()
    {
        return Json(SdkStaticResponses.GranterConfig());
    }

    [HttpGet("/hkrpg_global/combo/red_dot/list")]
    [HttpPost("/hkrpg_global/combo/red_dot/list")]
    [HttpGet("/hkrpg_cn/combo/red_dot/list")]
    [HttpPost("/hkrpg_cn/combo/red_dot/list")]
    public ContentResult RedDot()
    {
        return Json(SdkStaticResponses.RedDot);
    }

    [HttpGet("/common/hkrpg_global/announcement/api/getAlertAnn")]
    [HttpGet("/common/hkrpg_cn/announcement/api/getAlertAnn")]
    public ContentResult AlertAnn()
    {
        return Json(SdkStaticResponses.AlertAnn);
    }

    [HttpGet("/common/hkrpg_global/announcement/api/getAlertPic")]
    [HttpGet("/common/hkrpg_cn/announcement/api/getAlertPic")]
    public ContentResult AlertPic()
    {
        return Json(SdkStaticResponses.AlertPic);
    }

    [HttpGet("/hkrpg_global/mdk/shield/api/loadConfig")]
    public ContentResult LoadConfigGlobal()
    {
        return Json(SdkStaticResponses.LoadConfig("hkrpg_global"));
    }

    [HttpGet("/hkrpg_cn/mdk/shield/api/loadConfig")]
    public ContentResult LoadConfigCn()
    {
        return Json(SdkStaticResponses.LoadConfig("hkrpg_cn"));
    }

    // === EXTRA ===

    [HttpPost("/hkrpg_global/combo/granter/api/compareProtocolVersion")]
    [HttpPost("/hkrpg_cn/combo/granter/api/compareProtocolVersion")]
    public ContentResult CompareProtocolVer()
    {
        return Json(SdkStaticResponses.CompareProtocol);
    }

    [HttpGet("/hkrpg_global/mdk/agreement/api/getAgreementInfos")]
    [HttpGet("/hkrpg_cn/mdk/agreement/api/getAgreementInfos")]
    public ContentResult GetAgreementInfo()
    {
        return Json(SdkStaticResponses.AgreementInfo);
    }

    [HttpGet("/combo/box/api/config/sdk/combo")]
    public ContentResult Combo()
    {
        return Json(SdkStaticResponses.ComboBox);
    }

    [HttpGet("/combo/box/api/config/sw/precache")]
    public ContentResult Precache()
    {
        return Json(SdkStaticResponses.Precache);
    }

    [HttpGet("/device-fp/api/getFp")]
    public JsonResult GetFp([FromQuery] string device_fp)
    {
        return new FingerprintHandler().GetFp(device_fp);
    }

    [HttpGet("/device-fp/api/getExtList")]
    public ContentResult GetExtList()
    {
        return Json(SdkStaticResponses.ExtList);
    }

    [HttpPost("/data_abtest_api/config/experiment/list")]
    public ContentResult GetExperimentList()
    {
        return Json(SdkStaticResponses.ExperimentList);
    }

    private static ContentResult Json(string content)
    {
        return new ContentResult
        {
            Content = content,
            ContentType = "application/json"
        };
    }
}
