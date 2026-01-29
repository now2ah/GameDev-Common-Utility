using UnityEngine;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace GDC.Utils
{
    public static class Logger
    {
        private const string Prefix = "<color=#FF8C00><b>[GDC]</b></color>";

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void Log(object message)
        {
            Debug.Log($"{Prefix} {message}");
        }

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void LogWarning(object message)
        {
            Debug.LogWarning($"{Prefix} <color=yellow>Warning:</color> {message}");
        }

        [Conditional("UNITY_EDITOR"), Conditional("DEVELOPMENT_BUILD")]
        public static void LogError(object message)
        {
            Debug.LogError($"{Prefix} <color=red>Error:</color> {message}");
        }
    }
}