using Autodesk.Revit.DB;
using BAGImporter.Models;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace BAGImporter.Import
{
    /// <summary>
    /// Zet de gedeelde CityJSON-vertexbuffer eenmaal om naar Revit-punten,
    /// relatief aan de vaste RD-oorsprong van dit Revit-project.
    /// </summary>
    public static class CityJsonVertexCache
    {
        internal static List<XYZ> Create(
            JArray vertices,
            TransformData transform,
            ProjectOriginData projectOrigin)
        {
            List<XYZ> points = new List<XYZ>(vertices.Count);

            foreach (JArray vertex in vertices)
            {
                if (vertex == null || vertex.Count != 3)
                {
                    points.Add(null);
                    continue;
                }

                double x = UnitUtils.ConvertToInternalUnits(
                    ((double)vertex[0] * transform.ScaleX) + transform.TranslateX - projectOrigin.X,
                    UnitTypeId.Meters);
                double y = UnitUtils.ConvertToInternalUnits(
                    ((double)vertex[1] * transform.ScaleY) + transform.TranslateY - projectOrigin.Y,
                    UnitTypeId.Meters);
                double z = UnitUtils.ConvertToInternalUnits(
                    ((double)vertex[2] * transform.ScaleZ) + transform.TranslateZ - projectOrigin.Z,
                    UnitTypeId.Meters);

                points.Add(new XYZ(x, y, z));
            }

            return points;
        }
    }
}
