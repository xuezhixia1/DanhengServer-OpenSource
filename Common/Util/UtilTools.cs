using System.Globalization;
using EggLink.DanhengServer.Enums.Task;

namespace EggLink.DanhengServer.Util;

public static class UtilTools
{
    /// <summary>
    /// 获取 <c>CurrentLanguage</c>。
    /// </summary>
    public static string GetCurrentLanguage()
    {
        var uiCulture = CultureInfo.CurrentUICulture;
        return uiCulture.Name switch
        {
            "zh-CN" => "CHS",
            "zh-TW" => "CHT",
            "ja-JP" => "JP",
            _ => "EN"
        };
    }

    /// <summary>
    /// 检查 <c>And</c> 是否满足要求。
    /// </summary>
    public static bool CheckAnd(List<Func<bool>> actions, bool defaultValue = true)
    {
        if (actions.Count == 0) return defaultValue;

        foreach (var action in actions)
            try
            {
                var returnValue = action.Invoke();
                if (!returnValue) return false;
            }
            catch
            {
                // ignored
            }

        return true;
    }

    /// <summary>
    /// 检查 <c>Or</c> 是否满足要求。
    /// </summary>
    public static bool CheckOr(List<Func<bool>> actions, bool defaultValue = false)
    {
        if (actions.Count == 0) return defaultValue;
        foreach (var action in actions)
            try
            {
                var returnValue = action.Invoke();
                if (returnValue) return true;
            }
            catch
            {
                // ignored
            }

        return false;
    }

    /// <summary>
    /// 比较 <c>NumberByOperationEnum</c>。
    /// </summary>
    public static bool CompareNumberByOperationEnum(int left, int right, CompareTypeEnum operation)
    {
        return operation switch
        {
            CompareTypeEnum.Greater => left > right,
            CompareTypeEnum.GreaterEqual => left >= right,
            CompareTypeEnum.NotEqual => left != right,
            CompareTypeEnum.Equal => left == right,
            CompareTypeEnum.LessEqual => left <= right,
            CompareTypeEnum.Less => left < right,
            _ => false
        };
    }
}