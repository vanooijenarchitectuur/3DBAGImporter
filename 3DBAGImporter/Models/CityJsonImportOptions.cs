namespace BAGImporter.Models
{
    /// <summary>
    /// Keuzes voor een CityJSON-import.
    /// </summary>
    public class CityJsonImportOptions
    {
        /// <summary>
        /// Standaard 3DBAG-detailniveau voor de eerste werkende import.
        /// </summary>
        public string Lod { get; set; } = "2.2";
    }
}
