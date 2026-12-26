<img src="Assets/icon.svg" width="96" alt="Hashtag icon">

# Hashtag

A quick file hashing utility for Windows. Open any file and get its SHA-256, SHA-1, MD5 and CRC-32 hash at once.

## Usage

Open a file in any of these ways:

- Drag it onto the window
- Click **Open file**
- Right-click it in Explorer and choose **Get File Hash** (added by the installer; on Windows 11 it may be under **Show more options**)
- Pass its path on the command line: `Hashtag.exe "C:\path\to\file"`

Dropping several files at once hashes only the first one.

## Building

Requirements:

- 64-bit Windows
- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- Visual Studio or Build Tools with the **Desktop development with C++** workload, which NativeAOT uses for linking
- [Inno Setup 6](https://jrsoftware.org/isinfo.php) in its default location, for the installer

Build the app and an unsigned installer:

```
dotnet publish -c Release -p:SkipSigning=true
```

| Output | Path |
| --- | --- |
| App | `bin\Release\net11.0-windows\win-x64\publish\Hashtag.exe` |
| Installer | `Output\Hashtag_Setup.exe` |

### Signed release

```
dotnet publish -c Release
```

This signs the app, installer and uninstaller. It needs `digicertutil` on the `PATH` and the code signing certificate available. When the certificate is renewed, update the thumbprint in `SignCommand` in `Hashtag.csproj`.

The version number is set by `Version` and `FileVersion` in `Hashtag.csproj`.

## Project layout

| File | Purpose |
| --- | --- |
| `Program.cs` | Entry point |
| `MainWindow.cs` | Window, controls, drag and drop, clipboard |
| `FileHasher.cs` | Computes the hashes in parallel |
| `NativeMethods.cs` | Windows API declarations |
| `installer.iss` | Inno Setup script |

## License

[MIT](LICENSE)
