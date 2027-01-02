; Instalador do Windows. Instala só para a pessoa, sem pedir senha de administrador.
#ifndef V
  #define V "1.0.0"
#endif
[Setup]
AppId={{7B0B6E52-4B1E-4B53-9B53-7A6C2A3F51D4}
AppName=Tino
AppVersion={#V}
AppPublisher=Estevam Souza
AppPublisherURL=https://tino.77-216-203-35.sslip.io
DefaultDirName={autopf}\Tino
PrivilegesRequired=lowest
DisableProgramGroupPage=yes
DisableDirPage=auto
OutputBaseFilename=Tino-{#V}-windows-{#Arco}
SetupIconFile=..\Tino.Desktop\tino.ico
UninstallDisplayIcon={app}\Tino.exe
WizardStyle=modern
Compression=lzma2/max
SolidCompression=yes
CloseApplications=yes
#if Arco == "arm64"
ArchitecturesAllowed=arm64
ArchitecturesInstallIn64BitMode=arm64
#else
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
#endif
[Languages]
Name: pt; MessagesFile: compiler:Languages\BrazilianPortuguese.isl
[Tasks]
Name: mesa; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
[Files]
Source: "{#Pasta}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
[InstallDelete]
Type: filesandordirs; Name: "{app}\*.dll"
[Icons]
Name: "{autoprograms}\Tino"; Filename: "{app}\Tino.exe"
Name: "{autodesktop}\Tino"; Filename: "{app}\Tino.exe"; Tasks: mesa
[Run]
Filename: "{app}\Tino.exe"; Description: "{cm:LaunchProgram,Tino}"; Flags: nowait postinstall skipifsilent
