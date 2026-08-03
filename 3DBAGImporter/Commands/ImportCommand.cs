using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BAGImporter.Import;
using BAGImporter.Models;
using BAGImporter.UI;
using System.Windows.Forms;

namespace BAGImporter.Commands
{
    [Transaction(TransactionMode.Manual)]
    public class ImportCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            using (OpenFileDialog fileDialog = new OpenFileDialog())
            {
                fileDialog.Title = "Selecteer een 3DBAG CityJSON-bestand";
                fileDialog.Filter = "CityJSON (*.json)|*.json";

                if (fileDialog.ShowDialog() != DialogResult.OK)
                    return Result.Cancelled;

                CityJsonImportOptions importOptions;
                using (ImportSettingsDialog settingsDialog = new ImportSettingsDialog())
                {
                    if (settingsDialog.ShowDialog() != DialogResult.OK)
                        return Result.Cancelled;

                    importOptions = new CityJsonImportOptions { Lod = settingsDialog.SelectedLod };
                }

                Document document = commandData.Application.ActiveUIDocument.Document;

                try
                {
                    using (Transaction transaction = new Transaction(document, "3DBAG Import"))
                    {
                        transaction.Start();
                        CityJsonImportResult importResult = CityJsonImporter.Import(document, fileDialog.FileName, importOptions);
                        transaction.Commit();

                        Autodesk.Revit.UI.TaskDialog.Show(
                            "3DBAG Importer",
                            "Import voltooid.\n\n" +
                            "LoD: " + importOptions.Lod + "\n" +
                            "Gebouwen gevonden: " + importResult.BuildingCount + "\n" +
                            "Gebouwen geïmporteerd: " + importResult.ImportedBuildingCount + "\n" +
                            "Gebouwen overgeslagen: " + importResult.SkippedBuildingCount + "\n" +
                            "Vlakken geïmporteerd: " + importResult.FaceCount);
                    }
                }
                catch (System.Exception exception)
                {
                    Autodesk.Revit.UI.TaskDialog.Show("3DBAG Importer - Import fout", exception.ToString());
                    return Result.Failed;
                }
            }

            return Result.Succeeded;
        }
    }
}
