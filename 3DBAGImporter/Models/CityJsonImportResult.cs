namespace BAGImporter.Models
{
    /// <summary>
    /// Samenvatting van één CityJSON-import.
    /// </summary>
    public class CityJsonImportResult
    {
        public int BuildingCount { get; set; }

        public int ImportedBuildingCount { get; set; }

        public int SkippedBuildingCount { get; set; }

        public int FaceCount { get; set; }
    }
}
