#define AppVersion GetStringFileInfo(BinaryPath, "ProductVersion")
#define FileVersion GetFileVersion(BinaryPath)

[Setup]
AppName=Hashtag
AppVersion={#AppVersion}
VersionInfoVersion={#FileVersion}
AppId=6737a0cb-a71d-4ef0-ad18-7874d3ab6ece
AppPublisher=Nexova
AppPublisherURL=https://nexova.dev
AppSupportURL=https://nexova.dev/support
AppUpdatesURL=https://nexova.dev/updates
AppCopyright=Copyright © 2026 Nexova

ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DefaultDirName={autopf}\Hashtag
DefaultGroupName=Hashtag
SetupIconFile={#ProjectDir}Assets\icon.ico
UninstallDisplayIcon={app}\Hashtag.exe
OutputBaseFilename=Hashtag_Setup
#ifndef SkipSigning
SignTool=mydigicert
SignedUninstaller=yes
#endif

[Tasks]
Name: "startmenuicon"; Description: "Create a &Start Menu shortcut"; GroupDescription: "Additional shortcuts:"; Flags: checkedonce

[Icons]
Name: "{autoprograms}\Hashtag"; Filename: "{app}\Hashtag.exe"; Tasks: startmenuicon

[Files]
Source: "{#BinaryPath}"; DestDir: "{app}"; Flags: ignoreversion

[Registry]
; Adds the context menu for all files (*)
Root: HKCR; Subkey: "*\shell\Hashtag"; ValueType: string; ValueData: "Get File Hash"; Flags: uninsdeletekey
Root: HKCR; Subkey: "*\shell\Hashtag"; ValueName: "Icon"; ValueType: string; ValueData: "{app}\Hashtag.exe,0"; Flags: uninsdeletekey
Root: HKCR; Subkey: "*\shell\Hashtag\command"; ValueType: string; ValueData: """{app}\Hashtag.exe"" ""%1"""; Flags: uninsdeletekey