; 离线完整安装包：内置 .NET Desktop Runtime + WebView2 固定版本，全程零联网
; 由 build-all.ps1 注入版本号

#define MyAppName "MdMyEditor"
#define MyAppVersion "v1.10"
#define MyAppPublisher "MdMyEditor"
#define MyAppExeName "MdMyEditor.exe"
#define MyAppId "{{B2C3D4E5-F6A7-8901-BCDE-F23456789012}"
#define WebView2Version "159.0.4402.78"

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir=..\artifacts
OutputBaseFilename=MdMyEditor-setup-offline-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesInstallIn64BitMode=x64
PrivilegesRequired=admin
SetupIconFile=..\src\MdMyEditor\Assets\app-icon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}

[Languages]
Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "附加任务:"
Name: "assocmd"; Description: "关联 .md 文件（在右键打开方式中显示 MdMyEditor）"; GroupDescription: "附加任务:"

[Registry]
; 当前用户级 .md 关联：不影响其他用户，卸载时由 [Code] 检查后安全清理
Root: HKCU; Subkey: "Software\Classes\.md"; ValueType: string; ValueName: ""; ValueData: "MdMyEditor.md"; Tasks: assocmd
Root: HKCU; Subkey: "Software\Classes\.md\OpenWithProgids"; ValueType: string; ValueName: "MdMyEditor.md"; ValueData: ""; Tasks: assocmd
Root: HKCU; Subkey: "Software\Classes\MdMyEditor.md"; ValueType: string; ValueName: ""; ValueData: "MdMyEditor Markdown 文档"; Flags: uninsdeletekey; Tasks: assocmd
Root: HKCU; Subkey: "Software\Classes\MdMyEditor.md\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"; Tasks: assocmd
Root: HKCU; Subkey: "Software\Classes\MdMyEditor.md\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""; Tasks: assocmd

[Files]
Source: "..\artifacts\lite\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\artifacts\lite\WebView2Loader.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\artifacts\lite\runtimes\*"; DestDir: "{app}\runtimes"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\scripts\runtime\windowsdesktop-runtime-10.0.16-win-x64.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall
Source: "..\scripts\webview2\Microsoft.WebView2.FixedVersionRuntime.{#WebView2Version}.x64\*"; DestDir: "{app}\WebView2Runtime\Microsoft.WebView2.FixedVersionRuntime.{#WebView2Version}.x64"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "立即运行 MdMyEditor"; Flags: nowait postinstall skipifsilent

[Code]
procedure SHChangeNotify(EventId: Longint; Flags: Longint; Item1, Item2: Longint);
external 'SHChangeNotify@shell32.dll stdcall';

procedure CurPageChanged(CurPageID: Integer);
var
  I: Integer;
begin
  // 默认勾选 .md 文件关联（Inno Setup 6.7 的 [Tasks] 不支持 Checked 参数）
  if CurPageID = wpSelectTasks then
    for I := 0 to WizardForm.TasksList.Items.Count - 1 do
      if Pos('关联 .md 文件', WizardForm.TasksList.Items[I]) > 0 then
        WizardForm.TasksList.Checked[I] := True;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep = ssPostInstall) and WizardIsTaskSelected('assocmd') then
    SHChangeNotify($08000000, 0, 0, 0);  // SHCNE_ASSOCCHANGED
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Val: String;
begin
  if CurUninstallStep <> usPostUninstall then Exit;
  if RegQueryStringValue(HKCU, 'Software\Classes\.md', '', Val) and (Val = 'MdMyEditor.md') then
    RegDeleteValue(HKCU, 'Software\Classes\.md', '');
  RegDeleteValue(HKCU, 'Software\Classes\.md\OpenWithProgids', 'MdMyEditor.md');
  SHChangeNotify($08000000, 0, 0, 0);
end;

function IsDotNet10DesktopInstalled(): Boolean;
var
  FindRec: TFindRec;
  Path: String;
begin
  Result := False;
  Path := ExpandConstant('{pf64}\dotnet\shared\Microsoft.WindowsDesktop.App');
  if FindFirst(Path + '\10.*', FindRec) then
  begin
    Result := True;
    FindClose(FindRec);
  end;
  if Result then Exit;
  Result := RegKeyExists(HKLM64,
    'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App');
end;

function PrepareRuntime(): Boolean;
var
  TempExe: String;
  ResultCode: Integer;
begin
  Result := True;
  if IsDotNet10DesktopInstalled() then Exit;

  TempExe := ExpandConstant('{tmp}\windowsdesktop-runtime-10.0.16-win-x64.exe');
  if not FileExists(TempExe) then
  begin
    MsgBox('内置运行时文件缺失，安装包可能不完整。', mbError, MB_OK);
    Result := False;
    Exit;
  end;

  if not Exec(TempExe, '/install /quiet /norestart', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
  begin
    MsgBox('无法启动运行时安装器。', mbError, MB_OK);
    Result := False;
    Exit;
  end;

  if ResultCode <> 0 then
  begin
    Exec(TempExe, '/repair /quiet /norestart', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
    if ResultCode <> 0 then
    begin
      MsgBox('运行时安装失败（错误码 ' + IntToStr(ResultCode) + '）。', mbError, MB_OK);
      Result := False;
    end;
  end;
end;

function InitializeSetup(): Boolean;
begin
  Result := PrepareRuntime();
end;
