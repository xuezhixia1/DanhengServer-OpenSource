using Microsoft.AspNetCore.Mvc;

namespace EggLink.DanhengServer.WebServer.Controllers;

[ApiController]
[Route("/")]
public class LogServerRoutes
{
    /// <summary>
    /// 接收客户端日志上报并返回成功结果。
    /// </summary>
    [HttpPost("/sdk/dataUpload")]
    [HttpPost("/crashdump/dataUpload")]
    [HttpPost("/apm/dataUpload")]
    public ContentResult LogUpload()
    {
        return new ContentResult { Content = "{\"code\":0}", ContentType = "application/json" };
    }

    /// <summary>
    /// 批量处理 <c>Upload</c>。
    /// </summary>
    [HttpPost("/common/h5log/log/batch")]
    public ContentResult BatchUpload()
    {
        return new ContentResult
            { Content = "{\"retcode\":0,\"message\":\"success\",\"data\":null}", ContentType = "application/json" };
    }
}