using UnityEngine;

namespace Reusable.ImageCoordinateColor
{
    public static class ImageCoordinateColorConverter
    {
        public static ImageCoordinateColorMap Convert(Texture2D texture, ImageCoordinateColorSettings settings = null)
        {
            if (texture == null)
            {
                Debug.LogError("Texture is null. Cannot convert image to coordinate-color map.");
                return null;
            }

            ImageCoordinateColorSettings activeSettings = settings ?? new ImageCoordinateColorSettings();

            ImageCoordinateColorMap map = new ImageCoordinateColorMap
            {
                sourceName = texture.name,
                width = texture.width,
                height = texture.height
            };

            for (int y = 0; y < texture.height; y++)
            {
                for (int x = 0; x < texture.width; x++)
                {
                    Color pixel = texture.GetPixel(x, y);
                    if (ShouldIgnore(pixel, activeSettings, out Color outputColor))
                    {
                        continue;
                    }

                    int mappedY = activeSettings.flipY ? texture.height - 1 - y : y;
                    map.points.Add(new ImageCoordinateColorPoint(new Vector2Int(x, mappedY), outputColor));
                }
            }

            return map;
        }

        private static bool ShouldIgnore(Color pixel, ImageCoordinateColorSettings settings, out Color outputColor)
        {
            outputColor = pixel;
            bool isTransparent = pixel.a < settings.alphaThreshold;

            if (settings.ignoreTransparent && isTransparent)
            {
                return true;
            }

            if (!settings.ignoreTransparent && isTransparent && settings.forceTransparentToColor)
            {
                outputColor = settings.transparentReplacementColor;
            }

            if (!settings.ignoreExactColor)
            {
                return false;
            }

            return IsApproximatelySameColor(pixel, settings.ignoredColor, settings.ignoredColorTolerance);
        }

        private static bool IsApproximatelySameColor(Color a, Color b, float tolerance)
        {
            return Mathf.Abs(a.r - b.r) <= tolerance
                   && Mathf.Abs(a.g - b.g) <= tolerance
                   && Mathf.Abs(a.b - b.b) <= tolerance
                   && Mathf.Abs(a.a - b.a) <= tolerance;
        }
    }
}
