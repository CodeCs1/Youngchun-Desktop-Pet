using System;
using System.Runtime.InteropServices;

namespace SystemTray;


[StructLayout(LayoutKind.Explicit)]
public struct NotifyData_Extra
{
    [FieldOffset(0)]
    public uint TimeOut;
    [FieldOffset(0)]
    public uint Version;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
public struct NotifyData
{
    public uint Size;
    public IntPtr hWnd;
    public uint id;
    public uint flags;
    public uint callBackMessage;
    public IntPtr IconHandle;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
    public string Tooltip;
    public uint State;
    public uint StateMask;
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
    public string SzInfo;
    public NotifyData_Extra ex;
}


[StructLayout(LayoutKind.Sequential)]
public struct WndClassEx
{
    public uint Size;
    public uint Style;
    public IntPtr WndProc;
    public int ClsExtra;
    public int WndExtra;
    public IntPtr Instance;
    public IntPtr Icon;
    public IntPtr Cursor;
    public IntPtr Background;
    public string MenuName;
    public string ClassName;
    public IntPtr IconSm;
}

[StructLayout(LayoutKind.Sequential)]
public struct Point
{
    public int x;
    public int y;
}

[StructLayout(LayoutKind.Sequential)]
public struct HwndMessage
{
    public IntPtr hwnd;
    public uint message;
    public IntPtr wParam;
    public IntPtr lParam;
    public uint time;
    public Point pt;
}

internal static class Native
{
    public static readonly uint WM_APP = 0x0400;
    public static readonly int GWLP_WNDPROC = -4;
    public const uint WM_TRAYMENU = 0x8100;
    public static readonly uint WM_CONTEXTMENU = 0x7b;
    public static readonly uint NIN_SELECT = WM_APP;
    public static readonly uint NIN_KEYSELECT = WM_APP + 1;
    public static readonly uint WM_LBUTTONUP = 0x0202;
    public static readonly uint WM_RBUTTONUP = 0x0205;

    public const uint WM_CLOSE = 0x0010;

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern bool Shell_NotifyIconW(uint message, ref NotifyData data);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool AppendMenuW(IntPtr menu, uint Flags, nuint ID, string text);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadImageA(IntPtr hInst, string name, uint type, int cx, int cy, uint fuLoad);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr LoadIconA(IntPtr hInst, IntPtr iconName);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern uint RegisterWindowMessageA(string lpString);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr CreateWindowEx(uint exStyle, string className, string windowName, uint style, int x, int y, int width, int height, IntPtr parent, IntPtr menu, IntPtr instance, IntPtr param);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int GetMessage(out HwndMessage msg, IntPtr hWnd, uint filterMin, uint filterMax);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr DispatchMessage(ref HwndMessage msg);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern bool UnregisterClassA(string className, IntPtr Instance);
    [DllImport("user32.dll")] public static extern IntPtr DefWindowProcW(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool PostMessageA (IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern ushort RegisterClassExA(ref WndClassEx ex);
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out Point point);
    [DllImport("user32.dll")]
    public static extern int TrackPopupMenuEx(
        IntPtr hMenu,
        uint flags,
        int x,
        int y,
        IntPtr hWnd,
        IntPtr lptpm
    );
    [DllImport("user32.dll")] public static extern bool DestroyMenu(IntPtr hMenu);
    [DllImport("user32.dll")] public static extern bool DestroyWindow(IntPtr hWnd);
    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(
        IntPtr hWnd,
        uint msg,
        IntPtr wParam,
        IntPtr lParam
    );
    [DllImport("user32.dll")] public static extern bool EndMenu();

    [DllImport("user32.dll", SetLastError = true)] public static extern IntPtr SetWindowLongPtrA(IntPtr hWnd, int index, IntPtr dwNewLong);
    [DllImport("user32.dll")] public static extern IntPtr SetWindowLongPtrW(IntPtr hWnd, int Index, IntPtr newLong);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr hWnd);
    [DllImport("user32.dll")] public static extern IntPtr CreatePopupMenu();
    [DllImport("user32.dll")] public static extern IntPtr CallWindowProcA(IntPtr lpPrevWndFunc, IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] public static extern bool TranslateMessage(ref HwndMessage msg);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr GetModuleHandleA(string moduleName);


}

internal static class UxTheme {
    [DllImport("uxtheme.dll", EntryPoint = "#104")] public static extern void RefreshImmersiveColorPolicyState();
    [DllImport("uxtheme.dll", EntryPoint = "#135")] public static extern int SetPreferredAppMode(int mode);
    [DllImport("uxtheme.dll", EntryPoint = "#136")] public static extern void FlushMenuThemes();
}
