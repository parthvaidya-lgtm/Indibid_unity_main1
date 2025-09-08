using System;
using UnityEngine;

namespace IndibidSdk.Runtime.Utilities
{
    [Flags]
    public enum LogLevel
    {
        None = 0,
        Error = 1,
        Warning = 2,
        Debug = 4
    }
    
    public static class IBDebug
    {
        public static Action<string> Log = Debug.Log;
        public static Action<string, UnityEngine.Object> LogCtx = LogContext;
        public static Action<string> LogWarning = Debug.LogWarning;
        public static Action<string, UnityEngine.Object> LogWarningCtx = LogWarningContext;
        public static Action<string> LogError = Debug.LogError;
        public static Action<string, UnityEngine.Object> LogErrorCtx = LogErrorContext;

        public static void SetLogFlags(LogLevel level)
        {
            Log = level.HasFlag(LogLevel.Debug) ? Debug.Log : _ => { };
            LogCtx = level.HasFlag(LogLevel.Debug) ? LogContext : (_, _) => { };
            
            LogWarning = level.HasFlag(LogLevel.Warning) ? Debug.LogWarning : _ => { };
            LogWarningCtx = level.HasFlag(LogLevel.Warning) ? LogWarningContext : (_, _) => { };
            
            LogError = level.HasFlag(LogLevel.Error) ? Debug.LogError : _ => { };
            LogErrorCtx = level.HasFlag(LogLevel.Error) ? LogErrorContext : (_, _) => { };
        }

        private static void LogContext(string message, UnityEngine.Object obj)
        {
            Debug.Log($"{GetCtxName(obj)}: {message}", obj);
        }
        
        private static void LogWarningContext(string message, UnityEngine.Object obj)
        {
            Debug.LogWarning($"{GetCtxName(obj)}: {message}", obj);
        }
        
        private static void LogErrorContext(string message, UnityEngine.Object obj)
        {
            Debug.LogError($"{GetCtxName(obj)}: {message}", obj);
        }

        private static string GetCtxName(UnityEngine.Object obj)
        {
            return obj == null ? "Logger" : obj.GetType().Name;
        }
    }
}