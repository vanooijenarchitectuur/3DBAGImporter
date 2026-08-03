using Autodesk.Revit.UI;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;

namespace BAGImporter.UI
{
    public class ExternalApplication : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            const string tabName = "3DBAG";

            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch
            {
                // Tab bestaat al.
            }

            RibbonPanel panel = application.CreateRibbonPanel(tabName, "Import");
            string assemblyPath = Assembly.GetExecutingAssembly().Location;

            PushButtonData button = new PushButtonData(
                "Import",
                "Import",
                assemblyPath,
                "BAGImporter.Commands.ImportCommand");

            PushButton pushButton = panel.AddItem(button) as PushButton;

            if (pushButton != null)
            {
                pushButton.ToolTip = "Importeer een 3DBAG CityJSON-bestand als Generic Models.";
                pushButton.Image = LoadImage("BAGImporter.Resources.Icons.3dbag-16.png");
                pushButton.LargeImage = LoadImage("BAGImporter.Resources.Icons.3dbag-32.png");
            }

            panel.AddSeparator();
            PushButtonData creditsButton = new PushButtonData(
                "Credits",
                "Over\n& credits",
                assemblyPath,
                "BAGImporter.Commands.CreditsCommand");

            PushButton creditsPushButton = panel.AddItem(creditsButton) as PushButton;
            if (creditsPushButton != null)
                creditsPushButton.ToolTip = "Credits en licentie-informatie voor 3DBAG Importer.";

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }

        private static BitmapImage LoadImage(string resourceName)
        {
            Assembly assembly = Assembly.GetExecutingAssembly();

            using (Stream stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    return null;

                BitmapImage image = new BitmapImage();
                image.BeginInit();
                image.StreamSource = stream;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.EndInit();
                image.Freeze();

                return image;
            }
        }
    }
}
