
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

    public static void NullMessage(GameObject where, string str = "")
    {
        string text = where.name + (str != "" ? ": " + str : "");

        Debug.LogError($"[<b><color=#FFFF00>{text}</color></b>] : Null Find.");
    }
}
