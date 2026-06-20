using System.Runtime.InteropServices;
using UnityEngine;

namespace DumbassBenkyou
{
    public static class WindowsWindowController
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        [DllImport("user32.dll")] private static extern System.IntPtr GetActiveWindow();
        [DllImport("user32.dll")] private static extern bool ShowWindow(System.IntPtr window, int command);
#endif
        public static void ApplyStartMinimized()
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            if (SaveManager.Instance.Data.settings.startMinimized) ShowWindow(GetActiveWindow(), 6);
#endif
        }
    }
}

