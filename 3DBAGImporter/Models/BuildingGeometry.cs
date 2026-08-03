using Autodesk.Revit.DB;
using System.Collections.Generic;

namespace BAGImporter.Models
{
    /// <summary>
    /// Eén volledig 3DBAG gebouw.
    /// </summary>
    public class BuildingGeometry
    {
        /// <summary>
        /// BAG / CityObject id.
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Aantal geometrieën.
        /// </summary>
        public int GeometryCount { get; set; }

        /// <summary>
        /// Alle polygonen van het gebouw.
        /// Iedere polygon bestaat uit XYZ punten.
        /// </summary>
        public List<PolygonFace> Faces { get; }
            = new List<PolygonFace>();

        /// <summary>
        /// Voeg een polygon toe.
        /// </summary>
        public void AddFace(List<XYZ> face)
        {
            if (face == null)
                return;

            if (face.Count < 3)
                return;

            Faces.Add(new PolygonFace(new List<List<XYZ>> { face }));
        }

        public void AddFace(List<List<XYZ>> loops)
        {
            PolygonFace face = new PolygonFace(loops);

            if (face.IsValid)
                Faces.Add(face);
        }

        /// <summary>
        /// Totaal aantal polygonen.
        /// </summary>
        public int FaceCount
        {
            get { return Faces.Count; }
        }

        /// <summary>
        /// Controle of het gebouw geometry bevat.
        /// </summary>
        public bool HasGeometry
        {
            get { return Faces.Count > 0; }
        }
    }
}
