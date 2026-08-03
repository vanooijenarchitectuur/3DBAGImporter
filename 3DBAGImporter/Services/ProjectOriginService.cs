using System;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.ExtensibleStorage;
using BAGImporter.Models;

namespace BAGImporter.Services
{
    /// <summary>
    /// Slaat de RD-oorsprong van de eerste 3DBAG-tegel op in het Revit-project.
    /// Zo gebruiken alle latere imports exact dezelfde lokale referentie.
    /// </summary>
    internal static class ProjectOriginService
    {
        private static readonly Guid SchemaId = new Guid("B5D4A18A-0A88-4C10-9710-8E571159F5C3");
        private const string FieldX = "RdOriginX";
        private const string FieldY = "RdOriginY";
        private const string FieldZ = "RdOriginZ";

        public static ProjectOriginData GetOrCreate(Document document, TransformData transform)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            Schema schema = GetSchema();
            ProjectInfo projectInfo = document.ProjectInformation;
            Entity entity = projectInfo.GetEntity(schema);

            if (entity.IsValid())
            {
                return new ProjectOriginData(
                    entity.Get<double>(schema.GetField(FieldX), UnitTypeId.Meters),
                    entity.Get<double>(schema.GetField(FieldY), UnitTypeId.Meters),
                    entity.Get<double>(schema.GetField(FieldZ), UnitTypeId.Meters));
            }

            ProjectOriginData origin = new ProjectOriginData(
                transform.TranslateX,
                transform.TranslateY,
                transform.TranslateZ);

            Entity newEntity = new Entity(schema);
            newEntity.Set(schema.GetField(FieldX), origin.X, UnitTypeId.Meters);
            newEntity.Set(schema.GetField(FieldY), origin.Y, UnitTypeId.Meters);
            newEntity.Set(schema.GetField(FieldZ), origin.Z, UnitTypeId.Meters);
            projectInfo.SetEntity(newEntity);

            return origin;
        }

        private static Schema GetSchema()
        {
            Schema existingSchema = Schema.Lookup(SchemaId);
            if (existingSchema != null)
                return existingSchema;

            SchemaBuilder builder = new SchemaBuilder(SchemaId);
            builder.SetSchemaName("BAGImporterProjectOrigin");
            builder.SetReadAccessLevel(AccessLevel.Public);
            builder.SetWriteAccessLevel(AccessLevel.Public);
            // RD-coördinaten zijn lengtes. Revit vereist die specificatie
            // expliciet voor numerieke velden in Extensible Storage.
            builder.AddSimpleField(FieldX, typeof(double)).SetSpec(SpecTypeId.Length);
            builder.AddSimpleField(FieldY, typeof(double)).SetSpec(SpecTypeId.Length);
            builder.AddSimpleField(FieldZ, typeof(double)).SetSpec(SpecTypeId.Length);
            return builder.Finish();
        }
    }
}
