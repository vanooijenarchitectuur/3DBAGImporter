#define MyAppName "3DBAG Importer for Revit 2027"
#define MyAppVersion "1.0.1"
#define MyAppPublisher "Van Ooijen Architectuur"
#define MyAppId "{{D7E8F9A0-1111-4222-8333-444455556666}"

[Setup]
AppId={#MyAppId}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={userappdata}\Van Ooijen Architectuur\3DBAG Importer\Revit 2027
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=Output
OutputBaseFilename=3DBAGImporter-Revit2027-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "dutch"; MessagesFile: "compiler:Languages\Dutch.isl"

[Files]
Source: "..\bin\Revit2027\Release\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "..\LICENSE.txt"; DestDir: "{app}\Documentatie"; Flags: ignoreversion
Source: "..\NOTICE.md"; DestDir: "{app}\Documentatie"; Flags: ignoreversion
Source: "..\README.md"; DestDir: "{app}\Documentatie"; Flags: ignoreversion
Source: "Output\3DBAGImporter-Source-1.0.1-Revit2027.zip"; DestDir: "{app}\Documentatie"; Flags: ignoreversion

[Dirs]
Name: "{userappdata}\Autodesk\Revit\Addins\2027"

[Code]
const
  AddinFileName = '{userappdata}\Autodesk\Revit\Addins\2027\BAGImporter.addin';

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    SaveStringToFile(ExpandConstant(AddinFileName),
      '<?xml version="1.0" encoding="utf-8"?>' + #13#10 +
      '<RevitAddIns>' + #13#10 +
      '  <AddIn Type="Application">' + #13#10 +
      '    <Name>3DBAG Importer</Name>' + #13#10 +
      '    <Assembly>' + ExpandConstant('{app}\BAGImporter.dll') + '</Assembly>' + #13#10 +
      '    <AddInId>8D83C886-B739-4ACD-A9DB-1BC78F315B2A</AddInId>' + #13#10 +
      '    <FullClassName>BAGImporter.UI.ExternalApplication</FullClassName>' + #13#10 +
      '    <VendorId>BAG</VendorId>' + #13#10 +
      '    <VendorDescription>Van Ooijen Architectuur</VendorDescription>' + #13#10 +
      '  </AddIn>' + #13#10 +
      '</RevitAddIns>' + #13#10,
      False);
end;

[UninstallDelete]
Type: files; Name: "{userappdata}\Autodesk\Revit\Addins\2027\BAGImporter.addin"
