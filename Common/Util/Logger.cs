using System.Diagnostics;
using Spectre.Console;

namespace EggLink.DanhengServer.Util;

public class Logger(string moduleName)
{
    private static FileInfo? _logFile;
    private static FileInfo? _debugLogFile;
    private static readonly object Lock = new();

    /// <summary>
    /// 按指定级别写入日志。
    /// </summary>
    public void Log(string message, LoggerLevel level)
    {
        lock (Lock)
        {
            var savedInput = IConsole.Input.ToList(); // Copy
            IConsole.RedrawInput("", false);
            AnsiConsole.Write(new Markup($"[[[bold deepskyblue3_1]{DateTime.Now:HH:mm:ss}[/]]] " +
                                         $"[[[gray]{moduleName}[/]]] [[[{(ConsoleColor)level}]{level}[/]]] {message.Replace("[", "[[").Replace("]", "]]")}\n"));

            IConsole.RedrawInput(savedInput);

            var logMessage = $"[{DateTime.Now:HH:mm:ss}] [{moduleName}] [{level}] {message}";
            PluginEventCommon.InvokeOnConsoleLog(logMessage);

            if (level == LoggerLevel.DEBUG)
            {
                WriteToDebugFile(logMessage);
                return;
            }

            WriteToDebugFile(logMessage);
            WriteToFile(logMessage);
        }
    }

    /// <summary>
    /// 写入信息级别日志。
    /// </summary>
    public void Info(string message, Exception? e = null)
    {
        Log(message, LoggerLevel.INFO);
        if (e != null)
        {
            Log(e.Message, LoggerLevel.INFO);
            Log(e.StackTrace!, LoggerLevel.INFO);
        }
    }

    /// <summary>
    /// 写入警告级别日志。
    /// </summary>
    public void Warn(string message, Exception? e = null)
    {
        Log(message, LoggerLevel.WARN);
        if (e != null)
        {
            Log(e.Message, LoggerLevel.WARN);
            Log(e.StackTrace!, LoggerLevel.WARN);
        }
    }

    /// <summary>
    /// 写入错误级别日志。
    /// </summary>
    public void Error(string message, Exception? e = null)
    {
        Log(message, LoggerLevel.ERROR);
        if (e != null)
        {
            Log(e.Message, LoggerLevel.ERROR);
            Log(e.StackTrace!, LoggerLevel.ERROR);
        }
    }

    /// <summary>
    /// 写入致命错误日志。
    /// </summary>
    public void Fatal(string message, Exception? e = null)
    {
        Log(message, LoggerLevel.FATAL);
        if (e != null)
        {
            Log(e.Message, LoggerLevel.FATAL);
            Log(e.StackTrace!, LoggerLevel.FATAL);
        }
    }

    /// <summary>
    /// 写入调试级别日志。
    /// </summary>
    public void Debug(string message, Exception? e = null)
    {
        Log(message, LoggerLevel.DEBUG);
        if (e != null)
        {
            Log(e.Message, LoggerLevel.DEBUG);
            Log(e.StackTrace!, LoggerLevel.DEBUG);
        }
    }

    /// <summary>
    /// 设置 <c>LogFile</c>。
    /// </summary>
    public static void SetLogFile(FileInfo file)
    {
        _logFile = file;
    }

    /// <summary>
    /// 设置 <c>DebugLogFile</c>。
    /// </summary>
    public static void SetDebugLogFile(FileInfo file)
    {
        _debugLogFile = file;
    }

    /// <summary>
    /// 写入 <c>ToFile</c>。
    /// </summary>
    public static void WriteToFile(string message)
    {
        try
        {
            if (_logFile == null) throw new Exception("LogFile is not set");
            using var sw = _logFile.AppendText();
            sw.WriteLine(message);
        }
        catch
        {
        }
    }

    /// <summary>
    /// 写入 <c>ToDebugFile</c>。
    /// </summary>
    public static void WriteToDebugFile(string message)
    {
        try
        {
            if (_debugLogFile == null) throw new Exception("DebugLogFile is not set");
            using var sw = _debugLogFile.AppendText();
            sw.WriteLine(message);
        }
        catch
        {
        }
    }

    /// <summary>
    /// 获取 <c>ByClassName</c>。
    /// </summary>
    public static Logger GetByClassName()
    {
        return new Logger(new StackTrace().GetFrame(1)?.GetMethod()?.ReflectedType?.Name ?? "");
    }
}

public enum LoggerLevel
{
    INFO = ConsoleColor.Cyan,
    WARN = ConsoleColor.Yellow,
    ERROR = ConsoleColor.Red,
    FATAL = ConsoleColor.DarkRed,
    DEBUG = ConsoleColor.Blue
}