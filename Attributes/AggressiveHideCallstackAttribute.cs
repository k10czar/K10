using System;
using System.Diagnostics;

namespace Rogue.Helpers
{
    /// <summary>
    /// Same as UnityEngine.HideInCallstack, but only when DEBUG_HIDE_CALLSTACK is defined.
    /// Unity.K10.CodeGen's AggressiveHideCallstackILPostProcessor adds the real HideInCallstack to the marked methods.
    /// </summary>
    [Conditional("DEBUG_HIDE_CALLSTACK"), AttributeUsage(AttributeTargets.Method)]
    public sealed class AggressiveHideCallstackAttribute : Attribute
    {
        public const string DefineSymbol = "DEBUG_HIDE_CALLSTACK";
    }
}