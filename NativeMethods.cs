using System.Runtime.InteropServices;

namespace Hashtag
{
	internal static unsafe partial class NativeMethods
	{
		public const uint WM_DESTROY = 0x0002;
		public const uint WM_SETFOCUS = 0x0007;
		public const uint WM_SETFONT = 0x0030;
		public const uint WM_COMMAND = 0x0111;
		public const uint WM_TIMER = 0x0113;
		public const uint WM_CTLCOLORBTN = 0x0135;
		public const uint WM_CTLCOLORSTATIC = 0x0138;
		public const uint WM_DROPFILES = 0x0233;
		public const uint WM_DPICHANGED = 0x02E0;
		public const uint WM_APP = 0x8000;

		public const uint WS_CHILD = 0x40000000;
		public const uint WS_VISIBLE = 0x10000000;
		public const uint WS_CLIPSIBLINGS = 0x04000000;
		public const uint WS_CAPTION = 0x00C00000;
		public const uint WS_SYSMENU = 0x00080000;
		public const uint WS_MINIMIZEBOX = 0x00020000;
		public const uint WS_TABSTOP = 0x00010000;
		public const uint WS_EX_CLIENTEDGE = 0x00000200;
		public const uint WS_EX_CONTROLPARENT = 0x00010000;
		public const uint BS_GROUPBOX = 0x0007;
		public const uint ES_AUTOHSCROLL = 0x0080;
		public const uint ES_READONLY = 0x0800;

		public const int SW_HIDE = 0;
		public const int SW_SHOWNORMAL = 1;
		public const uint SWP_NOZORDER = 0x0004;
		public const uint SWP_NOACTIVATE = 0x0010;
		public const uint MB_ICONERROR = 0x0010;
		public const uint MONITOR_DEFAULTTOPRIMARY = 1;
		public const int COLOR_WINDOW = 5;
		public const int IDC_ARROW = 32512;
		public const int IDI_APPLICATION = 32512;
		public const uint CF_UNICODETEXT = 13;
		public const uint GMEM_MOVEABLE = 0x0002;
		public const uint OFN_HIDEREADONLY = 0x0004;
		public const uint OFN_NOCHANGEDIR = 0x0008;
		public const uint OFN_PATHMUSTEXIST = 0x0800;
		public const uint OFN_FILEMUSTEXIST = 0x1000;
		public const uint OFN_EXPLORER = 0x00080000;

		[StructLayout(LayoutKind.Sequential)]
		public struct POINT
		{
			public int X;
			public int Y;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct RECT
		{
			public int Left;
			public int Top;
			public int Right;
			public int Bottom;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct MSG
		{
			public nint Window;
			public uint Message;
			public nint WParam;
			public nint LParam;
			public uint Time;
			public POINT Point;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct MONITORINFO
		{
			public uint Size;
			public RECT Monitor;
			public RECT Work;
			public uint Flags;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct WNDCLASSEXW
		{
			public uint Size;
			public uint Style;
			public delegate* unmanaged<nint, uint, nint, nint, nint> WndProc;
			public int ClassExtra;
			public int WindowExtra;
			public nint Instance;
			public nint Icon;
			public nint Cursor;
			public nint Background;
			public char* MenuName;
			public char* ClassName;
			public nint SmallIcon;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct OPENFILENAMEW
		{
			public uint Size;
			public nint Owner;
			public nint Instance;
			public char* Filter;
			public char* CustomFilter;
			public uint MaxCustomFilter;
			public uint FilterIndex;
			public char* File;
			public uint MaxFile;
			public char* FileTitle;
			public uint MaxFileTitle;
			public char* InitialDirectory;
			public char* Title;
			public uint Flags;
			public ushort FileOffset;
			public ushort FileExtension;
			public char* DefaultExtension;
			public nint CustomData;
			public nint Hook;
			public char* TemplateName;
			public nint Reserved;
			public uint ReservedFlags;
			public uint ExtendedFlags;
		}

		[LibraryImport("kernel32.dll")]
		public static partial nint GetModuleHandleW(nint moduleName);

		[LibraryImport("kernel32.dll")]
		public static partial nint GlobalAlloc(uint flags, nuint bytes);

		[LibraryImport("kernel32.dll")]
		public static partial nint GlobalLock(nint memory);

		[LibraryImport("kernel32.dll")]
		public static partial int GlobalUnlock(nint memory);

		[LibraryImport("kernel32.dll")]
		public static partial nint GlobalFree(nint memory);

		[LibraryImport("user32.dll")]
		public static partial ushort RegisterClassExW(in WNDCLASSEXW windowClass);

		[LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
		public static partial nint CreateWindowExW(uint exStyle, string className, string windowName, uint style, int x, int y, int width, int height, nint parent, nint menu, nint instance, nint param);

		[LibraryImport("user32.dll")]
		public static partial nint DefWindowProcW(nint window, uint message, nint wParam, nint lParam);

		[LibraryImport("user32.dll")]
		public static partial int GetMessageW(out MSG message, nint window, uint filterMin, uint filterMax);

		[LibraryImport("user32.dll")]
		public static partial int TranslateMessage(in MSG message);

		[LibraryImport("user32.dll")]
		public static partial nint DispatchMessageW(in MSG message);

		[LibraryImport("user32.dll")]
		public static partial int IsDialogMessageW(nint window, in MSG message);

		[LibraryImport("user32.dll")]
		public static partial void PostQuitMessage(int exitCode);

		[LibraryImport("user32.dll")]
		public static partial int PostMessageW(nint window, uint message, nint wParam, nint lParam);

		[LibraryImport("user32.dll")]
		public static partial nint SendMessageW(nint window, uint message, nint wParam, nint lParam);

		[LibraryImport("user32.dll")]
		public static partial int ShowWindow(nint window, int command);

		[LibraryImport("user32.dll")]
		public static partial int IsWindowVisible(nint window);

		[LibraryImport("user32.dll")]
		public static partial int SetWindowPos(nint window, nint insertAfter, int x, int y, int width, int height, uint flags);

		[LibraryImport("user32.dll")]
		public static partial int GetClientRect(nint window, out RECT rect);

		[LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
		public static partial int SetWindowTextW(nint window, string text);

		[LibraryImport("user32.dll")]
		public static partial nint SetFocus(nint window);

		[LibraryImport("user32.dll")]
		public static partial nuint SetTimer(nint window, nuint id, uint elapse, nint callback);

		[LibraryImport("user32.dll")]
		public static partial int KillTimer(nint window, nuint id);

		[LibraryImport("user32.dll")]
		public static partial nint LoadIconW(nint instance, nint name);

		[LibraryImport("user32.dll")]
		public static partial nint LoadCursorW(nint instance, nint name);

		[LibraryImport("user32.dll")]
		public static partial nint GetSysColorBrush(int index);

		[LibraryImport("user32.dll")]
		public static partial uint GetDpiForWindow(nint window);

		[LibraryImport("user32.dll")]
		public static partial int GetCursorPos(out POINT point);

		[LibraryImport("user32.dll")]
		public static partial nint MonitorFromPoint(POINT point, uint flags);

		[LibraryImport("user32.dll")]
		public static partial int GetMonitorInfoW(nint monitor, ref MONITORINFO info);

		[LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
		public static partial int MessageBoxW(nint owner, string text, string caption, uint type);

		[LibraryImport("user32.dll")]
		public static partial int OpenClipboard(nint owner);

		[LibraryImport("user32.dll")]
		public static partial int EmptyClipboard();

		[LibraryImport("user32.dll")]
		public static partial nint SetClipboardData(uint format, nint memory);

		[LibraryImport("user32.dll")]
		public static partial int CloseClipboard();

		[LibraryImport("gdi32.dll", StringMarshalling = StringMarshalling.Utf16)]
		public static partial nint CreateFontW(int height, int width, int escapement, int orientation, int weight, uint italic, uint underline, uint strikeOut, uint charSet, uint outPrecision, uint clipPrecision, uint quality, uint pitchAndFamily, string faceName);

		[LibraryImport("gdi32.dll")]
		public static partial int DeleteObject(nint handle);

		[LibraryImport("shell32.dll")]
		public static partial void DragAcceptFiles(nint window, int accept);

		[LibraryImport("shell32.dll")]
		public static partial uint DragQueryFileW(nint drop, uint index, char* buffer, uint length);

		[LibraryImport("shell32.dll")]
		public static partial void DragFinish(nint drop);

		[LibraryImport("comdlg32.dll")]
		public static partial int GetOpenFileNameW(ref OPENFILENAMEW options);
	}
}
