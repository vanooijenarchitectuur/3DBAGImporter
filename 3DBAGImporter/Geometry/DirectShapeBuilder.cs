using Autodesk.Revit.UI;
using Autodesk.Revit.DB;
using BAGImporter.Models;
using System.Collections.Generic;

namespace BAGImporter.Geometry
{
    /// <summary>
    /// Bouwt een Revit DirectShape uit een BuildingGeometry.
    /// </summary>
    public static class DirectShapeBuilder
    {
        public static DirectShape Create(
            Document doc,
            BuildingGeometry building,
            ElementId materialId)
        {
            TessellatedShapeBuilder builder = new TessellatedShapeBuilder();

            // CityJSON kan ook open MultiSurfaces bevatten.
            builder.OpenConnectedFaceSet(false);

            foreach (PolygonFace face in building.Faces)
            {
                if (!face.IsValid)
                    continue;

                try
                {
                    List<IList<XYZ>> loops = new List<IList<XYZ>>();

                    foreach (List<XYZ> loop in face.Loops)
                    {
                        loops.Add(loop);
                    }

                    TessellatedFace tessFace =
                        new TessellatedFace(
                            loops,
                            materialId);

                    if (builder.DoesFaceHaveEnoughLoopsAndVertices(tessFace))
                    {
                        builder.AddFace(tessFace);
                    }
                }
                catch
                {
                    // Ongeldige polygon overslaan
                }
            }

            builder.CloseConnectedFaceSet();

            // Een CityJSON-object kan naast een gesloten Solid ook een
            // oppervlaktemesh bevatten. Laat Revit daarom een mesh bouwen
            // wanneer een Solid niet mogelijk is, in plaats van het hele
            // gebouw af te wijzen.
            builder.Target = TessellatedShapeBuilderTarget.AnyGeometry;

            builder.Fallback = TessellatedShapeBuilderFallback.Mesh;

            try
            {
                builder.Build();
            }
            catch (System.Exception ex)
            {
                TaskDialog.Show(
                    "DirectShapeBuilder",
                    ex.ToString());

                return null;
            }

            TessellatedShapeBuilderResult result =
                builder.GetBuildResult();

            DirectShape ds =
                DirectShape.CreateElement(
                    doc,
                    new ElementId(BuiltInCategory.OST_GenericModel));

            ds.ApplicationId = "3DBAG";

            ds.ApplicationDataId = building.Id;

            ds.SetShape(result.GetGeometricalObjects());

            // DirectShape heeft niet in elk Revit-sjabloon een schrijfbare
            // materiaalparameter. Wanneer die er wel is, houden we die gelijk
            // aan het materiaal dat al op de tessellated faces staat.
            Parameter materialParameter =
                ds.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);

            if (materialParameter != null && !materialParameter.IsReadOnly)
                materialParameter.Set(materialId);

            return ds;
        }
    }
}
