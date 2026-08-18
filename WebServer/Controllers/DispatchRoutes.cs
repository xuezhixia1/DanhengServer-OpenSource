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

    /// <summary>
    /// 查询 <c>Dispatch</c>。
    /// </summary>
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

    /// <summary>
    /// 返回账号风险检查的默认通过结果。
    /// </summary>
    [HttpPost("/account/risky/api/check")]
    public ContentResult RiskyCheck()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"id\":\"none\",\"action\":\"ACTION_NONE\",\"geetest\":null}}",
            ContentType = "application/json"
        };
    }

    // === AUTHENTICATION ===
    /// <summary>
    /// 校验账号凭据并返回登录结果。
    /// </summary>
    [HttpPost("/hkrpg_global/mdk/shield/api/login")]
    public JsonResult Login([FromBody] LoginReqJson req)
    {
        return new UsernameLoginHandler().Handle(req.account!, req.password!, req.is_crypto);
    }

    /// <summary>
    /// 校验账号凭据并返回登录结果。
    /// </summary>
    [HttpPost("/hkrpg_global/account/ma-passport/api/appLoginByPassword")]
    public JsonResult Login([FromBody] NewLoginReqJson req)
    {
        return new NewUsernameLoginHandler().Handle(req.account!, req.password!);
    }

    /// <summary>
    /// 校验登录令牌并返回认证结果。
    /// </summary>
    [HttpPost("/hkrpg_global/mdk/shield/api/verify")]
    public JsonResult Verify([FromBody] VerifyReqJson req)
    {
        return new TokenLoginHandler().Handle(req.uid!, req.token!);
    }

    /// <summary>
    /// 处理 <c>V2</c> 登录请求。
    /// </summary>
    [HttpPost("/hkrpg_global/combo/granter/login/v2/login")]
    public JsonResult LoginV2([FromBody] LoginV2ReqJson req)
    {
        return new ComboTokenGranterHandler().Handle(req.app_id, req.channel_id, req.data!, req.device!, req.sign!);
    }

    /// <summary>
    /// 获取 <c>Config</c>。
    /// </summary>
    [HttpGet("/hkrpg_global/combo/granter/api/getConfig")]
    public ContentResult GetConfig()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"protocol\":true,\"qr_enabled\":false,\"log_level\":\"INFO\",\"announce_url\":\"\",\"push_alias_type\":0,\"disable_ysdk_guard\":true,\"enable_announce_pic_popup\":false,\"app_name\":\"崩�??RPG\",\"qr_enabled_apps\":{\"bbs\":false,\"cloud\":false},\"qr_app_icons\":{\"app\":\"\",\"bbs\":\"\",\"cloud\":\"\"},\"qr_cloud_display_name\":\"\",\"enable_user_center\":true,\"functional_switch_configs\":{}}}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 返回客户端红点提示的空数据。
    /// </summary>
    [HttpGet("/hkrpg_global/combo/red_dot/list")]
    [HttpPost("/hkrpg_global/combo/red_dot/list")]
    public ContentResult RedDot()
    {
        return new ContentResult
        {
            Content = "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"infos\":[]}}", ContentType = "application/json"
        };
    }

    /// <summary>
    /// 返回公告弹窗的默认关闭状态。
    /// </summary>
    [HttpGet("/common/hkrpg_global/announcement/api/getAlertAnn")]
    public ContentResult AlertAnn()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"alert\":false,\"alert_id\":0,\"remind\":false,\"extra_remind\":false}}",
            ContentType = "application/json"
        };
    }


    /// <summary>
    /// 返回公告图片的空列表。
    /// </summary>
    [HttpGet("/common/hkrpg_global/announcement/api/getAlertPic")]
    public ContentResult AlertPic()
    {
        return new ContentResult
        {
            Content = "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"total\":0,\"list\":[]}}",
            ContentType = "application/json"
        };
    }


    /// <summary>
    /// 加载 <c>Config</c> 数据。
    /// </summary>
    [HttpGet("/hkrpg_global/mdk/shield/api/loadConfig")]
    public ContentResult LoadConfig()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"id\":24,\"game_key\":\"hkrpg_global\",\"client\":\"PC\",\"identity\":\"I_IDENTITY\",\"guest\":false,\"ignore_versions\":\"\",\"scene\":\"S_NORMAL\",\"name\":\"崩�??RPG\",\"disable_regist\":false,\"enable_email_captcha\":false,\"thirdparty\":[\"fb\",\"tw\",\"gl\",\"ap\"],\"disable_mmt\":false,\"server_guest\":false,\"thirdparty_ignore\":{},\"enable_ps_bind_account\":false,\"thirdparty_login_configs\":{\"tw\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":2592000},\"ap\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":604800},\"fb\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":2592000},\"gl\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":604800}},\"initialize_firebase\":false,\"bbs_auth_login\":false,\"bbs_auth_login_ignore\":[],\"fetch_instance_id\":false,\"enable_flash_login\":false}}",
            ContentType = "application/json"
        };
    }


    // === EXTRA ===

    /// <summary>
    /// 比较 <c>ProtocolVer</c>。
    /// </summary>
    [HttpPost("/hkrpg_global/combo/granter/api/compareProtocolVersion")]
    public ContentResult CompareProtocolVer()
    {
        return new ContentResult
        {
            Content = "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"modified\":false,\"protocol\":null}}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 获取 <c>AgreementInfo</c>。
    /// </summary>
    [HttpGet("/hkrpg_global/mdk/agreement/api/getAgreementInfos")]
    public ContentResult GetAgreementInfo()
    {
        return new ContentResult
        {
            Content = "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"marketing_agreements\":[]}}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 返回客户端组合服务的静态配置。
    /// </summary>
    [HttpGet("/combo/box/api/config/sdk/combo")]
    public ContentResult Combo()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"vals\":{\"kibana_pc_config\":\"{ \\\"enable\\\": 0, \\\"level\\\": \\\"Info\\\",\\\"modules\\\": [\\\"download\\\"] }\\n\",\"network_report_config\":\"{ \\\"enable\\\": 0, \\\"status_codes\\\": [206], \\\"url_paths\\\": [\\\"dataUpload\\\", \\\"red_dot\\\"] }\\n\",\"list_price_tierv2_enable\":\"false\\n\",\"pay_payco_centered_host\":\"bill.payco.com\",\"telemetry_config\":\"{\\n \\\"dataupload_enable\\\": 0,\\n}\",\"enable_web_dpi\":\"true\"}}}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 返回客户端预缓存的默认关闭配置。
    /// </summary>
    [HttpGet("/combo/box/api/config/sw/precache")]
    public ContentResult Precache()
    {
        return new ContentResult
        {
            Content = "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"vals\":{\"url\":\"\",\"enable\":\"false\"}}}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 获取 <c>Fp</c>。
    /// </summary>
    [HttpGet("/device-fp/api/getFp")]
    public JsonResult GetFp([FromQuery] string device_fp)
    {
        return new FingerprintHandler().GetFp(device_fp);
    }

    /// <summary>
    /// 获取 <c>ExtList</c>。
    /// </summary>
    [HttpGet("/device-fp/api/getExtList")]
    public ContentResult GetExtList()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"code\":200,\"msg\":\"ok\",\"ext_list\":[],\"pkg_list\":[],\"pkg_str\":\"/vK5WTh5SS3SAj8Zm0qPWg==\"}}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 获取 <c>ExperimentList</c>。
    /// </summary>
    [HttpPost("/data_abtest_api/config/experiment/list")]
    public ContentResult GetExperimentList()
    {
        return new ContentResult
        {
            Content =
                "{\"retcode\":0,\"success\":true,\"message\":\"\",\"data\":[{\"code\":1000,\"type\":2,\"config_id\":\"14\",\"period_id\":\"6125_197\",\"version\":\"1\",\"configs\":{\"cardType\":\"direct\"}}]}",
            ContentType = "application/json"
        };
    }
}