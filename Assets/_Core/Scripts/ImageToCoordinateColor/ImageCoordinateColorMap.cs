using System;
using System.Collections.Generic;

namespace Reusable.ImageCoordinateColor
{
    [Serializable]
    public class ImageCoordinateColorMap
    {
        public string sourceName;
        public int width;
        public int height;
        public List<ImageCoordinateColorPoint> points = new List<ImageCoordinateColorPoint>();
    }
}
