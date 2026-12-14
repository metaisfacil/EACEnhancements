using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace AudioDataPlugIn
{
    internal static class NativeMethods
    {
        internal delegate bool EnumChildProc(IntPtr hwnd, IntPtr lParam);

        internal const uint TH32CS_SNAPTHREAD = 0x00000004;
        internal static readonly IntPtr InvalidHandleValue = new IntPtr(-1);
        internal const uint MEM_COMMIT = 0x1000;
        internal const uint MEM_RESERVE = 0x2000;
        internal const uint PAGE_READWRITE = 0x04;
        internal const uint PAGE_EXECUTE_READWRITE = 0x40;
        internal const uint WAIT_TIMEOUT = 0x00000102;
        internal const uint QS_ALLINPUT = 0x04FF;
        internal const uint MWMO_INPUTAVAILABLE = 0x0004;
        internal const uint PM_NOREMOVE = 0x0000;
        internal const uint PM_REMOVE = 0x0001;
        internal const uint MF_BYCOMMAND = 0x00000000;
        internal const uint MF_BYPOSITION = 0x00000400;
        internal const uint MF_POPUP = 0x00000010;
        internal const uint MF_SEPARATOR = 0x00000800;
        internal const uint MF_STRING = 0x00000000;
        internal const uint MF_ENABLED = 0x00000000;
        internal const uint MF_GRAYED = 0x00000001;
        internal const uint MF_DISABLED = 0x00000002;
        internal const int WH_GETMESSAGE = 3;
        internal const int WH_CALLWNDPROC = 4;
        internal const uint WM_NULL = 0x0000;
        internal const uint WM_SIZE = 0x0005;
        internal const uint WM_KILLFOCUS = 0x0008;
        internal const uint WM_ENABLE = 0x000A;
        internal const uint WM_SETREDRAW = 0x000B;
        internal const uint WM_CLOSE = 0x0010;
        internal const uint WM_QUIT = 0x0012;
        internal const uint WM_NCDESTROY = 0x0082;
        internal const uint WM_SETTEXT = 0x000C;
        internal const uint WM_PAINT = 0x000F;
        internal const uint WM_ERASEBKGND = 0x0014;
        internal const uint WM_DRAWITEM = 0x002B;
        internal const uint WM_NOTIFY = 0x004E;
        internal const uint WM_GETDLGCODE = 0x0087;
        internal const uint WM_COMMAND = 0x0111;
        internal const uint WM_CTLCOLOREDIT = 0x0133;
        internal const uint WM_SYSCOMMAND = 0x0112;
        internal const uint WM_TIMER = 0x0113;
        internal const uint WM_KEYDOWN = 0x0100;
        internal const uint WM_KEYUP = 0x0101;
        internal const uint WM_SYSKEYDOWN = 0x0104;
        internal const uint WM_CHAR = 0x0102;
        internal const uint WM_IME_COMPOSITION = 0x010F;
        internal const int HTCAPTION = 2;
        internal const int HTSYSMENU = 3;
        internal const int HTVSCROLL = 7;
        internal const int HTMINBUTTON = 8;
        internal const int HTMAXBUTTON = 9;
        internal const int HTCLOSE = 20;
        internal const int HTHELP = 21;
        internal const int DWLP_DLGPROC = 4;
        internal const int GWL_STYLE = -16;
        internal const int WS_MAXIMIZEBOX = 0x00010000;
        internal const int WS_MINIMIZEBOX = 0x00020000;
        internal const int WS_SYSMENU = 0x00080000;
        internal const uint STATE_SYSTEM_UNAVAILABLE = 0x00000001;
        internal const uint STATE_SYSTEM_INVISIBLE = 0x00008000;
        internal const uint WM_CONTEXTMENU = 0x007B;
        internal const uint WM_NCMOUSEMOVE = 0x00A0;
        internal const uint WM_NCLBUTTONDOWN = 0x00A1;
        internal const uint WM_NCLBUTTONUP = 0x00A2;
        internal const uint WM_NCLBUTTONDBLCLK = 0x00A3;
        internal const uint WM_NCRBUTTONDOWN = 0x00A4;
        internal const uint WM_NCRBUTTONUP = 0x00A5;
        internal const uint WM_NCRBUTTONDBLCLK = 0x00A6;
        internal const uint WM_LBUTTONUP = 0x0202;
        internal const uint WM_RBUTTONUP = 0x0205;
        internal const uint WM_MOUSEMOVE = 0x0200;
        internal const uint WM_MBUTTONDBLCLK = 0x0209;
        internal const uint WM_MOUSEHOVER = 0x02A1;
        internal const uint WM_MOUSELEAVE = 0x02A3;
        internal const uint WM_CUT = 0x0300;
        internal const uint WM_PASTE = 0x0302;
        internal const uint WM_CLEAR = 0x0303;
        internal const uint WM_UNDO = 0x0304;
        internal const uint WM_SETFONT = 0x0030;
        internal const uint WM_GETFONT = 0x0031;
        internal const uint EM_SETSEL = 0x00B1;
        internal const uint EM_SETLIMITTEXT = 0x00C5;
        internal const uint EM_GETLIMITTEXT = 0x00D5;
        internal const uint CB_GETCOUNT = 0x0146;
        internal const uint CB_GETCURSEL = 0x0147;
        internal const uint CB_GETLBTEXT = 0x0148;
        internal const uint CB_GETLBTEXTLEN = 0x0149;
        internal const uint CB_SETCURSEL = 0x014E;
        internal const int CBN_SELCHANGE = 1;
        internal const int EN_KILLFOCUS = 0x0200;
        internal const int EN_CHANGE = 0x0300;
        internal const uint SC_MINIMIZE = 0xF020;
        internal const uint SC_MAXIMIZE = 0xF030;
        internal const uint SC_CLOSE = 0xF060;
        internal const uint SC_KEYMENU = 0xF100;
        internal const uint SC_RESTORE = 0xF120;
        internal const uint SC_CONTEXTHELP = 0xF180;
        internal const int IDCANCEL = 2;
        internal const uint VK_ESCAPE = 0x1B;
        internal const uint VK_SHIFT = 0x10;
        internal const uint VK_CONTROL = 0x11;
        internal const uint VK_MENU = 0x12;
        internal const uint VK_1 = 0x31;
        internal const uint VK_A = 0x41;
        internal const uint MB_OK = 0x00000000;
        internal const uint MB_ICONWARNING = 0x00000030;
        internal const uint LVM_GETITEMCOUNT = 0x1004;
        internal const uint LVM_GETITEMTEXTW = 0x1073;
        internal const uint LVM_SETITEMTEXTW = 0x1074;
        internal const uint LVIF_TEXT = 0x0001;
        internal const int LVN_ENDLABELEDITW = -176;

        [StructLayout(LayoutKind.Sequential)]
        internal struct THREADENTRY32
        {
            internal uint Size;
            internal uint Usage;
            internal uint ThreadId;
            internal uint OwnerProcessId;
            internal int BasePriority;
            internal int DeltaPriority;
            internal uint Flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct POINT
        {
            internal int X;
            internal int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct RECT
        {
            internal int Left;
            internal int Top;
            internal int Right;
            internal int Bottom;
        }

        // rgstate: 0 title bar, 1 reserved, 2 minimize, 3 maximize, 4 help, 5 close.
        [StructLayout(LayoutKind.Sequential)]
        internal struct TITLEBARINFO
        {
            internal int Size;
            internal RECT TitleBar;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 6)]
            internal uint[] State;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct MSG
        {
            internal IntPtr hwnd;
            internal uint message;
            internal IntPtr wParam;
            internal IntPtr lParam;
            internal uint time;
            internal POINT pt;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct CWPSTRUCT
        {
            internal IntPtr lParam;
            internal IntPtr wParam;
            internal uint message;
            internal IntPtr hwnd;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct DRAWITEMSTRUCT
        {
            internal uint ControlType;
            internal uint ControlId;
            internal uint ItemId;
            internal uint ItemAction;
            internal uint ItemState;
            internal IntPtr ItemWindow;
            internal IntPtr DeviceContext;
            internal RECT ItemRectangle;
            internal UIntPtr ItemData;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct NMHDR
        {
            internal IntPtr WindowFrom;
            internal UIntPtr IdFrom;
            internal int Code;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct NMCUSTOMDRAW
        {
            internal NMHDR Header;
            internal uint DrawStage;
            internal IntPtr DeviceContext;
            internal RECT Rectangle;
            internal UIntPtr ItemSpec;
            internal uint ItemState;
            internal IntPtr ItemParameter;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct NMLVCUSTOMDRAW
        {
            internal NMCUSTOMDRAW CustomDraw;
            internal uint TextColor;
            internal uint TextBackgroundColor;
            internal int SubItem;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct LVITEM
        {
            internal uint Mask;
            internal int Item;
            internal int SubItem;
            internal uint State;
            internal uint StateMask;
            internal IntPtr Text;
            internal int TextMaximum;
            internal int Image;
            internal IntPtr Parameter;
            internal int Indent;
            internal int GroupId;
            internal uint ColumnCount;
            internal IntPtr Columns;
            internal IntPtr ColumnFormats;
            internal int Group;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct NMLVDISPINFO
        {
            internal NMHDR Header;
            internal LVITEM Item;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct TRACKMOUSEEVENT
        {
            internal uint Size;
            internal uint Flags;
            internal IntPtr TrackWindow;
            internal uint HoverTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct PAINTSTRUCT
        {
            internal IntPtr DeviceContext;
            internal int Erase;
            internal RECT PaintRectangle;
            internal int Restore;
            internal int IncrementalUpdate;
            internal int Reserved1;
            internal int Reserved2;
            internal int Reserved3;
            internal int Reserved4;
            internal int Reserved5;
            internal int Reserved6;
            internal int Reserved7;
            internal int Reserved8;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern IntPtr VirtualAlloc(
            IntPtr address,
            UIntPtr size,
            uint allocationType,
            uint protection);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool VirtualProtect(
            IntPtr address,
            UIntPtr size,
            uint newProtection,
            out uint oldProtection);

        [DllImport("kernel32.dll")]
        internal static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll")]
        internal static extern uint GetCurrentProcessId();

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern IntPtr CreateToolhelp32Snapshot(
            uint flags,
            uint processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool Thread32First(
            IntPtr snapshot,
            ref THREADENTRY32 entry);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool Thread32Next(
            IntPtr snapshot,
            ref THREADENTRY32 entry);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool CloseHandle(IntPtr handle);

        [DllImport("kernel32.dll")]
        internal static extern uint GetCurrentThreadId();

        [DllImport("kernel32.dll", SetLastError = true)]
        internal static extern uint WaitForSingleObject(
            IntPtr handle,
            uint milliseconds);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern IntPtr CreateEventW(
            IntPtr eventAttributes,
            [MarshalAs(UnmanagedType.Bool)] bool manualReset,
            [MarshalAs(UnmanagedType.Bool)] bool initialState,
            string name);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetEvent(IntPtr handle);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ResetEvent(IntPtr handle);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern uint MsgWaitForMultipleObjectsEx(
            uint count,
            IntPtr[] handles,
            uint milliseconds,
            uint wakeMask,
            uint flags);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetActiveWindow();

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        internal static extern uint GetPrivateProfileStringW(
            string section,
            string key,
            string defaultValue,
            StringBuilder returnedString,
            int size,
            string fileName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool WritePrivateProfileStringW(
            string section,
            string key,
            string value,
            string fileName);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool FlushInstructionCache(
            IntPtr process,
            IntPtr baseAddress,
            UIntPtr size);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsWindowEnabled(IntPtr hwnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsZoomed(IntPtr hwnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetTitleBarInfo(
            IntPtr hwnd,
            ref TITLEBARINFO info);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsWindowVisible(IntPtr hwnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern IntPtr CreateWindowExW(
            uint extendedStyle,
            string className,
            string windowName,
            uint style,
            int x,
            int y,
            int width,
            int height,
            IntPtr parent,
            IntPtr menu,
            IntPtr instance,
            IntPtr parameter);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetDlgItem(IntPtr parent, int controlId);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetParent(IntPtr hwnd);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetFocus();

        [DllImport("user32.dll")]
        internal static extern IntPtr SetFocus(IntPtr hwnd);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetNextDlgTabItem(
            IntPtr dialog,
            IntPtr control,
            [MarshalAs(UnmanagedType.Bool)] bool previous);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetWindowRect(IntPtr hwnd, out RECT rectangle);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ScreenToClient(IntPtr hwnd, ref POINT point);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetWindowPos(
            IntPtr hwnd,
            IntPtr insertAfter,
            int x,
            int y,
            int width,
            int height,
            uint flags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool EnableWindow(IntPtr hwnd, bool enable);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool InvalidateRect(IntPtr hwnd, IntPtr rectangle, bool erase);

        [DllImport("gdi32.dll", SetLastError = true)]
        internal static extern IntPtr CreateSolidBrush(uint color);

        [DllImport("gdi32.dll")]
        internal static extern uint SetBkColor(IntPtr deviceContext, uint color);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool UpdateWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool TrackMouseEvent(ref TRACKMOUSEEVENT tracking);

        [DllImport("user32.dll", SetLastError = true)]
        internal static extern UIntPtr SetTimer(
            IntPtr hwnd,
            UIntPtr timerId,
            uint intervalMilliseconds,
            IntPtr timerProcedure);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool KillTimer(IntPtr hwnd, UIntPtr timerId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetCursorPos(out POINT point);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetDesktopWindow();

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DestroyWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ShowWindow(IntPtr hwnd, int command);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetLastActivePopup(IntPtr hwnd);

        [DllImport("user32.dll")]
        internal static extern int GetDlgCtrlID(IntPtr hwnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowLongW(IntPtr hwnd, int index);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetWindowTextW(
            IntPtr hwnd,
            StringBuilder text,
            int maximumCount);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
        internal static extern IntPtr SendMessageTextW(
            IntPtr hwnd,
            uint message,
            IntPtr wParam,
            StringBuilder lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
        internal static extern IntPtr SendMessageStringW(
            IntPtr hwnd,
            uint message,
            IntPtr wParam,
            string lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "SendMessageW")]
        internal static extern IntPtr SendMessageListViewItemW(
            IntPtr hwnd,
            uint message,
            IntPtr wParam,
            ref LVITEM lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool EnumChildWindows(
            IntPtr parent,
            EnumChildProc callback,
            IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetClassNameW(
            IntPtr hwnd,
            StringBuilder className,
            int maximumCount);

        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(
            IntPtr hwnd,
            IntPtr processId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool IsChild(IntPtr parent, IntPtr window);

        [DllImport("user32.dll")]
        internal static extern short GetKeyState(int virtualKey);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetMenu(IntPtr hwnd);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern SafeFileHandle CreateFileW(
            string fileName,
            uint desiredAccess,
            uint shareMode,
            IntPtr securityAttributes,
            uint creationDisposition,
            uint flagsAndAttributes,
            IntPtr templateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DeviceIoControl(
            SafeFileHandle device,
            uint controlCode,
            byte[] input,
            uint inputLength,
            byte[] output,
            uint outputLength,
            out uint bytesReturned,
            IntPtr overlapped);

        [DllImport("user32.dll")]
        internal static extern int GetMenuItemCount(IntPtr menu);

        [DllImport("user32.dll")]
        internal static extern uint GetMenuItemID(IntPtr menu, int position);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetSubMenu(IntPtr menu, int position);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int GetMenuStringW(
            IntPtr menu,
            uint item,
            StringBuilder text,
            int maximumCount,
            uint flags);

        [DllImport("user32.dll")]
        internal static extern uint GetMenuState(IntPtr menu, uint item, uint flags);

        [DllImport("user32.dll")]
        internal static extern uint EnableMenuItem(IntPtr menu, uint item, uint enable);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool AppendMenuW(
            IntPtr menu,
            uint flags,
            UIntPtr newItem,
            string text);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool InsertMenuW(
            IntPtr menu,
            uint position,
            uint flags,
            UIntPtr newItem,
            string text);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool RemoveMenu(IntPtr menu, uint position, uint flags);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DrawMenuBar(IntPtr hwnd);

        [DllImport(
            "user32.dll",
            EntryPoint = "SetWindowsHookExW",
            ExactSpelling = true,
            SetLastError = true)]
        internal static extern IntPtr SetWindowsHookExW(
            int hookId,
            IntPtr hookProcedure,
            IntPtr module,
            uint threadId);

        [DllImport("user32.dll")]
        internal static extern IntPtr CallNextHookEx(
            IntPtr hook,
            int code,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("user32.dll")]
        internal static extern IntPtr SendMessageW(
            IntPtr hwnd,
            uint message,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("user32.dll")]
        internal static extern IntPtr BeginPaint(IntPtr hwnd, out PAINTSTRUCT paint);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool EndPaint(IntPtr hwnd, ref PAINTSTRUCT paint);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool GetClientRect(IntPtr hwnd, out RECT rectangle);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetDC(IntPtr hwnd);

        [DllImport("user32.dll")]
        internal static extern int ReleaseDC(IntPtr hwnd, IntPtr deviceContext);

        [DllImport("user32.dll")]
        internal static extern IntPtr GetSysColorBrush(int colorIndex);

        [DllImport("user32.dll")]
        internal static extern uint GetSysColor(int colorIndex);

        [DllImport("user32.dll")]
        internal static extern int FillRect(
            IntPtr deviceContext,
            ref RECT rectangle,
            IntPtr brush);

        [DllImport("gdi32.dll")]
        internal static extern uint SetTextColor(IntPtr deviceContext, uint color);

        [DllImport("gdi32.dll")]
        internal static extern int SetBkMode(IntPtr deviceContext, int mode);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int DrawTextW(
            IntPtr deviceContext,
            string text,
            int textLength,
            ref RECT rectangle,
            uint format);

        [DllImport("gdi32.dll")]
        internal static extern IntPtr GetStockObject(int objectIndex);

        [DllImport("gdi32.dll")]
        internal static extern IntPtr SelectObject(IntPtr deviceContext, IntPtr value);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool PostMessageW(
            IntPtr hwnd,
            uint message,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool PostThreadMessageW(
            uint threadId,
            uint message,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("comctl32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool SetWindowSubclass(
            IntPtr hwnd,
            IntPtr subclassProcedure,
            UIntPtr subclassId,
            UIntPtr referenceData);

        [DllImport("comctl32.dll")]
        internal static extern IntPtr DefSubclassProc(
            IntPtr hwnd,
            uint message,
            IntPtr wParam,
            IntPtr lParam);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool PeekMessageW(
            out MSG message,
            IntPtr hwnd,
            uint minimumMessage,
            uint maximumMessage,
            uint removeMessage);

        [DllImport("user32.dll")]
        internal static extern IntPtr DispatchMessageW(ref MSG message);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        internal static extern int MessageBoxW(
            IntPtr hwnd,
            string text,
            string caption,
            uint type);

    }
}
