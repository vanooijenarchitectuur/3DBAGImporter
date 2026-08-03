# 3DBAG Importer for Revit

Revit 2026 add-in for importing local 3DBAG CityJSON files as Generic Models.

## Credits

This project is based on CityJSON-to-Revit work by the 3D Geoinformation research group at TU Delft. See [NOTICE.md](NOTICE.md) for source-code and 3DBAG data attribution.

## Licence

GNU GPLv3 or later. The complete GPLv3 licence text is included in `LICENSE.txt`.

## Development status

Currently targeted at Revit 2026 on .NET 8. Revit 2027 requires a separate .NET 10 build.

## GitHub repository

Commit the source folders and project files, including `LICENSE.txt`, `NOTICE.md`, `README.md`, `Installer/3DBAGImporter.iss` and `BAGImporter.addin.example`.

Do not commit build output, NuGet packages, the installer executable or `BAGImporter.addin`. The latter contains a computer-specific path; the installer generates it automatically.
