using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// K10's own measures in Unity Health Metrics (https://github.com/k10czar/UnityHealthMetrics), compiled only with both
/// HEALTH_METRICS (that library is in the project and measuring) and CODE_METRICS (K10 measures itself):
/// FrameTimingDebug's tags become probes ("K10.tag") and CodeMetrics' measures become events.
/// </summary>
static class K10HealthMetrics
{
    const string PREFIX = "K10.";

    static readonly Dictionary<string, HealthMetrics.Probe> probes = new();
    static readonly HashSet<string> open = new();

    [RuntimeInitializeOnLoadMethod( RuntimeInitializeLoadType.BeforeSceneLoad )]
    static void Install()
    {
        open.Clear();
        FrameTimingDebug.Started -= Begin;
        FrameTimingDebug.Started += Begin;
        FrameTimingDebug.Ended -= End;
        FrameTimingDebug.Ended += End;
        CodeMetrics.Measured -= Record;
        CodeMetrics.Measured += Record;
    }

    static void Begin( string tag )
    {
        if( !probes.TryGetValue( tag, out var probe ) ) probes.Add( tag, probe = new HealthMetrics.Probe( PREFIX + tag ) );
        open.Add( tag );
        probe.Begin();
    }

    // an end without its start is ignored, as FrameTimingDebug does
    static void End( string tag )
    {
        if( open.Remove( tag ) ) probes[tag].End();
    }

    static void Record( string code, double ms ) => HealthMetrics.Record( PREFIX + code, ms );
}
