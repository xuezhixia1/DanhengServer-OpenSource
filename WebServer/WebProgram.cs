using System.Net;
using EggLink.DanhengServer.Util;
using Microsoft.AspNetCore;

namespace EggLink.DanhengServer.WebServer;

public class WebProgram
{
    /// <summary>
    /// 启动服务并完成各模块初始化。
    /// </summary>
    public static void Main(string[] args, int port, string address)
    {
        BuildWebHost(args, port, address).Start();
    }

    /// <summary>
    /// 构建 <c>WebHost</c>。
    /// </summary>
    public static IWebHost BuildWebHost(string[] args, int port, string address)
    {
        var b = WebHost.CreateDefaultBuilder(args)
            .UseStartup<Startup>()
            .ConfigureLogging((hostingContext, logging) => { logging.ClearProviders(); })
            .UseUrls(address);

        if (ConfigManager.Config.HttpServer.UseSSL)
            b.UseKestrel(options =>
            {
                options.Listen(IPAddress.Any, port, listenOptions =>
                {
                    listenOptions.UseHttps(
                        ConfigManager.Config.KeyStore.KeyStorePath,
                        ConfigManager.Config.KeyStore.KeyStorePassword
                    );
                });
            });

        return b.Build();
    }
}

public class Startup
{
    /// <summary>
    /// 配置 <c>Services</c>。
    /// </summary>
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll",
                builder =>
                {
                    builder.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader();
                });
        });

        services.AddControllers();
    }

    /// <summary>
    /// 配置 Web 请求管线、中间件与控制器路由。
    /// </summary>
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment()) app.UseDeveloperExceptionPage();

        app.Use(async (context, next) =>
        {
            using var buffer = new MemoryStream();
            var request = context.Request;
            var response = context.Response;

            var bodyStream = response.Body;
            response.Body = buffer;

            await next.Invoke();
            buffer.Position = 0;
            context.Response.Headers["Content-Length"] = (response.ContentLength ?? buffer.Length).ToString();
            context.Response.Headers.Remove("Transfer-Encoding");
            await buffer.CopyToAsync(bodyStream);
        });

        app.UseHttpsRedirection();

        app.UseRouting();

        app.UseCors("AllowAll");

        app.UseAuthorization();

        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
    }
}