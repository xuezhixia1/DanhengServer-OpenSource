using EggLink.DanhengServer.Util;
using Newtonsoft.Json;
using SqlSugar;

namespace EggLink.DanhengServer.Database;

public class CustomSerializeService : ISerializeService
{
    private readonly JsonSerializerSettings _jsonSettings;

    /// <summary>
    /// 初始化 <c>CustomSerializeService</c> 实例。
    /// </summary>
    public CustomSerializeService()
    {
        _jsonSettings = new JsonSerializerSettings
        {
            DefaultValueHandling = DefaultValueHandling.Ignore, // ignore default values
            ObjectCreationHandling = ObjectCreationHandling.Replace
        };
    }

    /// <summary>
    /// 序列化 <c>Object</c>。
    /// </summary>
    public string SerializeObject(object value)
    {
        return JsonConvert.SerializeObject(value, _jsonSettings);
    }

    /// <summary>
    /// 反序列化 <c>Object</c>。
    /// </summary>
    public T DeserializeObject<T>(string value)
    {
        try
        {
            var clazz = JsonConvert.DeserializeObject<T>(value)!;
            return clazz;
        }
        catch
        {
            // try to create empty instance
            try
            {
                Logger.GetByClassName().Warn("Error occured when load database, resetting the mistake value");
                var inst = Activator.CreateInstance<T>();
                return inst;
            }
            catch
            {
                return default!;
            }
        }
    }

    /// <summary>
    /// 使用数据库的 JSON 设置序列化指定对象。
    /// </summary>
    public string SugarSerializeObject(object value)
    {
        return JsonConvert.SerializeObject(value, _jsonSettings);
    }
}