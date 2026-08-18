using System.Buffers.Binary;
using EggLink.DanhengServer.Proto;
using EggLink.DanhengServer.Proto.ServerSide;
using Newtonsoft.Json;

namespace EggLink.DanhengServer.Util;

public static class Extensions
{
    /// <summary>
    /// 将当前对象转换为 <c>Position</c>。
    /// </summary>
    public static Position ToPosition(this Vector vector)
    {
        return new Position
        {
            X = vector.X,
            Y = vector.Y,
            Z = vector.Z
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>Position</c>。
    /// </summary>
    public static Position ToPosition(this Vector3Pb vector)
    {
        return new Position
        {
            X = vector.X,
            Y = vector.Y,
            Z = vector.Z
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>Vector</c>。
    /// </summary>
    public static Vector ToVector(this Position position)
    {
        return new Vector
        {
            X = position.X,
            Y = position.Y,
            Z = position.Z
        };
    }

    /// <summary>
    /// 将当前对象转换为 <c>Vector3Pb</c>。
    /// </summary>
    public static Vector3Pb ToVector3Pb(this Position position)
    {
        return new Vector3Pb
        {
            X = position.X,
            Y = position.Y,
            Z = position.Z
        };
    }

    /// <summary>
    /// 随机生成或选择 <c>Element</c>。
    /// </summary>
    public static T RandomElement<T>(this List<T> values)
    {
        var index = new Random().Next(values.Count);
        return values[index];
    }

    /// <summary>
    /// 创建当前对象的独立副本。
    /// </summary>
    public static ICollection<T> Clone<T>(this ICollection<T> values)
    {
        List<T> list = [.. values];

        return list;
    }

    /// <summary>
    /// 随机生成或选择 <c>Int</c>。
    /// </summary>
    public static int RandomInt(int from, int to)
    {
        return new Random().Next(from, to);
    }

    /// <summary>
    /// 安全地执行 <c>Add</c>。
    /// </summary>
    public static void SafeAdd<T>(this List<T> list, T item)
    {
        if (!list.Contains(item)) list.Add(item);
    }

    /// <summary>
    /// 安全地执行 <c>AddRange</c>。
    /// </summary>
    public static void SafeAddRange<T>(this List<T> list, List<T> item)
    {
        foreach (var i in item) list.SafeAdd(i);
    }

    /// <summary>
    /// 获取 <c>UnixSec</c>。
    /// </summary>
    public static long GetUnixSec()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }

    /// <summary>
    /// 将当前对象转换为 <c>UnixSec</c>。
    /// </summary>
    public static long ToUnixSec(this DateTime dt)
    {
        return new DateTimeOffset(dt).ToUnixTimeSeconds();
    }

    /// <summary>
    /// 获取 <c>UnixMs</c>。
    /// </summary>
    public static long GetUnixMs()
    {
        return DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }

    /// <summary>
    /// 将当前对象转换为 <c>ArrayString</c>。
    /// </summary>
    public static string ToArrayString<T>(this List<T> list)
    {
        return list.JoinFormat(", ", "");
    }

    /// <summary>
    /// 将当前对象转换为 <c>JsonString</c>。
    /// </summary>
    public static string ToJsonString<TK, TV>(this Dictionary<TK, TV> dic) where TK : notnull
    {
        return JsonConvert.SerializeObject(dic);
    }

    #region Kcp Utils

    /// <summary>
    /// 拼接 <c>Format</c>。
    /// </summary>
    public static string JoinFormat<T>(this IEnumerable<T> list, string separator,
        string formatString)
    {
        formatString = string.IsNullOrWhiteSpace(formatString) ? "{0}" : formatString;
        return string.Join(separator,
            list.Select(item => string.Format(formatString, item)));
    }

    /// <summary>
    /// 写入 <c>ConvID</c>。
    /// </summary>
    public static void WriteConvID(this BinaryWriter bw, long convId)
    {
        //bw.Write(convId);
        bw.Write((int)(convId >> 32));
        bw.Write((int)(convId & 0xFFFFFFFF));
    }

    /// <summary>
    /// 获取 <c>NextAvailableIndex</c>。
    /// </summary>
    public static long GetNextAvailableIndex<T>(this SortedList<long, T> sortedList)
    {
        long key = 1;
        long count = sortedList.Count;
        long counter = 0;
        do
        {
            if (count == 0) break;
            var nextKeyInList = sortedList.Keys.ElementAt((Index)counter++);
            if (key != nextKeyInList) break;
            key = nextKeyInList + 1;
        } while (count != 1 && counter != count && key == sortedList.Keys.ElementAt((Index)counter));

        return key;
    }

    /// <summary>
    /// 添加 <c>Next</c>。
    /// </summary>
    public static long AddNext<T>(this SortedList<long, T> sortedList, T item)
    {
        var key = sortedList.GetNextAvailableIndex();
        sortedList.Add(key, item);
        return key;
    }

    /// <summary>
    /// 读取 <c>Int32BE</c>。
    /// </summary>
    public static int ReadInt32BE(this BinaryReader br)
    {
        return BinaryPrimitives.ReadInt32BigEndian(br.ReadBytes(sizeof(int)));
    }

    /// <summary>
    /// 读取 <c>UInt32BE</c>。
    /// </summary>
    public static uint ReadUInt32BE(this BinaryReader br)
    {
        return BinaryPrimitives.ReadUInt32BigEndian(br.ReadBytes(sizeof(uint)));
    }

    /// <summary>
    /// 读取 <c>UInt16BE</c>。
    /// </summary>
    public static ushort ReadUInt16BE(this BinaryReader br)
    {
        return BinaryPrimitives.ReadUInt16BigEndian(br.ReadBytes(sizeof(ushort)));
    }

    /// <summary>
    /// 写入 <c>UInt16BE</c>。
    /// </summary>
    public static void WriteUInt16BE(this BinaryWriter bw, ushort value)
    {
        Span<byte> data = stackalloc byte[sizeof(ushort)];
        BinaryPrimitives.WriteUInt16BigEndian(data, value);
        bw.Write(data);
    }

    /// <summary>
    /// 写入 <c>Int32BE</c>。
    /// </summary>
    public static void WriteInt32BE(this BinaryWriter bw, int value)
    {
        Span<byte> data = stackalloc byte[sizeof(int)];
        BinaryPrimitives.WriteInt32BigEndian(data, value);
        bw.Write(data);
    }

    /// <summary>
    /// 写入 <c>UInt32BE</c>。
    /// </summary>
    public static void WriteUInt32BE(this BinaryWriter bw, uint value)
    {
        Span<byte> data = stackalloc byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32BigEndian(data, value);
        bw.Write(data);
    }

    /// <summary>
    /// 写入 <c>UInt64BE</c>。
    /// </summary>
    public static void WriteUInt64BE(this BinaryWriter bw, ulong value)
    {
        Span<byte> data = stackalloc byte[sizeof(ulong)];
        BinaryPrimitives.WriteUInt64BigEndian(data, value);
        bw.Write(data);
    }

    #endregion
}