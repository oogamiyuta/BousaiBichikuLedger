; Inno Setup script for BousaiBichikuLedger
#define MyAppName "防災備蓄・賞味期限台帳(無料版)"
#define MyAppVersion "1.0.0"
#define MyAppExeName "BousaiBichikuLedger.exe"

[Setup]
AppId={{55E2E29E-049C-5F42-93A2-3DD2124B06B4}}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\BousaiBichikuLedger
DefaultGroupName={#MyAppName}
OutputDir=..\publish\installer
OutputBaseFilename=BousaiBichikuLedger-Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
ArchitecturesInstallIn64BitMode=x64compatible

[Languages]
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"

[Tasks]
Name: "desktopicon"; Description: "デスクトップにアイコンを作成"; GroupDescription: "追加タスク:"; Flags: unchecked

[Files]
Source: "..\publish\app\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "起動する"; Flags: nowait postinstall skipifsilent
