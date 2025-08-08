; Inno Setup script — пример упаковки билда Unity
[Setup]
AppName=Sigma Runner
AppVersion=0.1.0
DefaultDirName={pf}\Sigma Runner
DefaultGroupName=Sigma Runner
OutputDir=output
OutputBaseFilename=SigmaRunnerSetup
Compression=lzma
SolidCompression=yes

[Files]
; Предполагается, что билд лежит в Build\Windows
Source: "Build\Windows\*"; DestDir: "{app}"; Flags: recursesubdirs

[Icons]
Name: "{group}\Sigma Runner"; Filename: "{app}\SigmaRunner.exe"
Name: "{userdesktop}\Sigma Runner"; Filename: "{app}\SigmaRunner.exe"

[Run]
Filename: "{app}\SigmaRunner.exe"; Description: "Запустить Sigma Runner"; Flags: nowait postinstall skipifsilent