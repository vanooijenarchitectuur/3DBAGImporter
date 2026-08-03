using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace BAGImporter.Commands
{
    [Transaction(TransactionMode.ReadOnly)]
    public class CreditsCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            Autodesk.Revit.UI.TaskDialog.Show(
                "3DBAG Importer – over & credits",
                "3DBAG Importer\n" +
                "Ontwikkeld door Van Ooijen Architectuur.\n\n" +
                "Deze plug-in is gebaseerd op CityJSON/3DBAG-werk van TU Delft.\n\n" +
                "3DBAG-data: © 3DBAG by tudelft3d and 3DGI\n" +
                "https://docs.3dbag.nl/en/copyright/\n\n" +
                "Broncode: GNU GPLv3 of later.");

            return Result.Succeeded;
        }
    }
}
