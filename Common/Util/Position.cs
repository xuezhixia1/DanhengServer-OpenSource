using EggLink.DanhengServer.Proto;

namespace EggLink.DanhengServer.Util;

public class Position
{
    /// <summary>
    /// 初始化 <c>Position</c> 实例。
    /// </summary>
    public Position(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>
    /// 初始化 <c>Position</c> 实例。
    /// </summary>
    public Position(Vector vector)
    {
        X = vector.X;
        Y = vector.Y;
        Z = vector.Z;
    }

    /// <summary>
    /// 初始化 <c>Position</c> 实例。
    /// </summary>
    public Position()
    {
        X = 0;
        Y = 0;
        Z = 0;
    }

    /// <summary>
    /// 初始化 <c>Position</c> 实例。
    /// </summary>
    public Position(Position position)
    {
        X = position.X;
        Y = position.Y;
        Z = position.Z;
    }

    public int X { get; set; }
    public int Y { get; set; }
    public int Z { get; set; }

    /// <summary>
    /// 设置当前对象的数据。
    /// </summary>
    public void Set(int x, int y, int z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    /// <summary>
    /// 设置当前对象的数据。
    /// </summary>
    public void Set(Position position)
    {
        X = position.X;
        Y = position.Y;
        Z = position.Z;
    }

    /// <summary>
    /// 设置当前对象的数据。
    /// </summary>
    public void Set(Vector vector)
    {
        X = vector.X;
        Y = vector.Y;
        Z = vector.Z;
    }

    /// <summary>
    /// 添加指定数据。
    /// </summary>
    public void Add(int x, int y, int z)
    {
        X += x;
        Y += y;
        Z += z;
    }

    /// <summary>
    /// 添加指定数据。
    /// </summary>
    public void Add(Position position)
    {
        X += position.X;
        Y += position.Y;
        Z += position.Z;
    }

    /// <summary>
    /// 执行减法运算。
    /// </summary>
    public void Sub(int x, int y, int z)
    {
        X -= x;
        Y -= y;
        Z -= z;
    }

    /// <summary>
    /// 执行减法运算。
    /// </summary>
    public void Sub(Position position)
    {
        X -= position.X;
        Y -= position.Y;
        Z -= position.Z;
    }

    /// <summary>
    /// 执行乘法运算。
    /// </summary>
    public void Mul(int x, int y, int z)
    {
        X *= x;
        Y *= y;
        Z *= z;
    }

    /// <summary>
    /// 执行乘法运算。
    /// </summary>
    public void Mul(Position position)
    {
        X *= position.X;
        Y *= position.Y;
        Z *= position.Z;
    }

    /// <summary>
    /// 执行除法运算。
    /// </summary>
    public void Div(int x, int y, int z)
    {
        X /= x;
        Y /= y;
        Z /= z;
    }

    /// <summary>
    /// 执行除法运算。
    /// </summary>
    public void Div(Position position)
    {
        X /= position.X;
        Y /= position.Y;
        Z /= position.Z;
    }

    /// <summary>
    /// 将当前对象转换为 <c>Proto</c>。
    /// </summary>
    public Vector ToProto()
    {
        return new Vector
        {
            X = X,
            Y = Y,
            Z = Z
        };
    }

    /// <summary>
    /// 获取 <c>Fast2dDist</c>。
    /// </summary>
    public long GetFast2dDist(Position pos)
    {
        long x = X - pos.X;
        long z = Z - pos.Z;
        return x * x + z * z;
    }
}