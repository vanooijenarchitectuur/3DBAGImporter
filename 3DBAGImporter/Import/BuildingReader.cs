using Autodesk.Revit.DB;
using Newtonsoft.Json.Linq;
using BAGImporter.Models;
using System.Collections.Generic;

namespace BAGImporter.Import
{
    /// <summary>
    /// Leest één Building uit een 3DBAG CityJSON bestand.
    /// </summary>
    public static class BuildingReader
    {
        public static BuildingGeometry Read(
            string buildingId,
            JObject building,
            JObject cityObjects,
            List<XYZ> vertices,
            string lod)
        {
            BuildingGeometry result = new BuildingGeometry();

            result.Id = buildingId;

            // CityJSON staat geometrie rechtstreeks op Building én op
            // BuildingPart toe. Lees beide varianten.
            ReadBuildingPart(building, vertices, lod, result);

            JArray children = building["children"] as JArray;

            if (children == null)
                return result;

            foreach (JToken child in children)
            {
                string childId = child.ToString();

                JObject buildingPart = cityObjects[childId] as JObject;

                if (buildingPart == null)
                    continue;

                if (buildingPart["type"]?.ToString() != "BuildingPart")
                    continue;

                ReadBuildingPart(
                    buildingPart,
                    vertices,
                    lod,
                    result);
            }

            return result;
        }

        private static void ReadBuildingPart(
            JObject buildingPart,
            List<XYZ> vertices,
            string lod,
            BuildingGeometry result)
        {
            JArray geometryArray = buildingPart["geometry"] as JArray;

            if (geometryArray == null)
                return;

            result.GeometryCount += geometryArray.Count;

            foreach (JObject geometry in geometryArray)
            {
                string geometryType = geometry["type"]?.ToString();

                // De 3DBAG gebruikt zowel gesloten Solids als MultiSurfaces.
                if (geometryType != "Solid" && geometryType != "MultiSurface")
                    continue;

                if (geometry["lod"]?.ToString() != lod)
                    continue;

                // Polygonen lezen
                List<List<List<int>>> polygons = BoundaryReader.Read(geometry);

                foreach (List<List<int>> polygon in polygons)
                {
                    List<List<XYZ>> loops = new List<List<XYZ>>();

                    foreach (List<int> ring in polygon)
                    {
                        List<XYZ> loop = ReadFace(
                            ring,
                            vertices);

                        if (loop.Count >= 3)
                            loops.Add(loop);
                    }

                    result.AddFace(loops);
                }
            }
        }

        private static List<XYZ> ReadFace(
            List<int> polygon,
            List<XYZ> vertices)
        {
            List<XYZ> points = new List<XYZ>();

            foreach (int index in polygon)
            {
                if (index < 0 || index >= vertices.Count)
                    continue;

                XYZ vertex = vertices[index];

                if (vertex == null)
                    continue;

                points.Add(vertex);
            }

            return points;
        }
    }
}
