using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace BAGImporter.Import
{
    /// <summary>
    /// Leest alle polygonen (vertex-indexen) uit één CityJSON Solid.
    /// </summary>
    public static class BoundaryReader
    {
        public static List<List<List<int>>> Read(JObject geometry)
        {
            List<List<List<int>>> polygons = new List<List<List<int>>>();

            JArray boundaries = geometry["boundaries"] as JArray;

            if (boundaries == null)
                return polygons;

            string geometryType = geometry["type"]?.ToString();

            if (geometryType == "Solid")
            {
                // Solid: shells -> faces -> rings -> vertex-indexen.
                foreach (JArray shell in boundaries)
                {
                    foreach (JArray face in shell)
                    {
                        AddFace(face, polygons);
                    }
                }
            }
            else if (geometryType == "MultiSurface")
            {
                // MultiSurface: surfaces -> rings -> vertex-indexen.
                foreach (JArray surface in boundaries)
                {
                    AddFace(surface, polygons);
                }
            }

            return polygons;
        }

        private static void AddFace(
            JArray face,
            List<List<List<int>>> polygons)
        {
            if (face == null || face.Count == 0)
                return;

            List<List<int>> loops = new List<List<int>>();

            foreach (JArray ring in face)
            {
                if (ring == null)
                    continue;

                List<int> polygon = new List<int>();

                foreach (JToken index in ring)
                {
                    if (index.Type == JTokenType.Integer)
                        polygon.Add((int)index);
                }

                if (polygon.Count >= 3)
                    loops.Add(polygon);
            }

            if (loops.Count > 0 && loops[0].Count >= 3)
            {
                polygons.Add(loops);
            }
        }
    }
}
