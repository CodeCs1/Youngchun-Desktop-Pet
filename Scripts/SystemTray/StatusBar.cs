/* I hate when Godot 4.2.1 doesn't support StatusIndicator */
/* And force to use Win32 API instead :( */

using Godot;
using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace SystemTray;

[GlobalClass]
public partial class StatusBar : Node
{
    public enum Theme
    {
        System = 1,
        Light = 3,
        Dark = 2
    }
    [Signal] public delegate void ItemSelectedEventHandler(int index);
    [Export] public string ToolTip { get; set; }
    [Export] public string[] Items { get; set; }
    [Export] public Theme MenuTheme { get; set; } = Theme.System;

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr lParam, IntPtr wParam);


    private Thread thread;
    private string[] items;
    private string tooltip;
    private Theme theme;
    private WndProc wndProc;
    private readonly ManualResetEventSlim ready=new();
    private IntPtr _trayWindow;
    private readonly IntPtr _godot_hWnd = new(DisplayServer.WindowGetNativeHandle(DisplayServer.HandleType.WindowHandle));
    private uint _taskBar;

    public override void _Ready()
    {
        if (!OperatingSystem.IsWindows())
        {
            GD.PushWarning($"This only work on Windows only, {OS.GetName()} not supported yet!");
            return;
        }

        items = Items;
        tooltip = ToolTip.Length > 127 ? ToolTip[..127] : ToolTip;
        theme = MenuTheme;

        thread = new(GetTray)
        {
            IsBackground = true,
            Name = "SysTrayMenu"
        };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
    }
    public override void _ExitTree() {

        if (thread == null) return;

        ready.Wait();
        Native.PostMessageA(
            _trayWindow,
            Native.WM_CLOSE,
            IntPtr.Zero,
            IntPtr.Zero
        );
        thread.Join();
        thread = null;
        ready.Set();

    }
    private IntPtr WindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == _taskBar)
        {
            var task_bar = new NotifyData
            {
                flags = 0x01 | 0x02 | 0x04,
                callBackMessage = Native.WM_TRAYMENU,
                IconHandle = Native.LoadIconA(IntPtr.Zero, new(32512)),
                Tooltip = tooltip,
                Size = (uint)Marshal.SizeOf<NotifyData>(),
                hWnd = _trayWindow,
                id = 1
            };
            Native.Shell_NotifyIconW(0, ref task_bar);
            return IntPtr.Zero;
        }
        switch (msg)
        {
            case Native.WM_CLOSE:
                Native.EndMenu();
                Native.DestroyWindow(hWnd);
                return IntPtr.Zero;
            case Native.WM_TRAYMENU:
                uint ev = (uint)lParam.ToInt64();
                if (ev == Native.WM_RBUTTONUP) ShowMenu();
                return IntPtr.Zero;
            default:break;
        }
        return Native.DefWindowProcW(hWnd, msg, wParam, lParam);
    }
    private void ShowMenu() {
        IntPtr menu = Native.CreatePopupMenu();
        for (int i = 0; i < Items.Length; i++)
        {
            if (Items[i] == "-") Native.AppendMenuW(menu, 0x800, 0, null);
            else Native.AppendMenuW(menu, 0, (nuint)(i + 1), items[i]);
        }

        Native.GetCursorPos(out Point pos);
        Native.SetForegroundWindow(_trayWindow);


        int id = Native.TrackPopupMenuEx(
            menu,
            0x02 | 0x0100,
            pos.x,
            pos.y,
            _trayWindow,
            IntPtr.Zero
        );

        Native.PostMessageA(_trayWindow, 0, IntPtr.Zero, IntPtr.Zero);
        Native.DestroyMenu(menu);
        if (id > 0)
            CallDeferred(OptionButton.SignalName.ItemSelected, id - 1);
    }

    private void GetTray()
    {
        string className = $"GodotTray_{Guid.NewGuid():N}";
        IntPtr instance = Native.GetModuleHandleA(null);
        wndProc = WindowProc;

        var winClass = new WndClassEx()
        {
            Size = (uint)Marshal.SizeOf<WndClassEx>(),
            WndProc = Marshal.GetFunctionPointerForDelegate(wndProc),
            Instance = instance,
            ClassName = className
        };


        ApplyTheme();
        Native.RegisterClassExA(ref winClass);
        _trayWindow =
            Native.CreateWindowEx(0x80, className, "", 0, 0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, instance, IntPtr.Zero);
        _taskBar = Native.RegisterWindowMessageA("TaskbarCreated");

        IntPtr appIcon = Native.SendMessage(
            _godot_hWnd,
            0x007F,
            IntPtr.Zero,
            IntPtr.Zero
        );


        var task_bar = new NotifyData
        {
            flags = 0x01 | 0x02 | 0x04,
            callBackMessage = Native.WM_TRAYMENU,
            IconHandle = appIcon != IntPtr.Zero ? appIcon : Native.LoadIconA(IntPtr.Zero,new(32512)),
            Tooltip = tooltip,
            Size = (uint)Marshal.SizeOf<NotifyData>(),
            hWnd = _trayWindow,
            id = 1
        };
        Native.Shell_NotifyIconW(0, ref task_bar);


        ready.Set();

        while (Native.GetMessage(out HwndMessage message, IntPtr.Zero, 0, 0) > 0)
        {
            Native.TranslateMessage(ref message);
            Native.DispatchMessage(ref message);
        }
        Native.UnregisterClassA(className, instance);
    }
    private void ApplyTheme()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(10, 0, 18362)) return;
        var _ = UxTheme.SetPreferredAppMode((int)theme);
        UxTheme.RefreshImmersiveColorPolicyState();
        UxTheme.FlushMenuThemes();
    }
}
