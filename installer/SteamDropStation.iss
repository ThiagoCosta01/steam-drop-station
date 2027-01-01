
#ifndef AppVersion
  #define AppVersion "0.0.1"
#endif

#ifndef PublishDir
  #define PublishDir "..\publish\self-contained"
#endif

#ifndef OutputName
  #define OutputName "SteamDropStation-Setup"
#endif

#define AppName "SteamDropStation"
#define AppExeName "SteamDropStation.WPF.exe"

[Setup]
AppId={{A4D9B76E-6B21-4D5C-9B7A-81F6C0D12E35}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=ThiagoCosta01
DefaultDirName={localappdata}\Programs\SteamDropStation
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\artifacts\installer
OutputBaseFilename={#OutputName}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#AppExeName}

[Languages]
Name: "brazilianportuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"

[Tasks]
Name: "desktopicon"; Description: "Criar atalho na área de trabalho"; GroupDescription: "Atalhos:"

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#AppExeName}"; Description: "Iniciar {#AppName}"; Flags: postinstall nowait skipifsilent
