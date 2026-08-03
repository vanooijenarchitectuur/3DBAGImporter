# 3DBAG Importer for Revit

Revit 2026 add-in for importing local 3DBAG CityJSON files as Generic Models.

## Credits

This project is based on CityJSON-to-Revit work by the 3D Geoinformation research group at TU Delft. See [NOTICE.md](NOTICE.md) for source-code and 3DBAG data attribution.

## Licence

GNU GPLv3 or later. The complete GPLv3 licence text is included in `LICENSE.txt`.

## Development status

Revit 2026 uses the .NET 8 project `BAGImporter.csproj`. A separate .NET 10 project, `BAGImporter.Revit2027.csproj`, is prepared for Revit 2027.

The Revit 2027 project must be built on a computer where Revit 2027 is installed, because its API assemblies are supplied by that installation.

## GitHub repository

Commit the source folders and project files, including `LICENSE.txt`, `NOTICE.md`, `README.md`, `Installer/3DBAGImporter.iss` and `BAGImporter.addin.example`.

Do not commit build output, NuGet packages, the installer executable or `BAGImporter.addin`. The latter contains a computer-specific path; the installer generates it automatically.
