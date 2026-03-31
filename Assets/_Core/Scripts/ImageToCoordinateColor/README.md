# Image To Coordinate Color (Unity Runtime)

This module converts a `Texture2D` into reusable data points (2D coordinate + pixel color).
It is runtime-only and can be copied into any Unity project.

## Folder
- Runtime/ImageCoordinateColor.Runtime.asmdef
- Runtime/ImageCoordinateColorPoint.cs
- Runtime/ImageCoordinateColorMap.cs
- Runtime/ImageCoordinateColorSettings.cs
- Runtime/ImageCoordinateColorConverter.cs
- Runtime/ImageCoordinateColorJson.cs

## Quick Use

```csharp
using Reusable.ImageCoordinateColor;
using UnityEngine;

public class SampleUsage : MonoBehaviour
{
    [SerializeField] private Texture2D source;

    private void Start()
    {
        var settings = new ImageCoordinateColorSettings
        {
            ignoreTransparent = true,
            alphaThreshold = 0.1f,
            flipY = false,
            ignoreExactColor = false
        };

        ImageCoordinateColorMap map = ImageCoordinateColorConverter.Convert(source, settings);
        if (map == null)
        {
            return;
        }

        Debug.Log($"Points: {map.points.Count}");

        string json = ImageCoordinateColorJson.ToJson(map);
        Debug.Log(json);
    }
}
```

## Reuse In Another Game
1. Copy folder `Assets/_Reusable/ImageToCoordinateColor` to the new project.
2. Keep the `Runtime` folder and the `.asmdef` file together.
3. Call `ImageCoordinateColorConverter.Convert(...)` from your gameplay code.
4. Optional: serialize with `ImageCoordinateColorJson` if you want offline level data.

## Notes
- `Texture2D` must be readable (`Read/Write Enabled` in import settings).
- If your game needs top-left image origin, set `flipY = true`.
