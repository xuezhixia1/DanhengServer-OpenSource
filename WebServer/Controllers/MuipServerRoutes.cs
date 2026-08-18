using EggLink.DanhengServer.WebServer.Request;
using EggLink.DanhengServer.WebServer.Server;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace EggLink.DanhengServer.WebServer.Controllers;

[ApiController]
[EnableCors("AllowAll")]
[Route("/")]
public class MuipServerRoutes
{
    /// <summary>
    /// 创建 <c>Session</c>。
    /// </summary>
    [HttpPost("/muip/create_session")]
    public IActionResult CreateSession([FromBody] CreateSessionRequestBody req)
    {
        var resp = MuipManager.CreateSession(req.key_type);
        return new JsonResult(resp);
    }

    /// <summary>
    /// 校验 <c>AdminKey</c> 的访问权限。
    /// </summary>
    [HttpPost("/muip/auth_admin")]
    public IActionResult AuthAdminKey([FromBody] AuthAdminKeyRequestBody req)
    {
        var resp = MuipManager.AuthAdmin(req.session_id, req.admin_key);
        return new JsonResult(resp);
    }

    /// <summary>
    /// 执行 <c>CommandGet</c>。
    /// </summary>
    [HttpGet("/muip/exec_cmd")]
    public IActionResult ExecuteCommandGet([FromQuery] AdminExecRequest req)
    {
        var resp = MuipManager.ExecuteCommand(req.SessionId, req.Command, req.TargetUid);
        return new JsonResult(resp);
    }

    /// <summary>
    /// 执行 <c>CommandPost</c>。
    /// </summary>
    [HttpPost("/muip/exec_cmd")]
    public IActionResult ExecuteCommandPost([FromBody] AdminExecRequest req)
    {
        var resp = MuipManager.ExecuteCommand(req.SessionId, req.Command, req.TargetUid);
        return new JsonResult(resp);
    }

    /// <summary>
    /// 获取 <c>ServerInformationGet</c>。
    /// </summary>
    [HttpGet("/muip/server_information")]
    public IActionResult GetServerInformationGet([FromQuery] ServerInformationRequest req)
    {
        var resp = MuipManager.GetInformation(req.SessionId);
        return new JsonResult(resp);
    }


    /// <summary>
    /// 返回当前服务端的类型标识。
    /// </summary>
    [HttpGet("/server/type")]
    public IActionResult DanhengVerify()
    {
        return new ContentResult
        {
            Content =
                "{\"serverType\": \"DanhengServer\"}",
            ContentType = "application/json"
        };
    }

    /// <summary>
    /// 获取 <c>ServerInformationPost</c>。
    /// </summary>
    [HttpPost("/muip/server_information")]
    public IActionResult GetServerInformationPost([FromBody] ServerInformationRequest req)
    {
        var resp = MuipManager.GetInformation(req.SessionId);
        return new JsonResult(resp);
    }

    /// <summary>
    /// 获取 <c>PlayerInformationGet</c>。
    /// </summary>
    [HttpGet("/muip/player_information")]
    public IActionResult GetPlayerInformationGet([FromQuery] PlayerInformationRequest req)
    {
        var resp = MuipManager.GetPlayerInformation(req.SessionId, req.Uid);
        return new JsonResult(resp);
    }

    /// <summary>
    /// 获取 <c>PlayerInformationPost</c>。
    /// </summary>
    [HttpPost("/muip/player_information")]
    public IActionResult GetPlayerInformationPost([FromBody] PlayerInformationRequest req)
    {
        var resp = MuipManager.GetPlayerInformation(req.SessionId, req.Uid);
        return new JsonResult(resp);
    }
}