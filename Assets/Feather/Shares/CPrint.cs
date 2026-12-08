
using System.Runtime.CompilerServices;
using UnityEngine;

public static class CPrint
{
    public static void Log(string str)
    {
        Debug.Log(str);
    }

    public static void Warn(string str)
    {
        Debug.LogWarning(str);
    }

    public static void Error(string str)
    {
        Debug.LogError(str);
    }

    public static void NullMessage(Object where, [CallerMemberName] string str = null)
    {
        string objName = where != null ? where.name : "Unknown Object";

        string text = objName + (!string.IsNullOrEmpty(str) ? ": " + str : "");

        Debug.LogError($"[<b><color=#FFFF00>{text}</color></b>] : Null Find.", where);
    }

    public static void InvalidData(Object where, [CallerMemberName] string str = null)
    {
        string objName = where != null ? where.name : "Unknown Object";

        string text = objName + (!string.IsNullOrEmpty(str) ? ": " + str : "");

        Debug.LogWarning($"[<b><color=#FFFF00>{text}</color></b>] : Invalid Data.", where);
    }

    public static void CancleToken(Object where, string why, [CallerMemberName] string str = null)
    {
        string objName = where != null ? where.name : "Unknown Object";

        string text = objName + (!string.IsNullOrEmpty(str) ? ": " + str : "");

        Debug.LogWarning($"[<b><color=#FFFF00>{text}</color></b>] : {why}", where);
    }
}
