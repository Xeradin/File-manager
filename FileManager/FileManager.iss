; Установщик «Файловый менеджер» (Inno Setup 6.3 или новее)

; ===== Настройки проекта =====
#define AppName      "Файловый менеджер"
#define AppVersion   "1.0.0"
#define AppPublisher "FileManager"
#define AppExe       "FileManager.exe"

; Свежая сборка лежит в bin\x64\Debug
#define PublishDir   SourcePath + "\FileManager\bin\x64\Debug"


; Справка CHM (внутри проекта FileManager\Help)
#define HelpSource   SourcePath + "\FileManager\Help\Help.chm"
#define HelpName     "Help.chm"

[Setup]
AppId={{7B3E9C1A-52D4-4F8E-9A6B-1C2D8E4F5A90}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher={#AppPublisher}
; Установка для текущего пользователя без прав администратора
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir={#SourcePath}\Installer
OutputBaseFilename=FileManager_Setup_{#AppVersion}
UninstallDisplayIcon={app}\{#AppExe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
LicenseFile={#SourcePath}\LICENSE.txt
DisableDirPage=no
UsePreviousAppDir=no

[Languages]
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; exe, библиотеки, локализация и ресурсы из папки сборки
Source: "{#PublishDir}\*"; DestDir: "{app}"; Excludes: "*.pdb,*.xml,*.chm,*.log,*.log.*,*.db,*.db-wal,*.db-shm,config.json,Logs\*,Logs"; Flags: ignoreversion recursesubdirs createallsubdirs
; справка — кладём в подпапку Help, как ждёт программа
Source: "{#HelpSource}"; DestDir: "{app}\Help"; DestName: "{#HelpName}"; Flags: ignoreversion skipifsourcedoesntexist

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\{#AppExe}"
Name: "{group}\Справка"; Filename: "{app}\Help\{#HelpName}"; Check: FileExists(ExpandConstant('{app}\Help\{#HelpName}'))
Name: "{group}\{cm:UninstallProgram,{#AppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExe}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; логи, база SQLite и автогенерируемый конфиг, создаваемые во время работы
Type: filesandordirs; Name: "{app}\Logs"
Type: files; Name: "{app}\config.json"

