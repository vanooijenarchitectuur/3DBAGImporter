using System;
using Newtonsoft.Json.Linq;

namespace BAGImporter.Models
{
    /// <summary>
    /// CityJSON-transform inclusief de RD-referentiepositie van de tegel.
    /// </summary>
    public class TransformData
    {
        public double ScaleX { get; private set; }

        public double ScaleY { get; private set; }

        public double ScaleZ { get; private set; }

        public double TranslateX { get; private set; }

        public double TranslateY { get; private set; }

        public double TranslateZ { get; private set; }

        public static TransformData Read(JObject root)
        {
            JObject transform = root["transform"] as JObject;
            JArray scale = transform == null ? null : transform["scale"] as JArray;
            JArray translate = transform == null ? null : transform["translate"] as JArray;

            if (scale == null || scale.Count != 3 || translate == null || translate.Count != 3)
            {
                throw new ArgumentException(
                    "Dit bestand bevat geen geldige CityJSON-transform (scale en translate met drie waarden zijn vereist).");
            }

            TransformData result = new TransformData();
            result.ScaleX = ReadNumber(scale[0], "scale[0]");
            result.ScaleY = ReadNumber(scale[1], "scale[1]");
            result.ScaleZ = ReadNumber(scale[2], "scale[2]");
            result.TranslateX = ReadNumber(translate[0], "translate[0]");
            result.TranslateY = ReadNumber(translate[1], "translate[1]");
            result.TranslateZ = ReadNumber(translate[2], "translate[2]");

            if (result.ScaleX == 0 || result.ScaleY == 0 || result.ScaleZ == 0)
                throw new ArgumentException("De CityJSON-transform bevat een schaalwaarde van nul.");

            return result;
        }

        private static double ReadNumber(JToken token, string name)
        {
            double value;

            if (token == null || !double.TryParse(token.ToString(), out value))
                throw new ArgumentException("CityJSON-transform bevat geen geldig getal voor " + name + ".");

            return value;
        }
    }
}
