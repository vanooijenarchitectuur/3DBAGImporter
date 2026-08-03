namespace BAGImporter.Models
{
    /// <summary>
    /// De vaste RD-referentie die voor alle 3DBAG-imports in één Revit-project wordt gebruikt.
    /// </summary>
    internal sealed class ProjectOriginData
    {
        public ProjectOriginData(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public double X { get; }

        public double Y { get; }

        public double Z { get; }
    }
}
