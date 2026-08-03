using System.IO;
using Newtonsoft.Json.Linq;
using BAGImporter.Models;

namespace BAGImporter.Import
{
    public static class CityJsonReader
    {
        public static CityJsonInfo Read(string filePath)
        {
            string json = File.ReadAllText(filePath);

            JObject obj = JObject.Parse(json);

            JArray vertices = obj["vertices"] as JArray;
            JObject cityObjects = obj["CityObjects"] as JObject;

            CityJsonInfo info = new CityJsonInfo();

            // Version
            info.Version = obj["version"]?.ToString();

            // Vertices
            info.VertexCount = vertices?.Count ?? 0;

            // CityObjects
            info.CityObjectCount = cityObjects?.Count ?? 0;

            // Buildings
            if (cityObjects != null)
            {
                foreach (var item in cityObjects)
                {
                    JObject cityObject = item.Value as JObject;

                    if (cityObject?["type"]?.ToString() == "Building")
                    {
                        info.BuildingCount++;
                    }
                }
            }

            // Transform
            JObject transform = obj["transform"] as JObject;

            if (transform != null)
            {
                JArray scale = transform["scale"] as JArray;
                JArray translate = transform["translate"] as JArray;

                if (scale != null && scale.Count == 3)
                {
                    info.ScaleX = (double)scale[0];
                    info.ScaleY = (double)scale[1];
                    info.ScaleZ = (double)scale[2];
                }

                if (translate != null && translate.Count == 3)
                {
                    info.TranslateX = (double)translate[0];
                    info.TranslateY = (double)translate[1];
                    info.TranslateZ = (double)translate[2];
                }
            }

            // CRS
            JObject metadata = obj["metadata"] as JObject;

            if (metadata != null)
            {
                info.ReferenceSystem = metadata["referenceSystem"]?.ToString();
            }

            return info;
        }
    }
}