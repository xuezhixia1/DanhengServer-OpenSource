namespace EggLink.DanhengServer.Util;

/// <summary>
///     A list that can be used to randomly select an element with a certain weight from it.
/// </summary>
/// <typeparam name="T"></typeparam>
public class RandomList<T>
{
    private readonly List<T> _list = [];

    /// <summary>
    /// 初始化 <c>RandomList</c> 实例。
    /// </summary>
    public RandomList()
    {
    }

    /// <summary>
    /// 初始化 <c>RandomList</c> 实例。
    /// </summary>
    public RandomList(IEnumerable<T> collection)
    {
        _list.AddRange(collection);
    }

    /// <summary>
    /// 添加指定数据。
    /// </summary>
    public void Add(T item, int weight)
    {
        for (var i = 0; i < weight; i++) _list.Add(item);
    }

    /// <summary>
    /// 移除指定数据。
    /// </summary>
    public void Remove(T item)
    {
        var temp = _list.Clone().ToList();
        _list.Clear();
        foreach (var i in temp)
            if (i?.Equals(item) == false)
                _list.Add(i);
    }

    /// <summary>
    /// 添加 <c>Range</c>。
    /// </summary>
    public void AddRange(IEnumerable<T> collection, IEnumerable<int> weights)
    {
        var list = collection.ToList();
        for (var i = 0; i < list.Count; i++) Add(list[i], weights.ElementAt(i));
    }

    /// <summary>
    /// 获取 <c>Random</c>。
    /// </summary>
    public T? GetRandom()
    {
        if (_list.Count == 0) return default;
        return _list[Random.Shared.Next(_list.Count)];
    }

    /// <summary>
    /// 清空当前数据。
    /// </summary>
    public void Clear()
    {
        _list.Clear();
    }

    /// <summary>
    /// 获取 <c>Count</c>。
    /// </summary>
    public int GetCount()
    {
        return _list.Count;
    }
}