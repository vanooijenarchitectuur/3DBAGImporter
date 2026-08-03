using Autodesk.Revit.DB;

namespace BAGImporter.Services
{
    /// <summary>
    /// Levert het standaardmateriaal voor geïmporteerde 3DBAG-geometrie.
    /// </summary>
    public static class MaterialService
    {
        public const string DefaultMaterialName = "3DBAG";

        private const string LegacyDefaultMaterialName = "3DBAG - Default";
        private const string LegacyBlueMaterialName = "3DBAG Blauw";

        public static ElementId GetOrCreateDefault(Document doc)
        {
            Material legacyMaterial = null;
            FilteredElementCollector collector =
                new FilteredElementCollector(doc).OfClass(typeof(Material));

            foreach (Material material in collector)
            {
                if (material.Name == DefaultMaterialName)
                    return Configure(material).Id;

                if (material.Name == LegacyDefaultMaterialName ||
                    material.Name == LegacyBlueMaterialName)
                    legacyMaterial = material;
            }

            if (legacyMaterial != null)
            {
                legacyMaterial.Name = DefaultMaterialName;
                return Configure(legacyMaterial).Id;
            }

            ElementId materialId = Material.Create(doc, DefaultMaterialName);
            Material defaultMaterial = doc.GetElement(materialId) as Material;

            return Configure(defaultMaterial).Id;
        }

        private static Material Configure(Material material)
        {
            material.Color = new Color(192, 192, 192);
            return material;
        }
    }
}
