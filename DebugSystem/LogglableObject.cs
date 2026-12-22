using System.Collections.Generic;
using System.Diagnostics;
using Rogue.KeyZSystem;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace K10.DebugSystem
{
    [NoAutoStaticsCleanup]
    public static class LoggableDefaults
    {
        public static readonly IKeyZBoundObj[] NullOwners = { null };
    }

    public interface ILoggableBase
    {
        IReadOnlyList<IKeyZBoundObj> LogOwners => LoggableDefaults.NullOwners;
        Object MainLogOwner => LogOwners[0]?.SourceObj;
    }

    public interface ILoggable<T> : ILoggableBase
        where T : DebugCategory, new() {}

    public static class LoggableTargetExtensions
    {
        #region Logs

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void Log<T>(this ILoggable<T> obj, string message) where T : DebugCategory, new()
        {
            K10Log<T>.Log(LogSeverity.Info, message, false, obj.MainLogOwner, obj.LogOwners);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void Log<T>(this ILoggable<T> obj, string message, Object consoleTarget) where T : DebugCategory, new()
        {
            K10Log<T>.Log(LogSeverity.Info, message, false, consoleTarget, obj.LogOwners);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void LogVerbose<T>(this ILoggable<T> obj, string message, bool isVerbose = true) where T : DebugCategory, new()
        {
            K10Log<T>.Log(LogSeverity.Warning, message, isVerbose, obj.MainLogOwner, obj.LogOwners);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void LogVerbose<T>(this ILoggable<T> obj, string message, Object consoleTarget, bool isVerbose = true) where T : DebugCategory, new()
        {
            K10Log<T>.Log(LogSeverity.Warning, message, isVerbose, consoleTarget, obj.LogOwners);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void LogError<T>(this ILoggable<T> obj, string message) where T : DebugCategory, new()
        {
            K10Log<T>.Log(LogSeverity.Error, message, false, obj.MainLogOwner, obj.LogOwners);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void LogError<T>(this ILoggable<T> obj, string message, Object consoleTarget) where T : DebugCategory, new()
        {
            K10Log<T>.Log(LogSeverity.Error, message, false, consoleTarget, obj.LogOwners);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void LogException<T>(this ILoggable<T> obj, System.Exception exception) where T : DebugCategory, new()
        {
            Debug.LogException(exception, obj.MainLogOwner);
        }

        [HideInCallstack, Conditional(K10Log.ConditionalDirective)]
        public static void AlwaysLog<T>(this ILoggable<T> obj, string message, LogSeverity severity = LogSeverity.Info) where T : DebugCategory, new()
        {
            K10Log<T>.ReallyLog(severity, message, obj.MainLogOwner, obj.LogOwners);
        }

        #endregion

        #region Can Debug

        #if INGAME_DEBUG

        public static bool CanLog<T>(this ILoggable<T> obj, bool verbose = false) where T : DebugCategory, new()
            => K10DebugSystem.CanDebug<T>(verbose) && K10DebugSystem.CheckDebugOwners(obj.LogOwners);

        public static bool CanDebugVisuals<T>(this ILoggable<T> obj) where T : DebugCategory, new()
            => K10DebugSystem.ShowVisuals<T>() && K10DebugSystem.CheckDebugOwners(obj.LogOwners);

        public static bool SkipVisuals<T>(this ILoggable<T> obj) where T : DebugCategory, new()
            => !CanDebugVisuals(obj);

        #else
        public static bool CanLog<T>(this ILoggable<T> obj, bool verbose = false) where T : DebugCategory, new() => false;
        public static bool CanDebugVisuals<T>(this ILoggable<T> obj) where T : DebugCategory, new() => false;
        public static bool SkipVisuals<T>(this ILoggable<T> obj) where T : DebugCategory, new() => false;
        #endif

        public static Color LogColor<T>(this ILoggable<T> obj) where T : DebugCategory, new() => K10Log<T>.Category.Color;

        public static T GetCategory<T>(this ILoggable<T> obj) where T : DebugCategory, new() => K10Log<T>.Category;

        #endregion
    }
}