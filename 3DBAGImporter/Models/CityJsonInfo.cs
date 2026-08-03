namespace BAGImporter.Models
{
    public class CityJsonInfo
    {
        public string Version { get; set; }

        public int VertexCount { get; set; }

        public int CityObjectCount { get; set; }

        public int BuildingCount { get; set; }

        public string ReferenceSystem { get; set; }

        public double ScaleX { get; set; }
        public double ScaleY { get; set; }
        public double ScaleZ { get; set; }

        public double TranslateX { get; set; }
        public double TranslateY { get; set; }
        public double TranslateZ { get; set; }
    }
}