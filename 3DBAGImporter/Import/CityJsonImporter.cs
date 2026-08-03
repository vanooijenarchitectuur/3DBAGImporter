using System;
using System.Collections.Generic;
using System.IO;
using Autodesk.Revit.DB;
using BAGImporter.Models;
using BAGImporter.Services;
using Newtonsoft.Json.Linq;

namespace BAGImporter.Import
{
    /// <summary>
    /// Centrale importer voor een 3DBAG CityJSON-bestand.
    /// </summary>
    public static class CityJsonImporter
    {
        public static CityJsonImportResult Import(
            Document doc,
            string filePath,
            CityJsonImportOptions options = null)
        {
            if (doc == null)
                throw new ArgumentNullException("doc");

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("Selecteer een CityJSON-bestand.", "filePath");

            if (options == null)
                options = new CityJsonImportOptions();

            JObject root = JObject.Parse(File.ReadAllText(filePath));
            TransformData transform = TransformData.Read(root);

            JArray vertices = root["vertices"] as JArray;
            if (vertices == null)
                throw new ArgumentException("Dit CityJSON-bestand bevat geen vertices-array.");

            JObject cityObjects = root["CityObjects"] as JObject;
            if (cityObjects == null)
                throw new ArgumentException("Dit CityJSON-bestand bevat geen CityObjects-object.");

            ProjectOriginData projectOrigin = ProjectOriginService.GetOrCreate(doc, transform);
            List<XYZ> vertexPoints = CityJsonVertexCache.Create(vertices, transform, projectOrigin);
            CityJsonImportResult importResult = new CityJsonImportResult();
            ElementId materialId = MaterialService.GetOrCreateDefault(doc);

            foreach (KeyValuePair<string, JToken> item in cityObjects)
            {
                JObject cityObject = item.Value as JObject;

                if (cityObject == null || cityObject["type"]?.ToString() != "Building")
                    continue;

                importResult.BuildingCount++;

                BuildingGeometry building = BuildingReader.Read(
                    item.Key,
                    cityObject,
                    cityObjects,
                    vertexPoints,
                    options.Lod);

                if (!building.HasGeometry)
                {
                    importResult.SkippedBuildingCount++;
                    continue;
                }

                importResult.FaceCount += building.FaceCount;

                if (Geometry.DirectShapeBuilder.Create(doc, building, materialId) != null)
                    importResult.ImportedBuildingCount++;
                else
                    importResult.SkippedBuildingCount++;
            }

            return importResult;
        }
    }
}
