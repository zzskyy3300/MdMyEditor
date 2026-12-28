; 在线智能安装包：检测 .NET 10 Desktop Runtime，缺失则在线下载后静默安装
; 由 build-all.ps1 注入版本号

#define MyAppName "MdMyEditor"
#define MyAppVersion "v1.10"
#define MyAppPublisher "MdMyEditor"
#define MyAppExeName "MdMyEditor.exe"
#define MyAppId "{{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}"

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
OutputDir=..\artifacts
OutputBaseFilename=MdMyEditor-setup-online-{#MyAppVersion}
; 产物文件名带 v 前缀版本号（如 MdMyEditor-setup-online-v1.10.exe）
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
Name: "quicklaunchicon"; Description: "创建快速启动栏快捷方式"; GroupDescription: "附加任务:"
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

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "立即运行 MdMyEditor"; Flags: nowait postinstall skipifsilent

[Code]
procedure SHChangeNotify(EventId: Longint; Flags: Longint; Item1, Item2: Longint);
external 'SHChangeNotify@shell32.dll stdcall';

const
  DotNetUrl = 'https://builds.dotnet.microsoft.com/dotnet/WindowsDesktop/10.0.16/windowsdesktop-runtime-10.0.16-win-x64.exe';
  DotNetSha256 = 'cb64d47d25e65b95d9a33acacabc8742bf432db2cc687e0642765566fc3a3fd3';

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
  // 仅在 .md 仍指向本程序时删除默认值，避免误删其他程序接管后的关联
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
  // 主检测：文件系统（最可靠，避免注册表 sharedfx/sharedhost 差异）
  Path := ExpandConstant('{pf64}\dotnet\shared\Microsoft.WindowsDesktop.App');
  if FindFirst(Path + '\10.*', FindRec) then
  begin
    Result := True;
    FindClose(FindRec);
  end;
  if Result then Exit;

  // 用户目录 .NET SDK 安装（如 %USERPROFILE%\.dotnet）
  Path := ExpandConstant('{userprofile}\.dotnet\shared\Microsoft.WindowsDesktop.App');
  if FindFirst(Path + '\10.*', FindRec) then
  begin
    Result := True;
    FindClose(FindRec);
  end;
  if Result then Exit;

  // 兜底：注册表键存在即可（值名在不同机器上不固定）
  Result := RegKeyExists(HKLM64,
    'SOFTWARE\dotnet\Setup\InstalledVersions\x64\sharedfx\Microsoft.WindowsDesktop.App');
end;

function PrepareRuntime(): Boolean;
var
  DownloadPage: TDownloadWizardPage;
  TempFile: String;
  ResultCode: Integer;
begin
  Result := True;
  if IsDotNet10DesktopInstalled() then Exit;

  DownloadPage := CreateDownloadPage('正在下载 .NET 10 桌面运行时', '首次安装需要下载并静默安装运行时，请稍候。', nil);
  DownloadPage.Clear;
  DownloadPage.Add(DotNetUrl, 'windowsdesktop-runtime.exe', DotNetSha256);
  DownloadPage.Show;
  try
    try
      DownloadPage.Download;
      // 下载文件固定落在 {tmp}\{BaseName}（DownloadPage.Add 的第二个参数）
      TempFile := ExpandConstant('{tmp}\windowsdesktop-runtime.exe');
      if not Exec(TempFile, '/install /quiet /norestart', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
        RaiseException('无法启动运行时安装器');
      // 3010 = ERROR_SUCCESS_REBOOT_REQUIRED，安装成功但需重启，不能判失败
      if (ResultCode <> 0) and (ResultCode <> 3010) then
      begin
        // 重试一次 repair
        Exec(TempFile, '/repair /quiet /norestart', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
        if (ResultCode <> 0) and (ResultCode <> 3010) then
          RaiseException('运行时安装失败（错误码 ' + IntToStr(ResultCode) + '）');
      end;
    except
      MsgBox('自动下载或安装运行时失败。请手动安装 .NET 10 Desktop Runtime 后重试，或改用离线完整安装包。',
        mbError, MB_OK);
      Result := False;
    end;
  finally
    DownloadPage.Hide;
  end;
end;

function InitializeSetup(): Boolean;
begin
  Result := PrepareRuntime();
end;
