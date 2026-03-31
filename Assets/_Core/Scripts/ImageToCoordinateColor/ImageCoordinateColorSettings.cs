using System;
using UnityEngine;

namespace Reusable.ImageCoordinateColor
{
    [Serializable]
    public class ImageCoordinateColorSettings
    {
        public bool ignoreTransparent = true;
        [Range(0f, 1f)]
        public float alphaThreshold = 0.1f;
        public bool flipY = false;
        public bool ignoreExactColor = false;
        public Color ignoredColor = Color.clear;
        [Range(0f, 1f)]
        public float ignoredColorTolerance = 0.01f;
        [Min(0.001f)]
        public float cellWidth = 1f;
        [Min(0.001f)]
        public float cellHeight = 1f;
    }
}
