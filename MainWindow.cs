using System.Runtime.InteropServices;
using static Hashtag.NativeMethods;

namespace Hashtag
{
	internal static unsafe class MainWindow
	{
		private const string AppName = "Hashtag";
		private const string ComputingText = "Computing...";
		private const string CopyGlyph = "\uE8C8";
		private const string CheckmarkGlyph = "\uE73E";
		private const uint HashCompletedMessage = WM_APP + 1;
		private const int OpenButtonId = 100;
		private const int FirstCopyButtonId = 200;
		private const int WindowWidth = 800;
		private const int WindowHeight = 450;

		private static readonly string[] HashNames = { "SHA-256", "SHA-1", "MD5", "CRC-32" };
		private static readonly string[] HashValues = { "", "", "", "" };
		private static readonly nint[] Labels = new nint[HashNames.Length];
		private static readonly nint[] TextBoxes = new nint[HashNames.Length];
		private static readonly nint[] CopyButtons = new nint[HashNames.Length];

		private static readonly Lock OutcomeLock = new();

		private static nint _instance;
		private static nint _window;
		private static nint _groupBox;
		private static nint _openButton;
		private static nint _textFont;
		private static nint _iconFont;
		private static int _generation;
		private static CancellationTokenSource? _cancellation;
		private static volatile HashOutcome? _outcome;

		private sealed record HashOutcome(int Generation, string Path, HashResult? Result);

		public static void Run(string? argumentPath)
		{
			_instance = GetModuleHandleW(0);
			CreateMainWindow();

			if (!string.IsNullOrEmpty(argumentPath) && File.Exists(argumentPath))
			{
				ShowWindow(_openButton, SW_HIDE);
				ShowHashes(argumentPath);
			}

			ShowWindow(_window, SW_SHOWNORMAL);

			while (GetMessageW(out MSG message, 0, 0, 0) > 0)
			{
				if (IsDialogMessageW(_window, message) == 0)
				{
					TranslateMessage(message);
					DispatchMessageW(message);
				}
			}
		}

		private static void CreateMainWindow()
		{
			nint icon = LoadIconW(_instance, IDI_APPLICATION);
			fixed (char* className = AppName)
			{
				var windowClass = new WNDCLASSEXW
				{
					Size = (uint)sizeof(WNDCLASSEXW),
					WndProc = &WindowProcedure,
					Instance = _instance,
					Icon = icon,
					Cursor = LoadCursorW(0, IDC_ARROW),
					Background = COLOR_WINDOW + 1,
					ClassName = className
				};
				RegisterClassExW(windowClass);
			}

			GetCursorPos(out POINT cursor);
			var monitor = new MONITORINFO { Size = (uint)sizeof(MONITORINFO) };
			GetMonitorInfoW(MonitorFromPoint(cursor, MONITOR_DEFAULTTOPRIMARY), ref monitor);
			RECT work = monitor.Work;

			_window = CreateWindowExW(WS_EX_CONTROLPARENT, AppName, AppName, WS_CAPTION | WS_SYSMENU | WS_MINIMIZEBOX,
				work.Left, work.Top, WindowWidth, WindowHeight, 0, 0, _instance, 0);

			_groupBox = CreateControl("BUTTON", "File Hashes", BS_GROUPBOX | WS_CLIPSIBLINGS, 0, 0);
			for (int i = 0; i < HashNames.Length; i++)
			{
				Labels[i] = CreateControl("STATIC", HashNames[i], 0, 0, 0);
				TextBoxes[i] = CreateControl("EDIT", "", WS_TABSTOP | ES_READONLY | ES_AUTOHSCROLL, WS_EX_CLIENTEDGE, 0);
				CopyButtons[i] = CreateControl("BUTTON", CopyGlyph, WS_TABSTOP, 0, FirstCopyButtonId + i);
			}
			_openButton = CreateControl("BUTTON", "Open file", WS_TABSTOP, 0, OpenButtonId);

			uint dpi = GetDpiForWindow(_window);
			int width = Scale(WindowWidth, dpi);
			int height = Scale(WindowHeight, dpi);
			SetWindowPos(_window, 0,
				work.Left + (work.Right - work.Left - width) / 2,
				work.Top + (work.Bottom - work.Top - height) / 2,
				width, height, SWP_NOZORDER | SWP_NOACTIVATE);
			LayoutControls(dpi);
			DragAcceptFiles(_window, 1);
		}

		private static nint CreateControl(string className, string text, uint style, uint exStyle, int id)
		{
			return CreateWindowExW(exStyle, className, text, WS_CHILD | WS_VISIBLE | style, 0, 0, 0, 0, _window, id, _instance, 0);
		}

		private static int Scale(int value, uint dpi) => (int)(value * dpi / 96);

		private static nint CreateFont(string faceName, uint dpi)
		{
			return CreateFontW(-Scale(12, dpi), 0, 0, 0, 400, 0, 0, 0, 1, 0, 0, 5, 0, faceName);
		}

		private static void LayoutControls(uint dpi)
		{
			nint oldTextFont = _textFont;
			nint oldIconFont = _iconFont;
			_textFont = CreateFont("Segoe UI", dpi);
			_iconFont = CreateFont("Segoe MDL2 Assets", dpi);

			GetClientRect(_window, out RECT client);
			int margin = Scale(12, dpi);
			int openWidth = Scale(80, dpi);
			int openHeight = Scale(26, dpi);
			int openTop = client.Bottom - margin - openHeight;
			Place(_openButton, client.Right - margin - openWidth, openTop, openWidth, openHeight, _textFont);
			Place(_groupBox, margin, margin, client.Right - 2 * margin, openTop - 2 * margin, _textFont);

			int left = 2 * margin;
			int right = client.Right - 2 * margin;
			int labelHeight = Scale(18, dpi);
			int rowHeight = Scale(24, dpi);
			int copyWidth = Scale(32, dpi);
			int gap = Scale(4, dpi);
			int top = margin + Scale(28, dpi);
			for (int i = 0; i < HashNames.Length; i++)
			{
				Place(Labels[i], left, top, right - left, labelHeight, _textFont);
				Place(TextBoxes[i], left, top + labelHeight, right - left - copyWidth - gap, rowHeight, _textFont);
				Place(CopyButtons[i], right - copyWidth, top + labelHeight, copyWidth, rowHeight, _iconFont);
				top += labelHeight + rowHeight + Scale(12, dpi);
			}

			if (oldTextFont != 0) DeleteObject(oldTextFont);
			if (oldIconFont != 0) DeleteObject(oldIconFont);
		}

		private static void Place(nint control, int x, int y, int width, int height, nint font)
		{
			SetWindowPos(control, 0, x, y, width, height, SWP_NOZORDER | SWP_NOACTIVATE);
			SendMessageW(control, WM_SETFONT, font, 1);
		}

		[UnmanagedCallersOnly]
		private static nint WindowProcedure(nint window, uint message, nint wParam, nint lParam)
		{
			switch (message)
			{
				case WM_COMMAND:
					int id = (int)(wParam & 0xFFFF);
					int notification = (int)((wParam >> 16) & 0xFFFF);
					if (notification != 0) break;
					if (id == OpenButtonId) OpenFile();
					else if (id >= FirstCopyButtonId && id < FirstCopyButtonId + HashNames.Length) CopyHash(id - FirstCopyButtonId);
					return 0;

				case WM_DROPFILES:
					string? path = GetDroppedPath(wParam);
					if (path != null) ShowHashes(path);
					return 0;

				case HashCompletedMessage:
					ShowOutcome();
					return 0;

				case WM_TIMER:
					KillTimer(window, (nuint)wParam);
					SetWindowTextW(CopyButtons[(int)wParam - 1], CopyGlyph);
					return 0;

				case WM_CTLCOLORSTATIC:
				case WM_CTLCOLORBTN:
					return GetSysColorBrush(COLOR_WINDOW);

				case WM_SETFOCUS:
					SetFocus(IsWindowVisible(_openButton) != 0 ? _openButton : TextBoxes[0]);
					return 0;

				case WM_DPICHANGED:
					RECT* suggested = (RECT*)lParam;
					SetWindowPos(window, 0, suggested->Left, suggested->Top,
						suggested->Right - suggested->Left, suggested->Bottom - suggested->Top,
						SWP_NOZORDER | SWP_NOACTIVATE);
					LayoutControls((uint)(wParam & 0xFFFF));
					return 0;

				case WM_DESTROY:
					PostQuitMessage(0);
					return 0;
			}

			return DefWindowProcW(window, message, wParam, lParam);
		}

		private static string? GetDroppedPath(nint drop)
		{
			uint length = DragQueryFileW(drop, 0, null, 0);
			string? path = null;
			if (length > 0)
			{
				char[] buffer = new char[length + 1];
				fixed (char* pointer = buffer)
				{
					path = new string(pointer, 0, (int)DragQueryFileW(drop, 0, pointer, length + 1));
				}
			}
			DragFinish(drop);
			return path;
		}

		private static void OpenFile()
		{
			char[] buffer = new char[32768];
			bool selected;
			fixed (char* pointer = buffer)
			{
				var options = new OPENFILENAMEW
				{
					Size = (uint)sizeof(OPENFILENAMEW),
					Owner = _window,
					File = pointer,
					MaxFile = (uint)buffer.Length,
					Flags = OFN_EXPLORER | OFN_FILEMUSTEXIST | OFN_PATHMUSTEXIST | OFN_HIDEREADONLY | OFN_NOCHANGEDIR
				};
				selected = GetOpenFileNameW(ref options) != 0;
			}

			if (selected) ShowHashes(new string(buffer, 0, Array.IndexOf(buffer, '\0')));
		}

		private static void ShowHashes(string path)
		{
			SetWindowTextW(_window, $"{Path.GetFileName(path)} ({path}) - {AppName}");
			SetHashValues(ComputingText, ComputingText, ComputingText, ComputingText);

			_cancellation?.Cancel();
			_cancellation = new CancellationTokenSource();
			CancellationToken token = _cancellation.Token;
			int generation = ++_generation;

			ThreadPool.QueueUserWorkItem(_ =>
			{
				HashResult? result = null;
				try
				{
					result = FileHasher.Compute(path, token);
				}
				catch (OperationCanceledException)
				{
					return;
				}
				catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
				{
				}

				lock (OutcomeLock)
				{
					if (token.IsCancellationRequested) return;
					_outcome = new HashOutcome(generation, path, result);
				}
				PostMessageW(_window, HashCompletedMessage, 0, 0);
			});
		}

		private static void ShowOutcome()
		{
			HashOutcome? outcome = _outcome;
			if (outcome == null || outcome.Generation != _generation) return;
			_outcome = null;

			if (outcome.Result is HashResult result)
			{
				SetHashValues(result.Sha256, result.Sha1, result.Md5, result.Crc32);
				return;
			}

			SetHashValues("", "", "", "");
			SetWindowTextW(_window, AppName);
			MessageBoxW(_window, $"Could not read this file:\n{outcome.Path}", AppName, MB_ICONERROR);
		}

		private static void SetHashValues(params ReadOnlySpan<string> values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				HashValues[i] = values[i];
				SetWindowTextW(TextBoxes[i], values[i]);
			}
		}

		private static void CopyHash(int index)
		{
			string text = HashValues[index];
			if (text.Length == 0 || text == ComputingText || !SetClipboardText(text)) return;

			SetWindowTextW(CopyButtons[index], CheckmarkGlyph);
			SetTimer(_window, (nuint)(index + 1), 800, 0);
		}

		private static bool SetClipboardText(string text)
		{
			if (OpenClipboard(_window) == 0) return false;

			EmptyClipboard();
			nint memory = GlobalAlloc(GMEM_MOVEABLE, (nuint)((text.Length + 1) * sizeof(char)));
			bool copied = false;
			if (memory != 0)
			{
				var target = new Span<char>((void*)GlobalLock(memory), text.Length + 1);
				text.CopyTo(target);
				target[text.Length] = '\0';
				GlobalUnlock(memory);
				copied = SetClipboardData(CF_UNICODETEXT, memory) != 0;
				if (!copied) GlobalFree(memory);
			}
			CloseClipboard();
			return copied;
		}
	}
}
