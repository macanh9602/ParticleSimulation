using UnityEngine;

namespace Reusable.ImageCoordinateColor
{
    public static class ImageCoordinateColorJson
    {
        public static string ToJson(ImageCoordinateColorMap map, bool prettyPrint = true)
        {
            if (map == null)
            {
                Debug.LogError("Map is null. Cannot convert to JSON.");
                return string.Empty;
            }

            return JsonUtility.ToJson(map, prettyPrint);
        }

        public static ImageCoordinateColorMap FromJson(string json)
        {
            if (string.IsNullOrEmpty(json))
            {
                Debug.LogError("JSON is empty. Cannot parse coordinate-color map.");
                return null;
            }

            return JsonUtility.FromJson<ImageCoordinateColorMap>(json);
        }
    }
}
