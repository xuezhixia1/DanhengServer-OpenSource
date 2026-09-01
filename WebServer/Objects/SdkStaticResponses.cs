namespace EggLink.DanhengServer.WebServer.Objects;

public static class SdkStaticResponses
{
    public const string RiskyCheck =
        """{"retcode":0,"message":"OK","data":{"id":"none","action":"ACTION_NONE","geetest":null}}""";

    public const string RedDot =
        """{"retcode":0,"message":"OK","data":{"infos":[]}}""";

    public const string AlertAnn =
        """{"retcode":0,"message":"OK","data":{"alert":false,"alert_id":0,"remind":false,"extra_remind":false}}""";

    public const string AlertPic =
        """{"retcode":0,"message":"OK","data":{"total":0,"list":[]}}""";

    public const string CompareProtocol =
        """{"retcode":0,"message":"OK","data":{"modified":false,"protocol":null}}""";

    public const string AgreementInfo =
        """{"retcode":0,"message":"OK","data":{"marketing_agreements":[]}}""";

    public const string Precache =
        """{"retcode":0,"message":"OK","data":{"vals":{"url":"","enable":"false"}}}""";

    public const string ExtList =
        """{"retcode":0,"message":"OK","data":{"code":200,"msg":"ok","ext_list":[],"pkg_list":[],"pkg_str":"/vK5WTh5SS3SAj8Zm0qPWg=="}}""";

    public const string ExperimentList =
        """{"retcode":0,"success":true,"message":"","data":[{"code":1000,"type":2,"config_id":"14","period_id":"6125_197","version":"1","configs":{"cardType":"direct"}}]}""";

    public const string ComboBox =
        """{"retcode":0,"message":"OK","data":{"vals":{"kibana_pc_config":"{ \"enable\": 0, \"level\": \"Info\",\"modules\": [\"download\"] }\n","network_report_config":"{ \"enable\": 0, \"status_codes\": [206], \"url_paths\": [\"dataUpload\", \"red_dot\"] }\n","list_price_tierv2_enable":"false\n","pay_payco_centered_host":"bill.payco.com","telemetry_config":"{\n \"dataupload_enable\": 0,\n}","enable_web_dpi":"true"}}}""";

    public static string GranterConfig(string appName = "崩坏RPG")
    {
        return
            "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"protocol\":true,\"qr_enabled\":false,\"log_level\":\"INFO\",\"announce_url\":\"\",\"push_alias_type\":0,\"disable_ysdk_guard\":true,\"enable_announce_pic_popup\":false,\"app_name\":\"" +
            appName +
            "\",\"qr_enabled_apps\":{\"bbs\":false,\"cloud\":false},\"qr_app_icons\":{\"app\":\"\",\"bbs\":\"\",\"cloud\":\"\"},\"qr_cloud_display_name\":\"\",\"enable_user_center\":true,\"functional_switch_configs\":{}}}";
    }

    public static string LoadConfig(string gameKey = "hkrpg_global")
    {
        return
            "{\"retcode\":0,\"message\":\"OK\",\"data\":{\"id\":24,\"game_key\":\"" + gameKey +
            "\",\"client\":\"PC\",\"identity\":\"I_IDENTITY\",\"guest\":false,\"ignore_versions\":\"\",\"scene\":\"S_NORMAL\",\"name\":\"崩坏RPG\",\"disable_regist\":false,\"enable_email_captcha\":false,\"thirdparty\":[\"fb\",\"tw\",\"gl\",\"ap\"],\"disable_mmt\":false,\"server_guest\":false,\"thirdparty_ignore\":{},\"enable_ps_bind_account\":false,\"thirdparty_login_configs\":{\"tw\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":2592000},\"ap\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":604800},\"fb\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":2592000},\"gl\":{\"token_type\":\"TK_GAME_TOKEN\",\"game_token_expires_in\":604800}},\"initialize_firebase\":false,\"bbs_auth_login\":false,\"bbs_auth_login_ignore\":[],\"fetch_instance_id\":false,\"enable_flash_login\":false}}";
    }
}
