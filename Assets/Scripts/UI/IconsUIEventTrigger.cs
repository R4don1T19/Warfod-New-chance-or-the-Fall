using System;
using UnityEngine;

public static class IconsUIEventTrigger
{
    public static event Action<string, string> GetIconUI;

    public static void OnChangeIconUI(string zoneID, string iconType)
    {
        GetIconUI?.Invoke(zoneID, iconType);
    }
}