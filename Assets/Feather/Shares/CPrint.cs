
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

    public static void Ready(Object where)
    {
        string objName = where != null ? where.name : "Unknown Object";

        Debug.Log($"[<color=#00FF00>{objName}</color>] is ready.", where);
    }
    
    public static void Ready(string str)
    {
        Debug.Log($"[<color=#00FF00>{str}</color>] is ready.");
    }
    
    public static void NotReady(Object where)
    {
        string objName = where != null ? where.name : "Unknown Object";

        Debug.Log($"[<color=#FFFF00>{objName}</color>] is not ready.",where);
    }

    public static void NotReady(string str)
    {
        Debug.Log($"[<color=#FFFF00>{str}</color>] is not ready.");
    }

    public static void InputItem(string str)
    {
        Debug.Log($"Item: [<color=#00FF00>{str}</color>], Input succeed.");
    }

    public static void OutputItem(string str)
    {
        Debug.Log($"Item: [<color=#00FF00>{str}</color>], Output succeed.");
    }

    public static void Find(string str)
    {
        Debug.Log($"[<color=#00FF00>{str}</color>] found.");
    }

    public static void NotFind(string str)
    {
        Debug.Log($"[<color=#FFFF00>{str}</color>] not found.");
    }
}
