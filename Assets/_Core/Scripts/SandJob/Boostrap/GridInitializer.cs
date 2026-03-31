using UnityEngine;
using Reusable.ImageCoordinateColor;

namespace SandJob.Boostrap
{
    /// <summary>
    /// Handles grid initialization from artwork texture.
    /// Converts texture pixels to sand particles with color preservation.
    /// </summary>
    public class GridInitializer
    {
        private ImageCoordinateColorSettings colorSettings;

        public GridInitializer()
        {
            colorSettings = new ImageCoordinateColorSettings
            {
                ignoreTransparent = true,
                alphaThreshold = 0.1f,
                flipY = false,
                ignoreExactColor = false
            };
        }

        /// <summary>
        /// Initialize grid from artwork texture with optional upscaling.
        /// Each texture pixel can be expanded to upscaleMultiplier x upscaleMultiplier particles.
        /// </summary>
        /// <param name="grid">Target grid to populate</param>
        /// <param name="artworkTexture">Source texture</param>
        /// <param name="upscaleMultiplier">How many times to expand each pixel (1=no upscale, 2=2x2=4 particles/pixel)</param>
        /// <returns>Number of particles placed</returns>
        public int InitializeFromArtwork(SandGrid grid, Texture2D artworkTexture, int upscaleMultiplier = 1)
        {
            if (grid == null || !grid.IsCreated || artworkTexture == null)
                return 0;

            if (upscaleMultiplier < 1)
                upscaleMultiplier = 1;

            ImageCoordinateColorMap map = ImageCoordinateColorConverter.Convert(artworkTexture, colorSettings);
            if (map == null)
                return 0;

            int particlesPlaced = 0;

            for (int i = 0; i < map.points.Count; i++)
            {
                var point = map.points[i];
                int baseX = point.coordinate.x;
                int baseY = point.coordinate.y;
                Color32 pixelColor = (Color32)point.color;

                // Upscale: each pixel becomes upscaleMultiplier x upscaleMultiplier particles
                for (int dz = 0; dz < upscaleMultiplier; dz++)
                {
                    for (int dx = 0; dx < upscaleMultiplier; dx++)
                    {
                        int x = baseX * upscaleMultiplier + dx;
                        int y = baseY * upscaleMultiplier + dz;

                        int index = grid.GetIndex(x, y);
                        if (index < 0)
                            continue;

                        Particle particle = SandGrid.CreateSandParticle(pixelColor);
                        grid.SetParticleByIndex(index, particle);
                        particlesPlaced++;
                    }
                }
            }

            return particlesPlaced;
        }
    }
}
