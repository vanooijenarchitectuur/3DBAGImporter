using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace BAGImporter.Models
{
    /// <summary>
    /// Een polygon met een buitenring en optionele binnenringen.
    /// </summary>
    public class PolygonFace
    {
        public List<List<XYZ>> Loops { get; }

        public PolygonFace(List<List<XYZ>> loops)
        {
            Loops = loops;
        }

        public bool IsValid
        {
            get
            {
                return Loops != null && Loops.Count > 0 && Loops[0].Count >= 3;
            }
        }
    }
}
