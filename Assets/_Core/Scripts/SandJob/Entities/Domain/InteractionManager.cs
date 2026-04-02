using UnityEngine;
using SandJob.Boostrap;

namespace SandJob.Entities.Domain
{
    /// <summary>
    /// Handles input/erase interactions with the sand grid.
    /// Manages ray casting and brush-based particle removal with upscaling support.
    /// </summary>
    public class InteractionManager
    {
        private SandGrid grid;
        private MeshRenderer displayRenderer;
        private int eraseBrushRadius;
        private int upscaleMultiplier;
        private byte eraseColorMatchThreshold;

        public InteractionManager(SandGrid grid, MeshRenderer displayRenderer, int brushRadius, byte colorThreshold, int upscale = 1)
        {
            this.grid = grid;
            this.displayRenderer = displayRenderer;
            this.eraseBrushRadius = brushRadius;
            this.upscaleMultiplier = Mathf.Max(1, upscale);
            this.eraseColorMatchThreshold = colorThreshold;
        }

        /// <summary>
        /// Update brush radius.
        /// </summary>
        public void SetBrushRadius(int radius)
        {
            eraseBrushRadius = radius;
        }

        /// <summary>
        /// Update color match threshold.
        /// </summary>
        public void SetColorThreshold(byte threshold)
        {
            eraseColorMatchThreshold = threshold;
        }

        /// <summary>
        /// Try to erase sand from a world ray.
        /// </summary>
        public bool TryEraseFromWorldRay(Ray ray, float maxDistance, bool justCheckLowestRow = false)
        {
            if (grid == null || !grid.IsCreated || displayRenderer == null)
                return false;

            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance))
                return false;

            if (!IsDisplayHit(hit))
                return false;

            Vector2 textureCoord = new Vector2(hit.textureCoord.x, justCheckLowestRow ? 0 : hit.textureCoord.y);
            EraseAtTextureCoord(textureCoord);
            return true;
        }

        /// <summary>
        /// Try to erase matching-color particles from a world ray.
        /// </summary>
        public bool TryEraseByColorFromWorldRay(Ray ray, float maxDistance, Color32 targetColor, bool justCheckLowestRow = false)
        {
            if (grid == null || !grid.IsCreated || displayRenderer == null)
                return false;

            if (!Physics.Raycast(ray, out RaycastHit hit, maxDistance))
                return false;

            if (!IsDisplayHit(hit))
                return false;

            Vector2 textureCoord = new Vector2(hit.textureCoord.x, justCheckLowestRow ? 0 : hit.textureCoord.y);
            return EraseByColorAtCoord(textureCoord, targetColor);
        }

        /// <summary>
        /// Erase particles at texture coordinates with brush radius (scaled by upscale multiplier).
        /// </summary>
        public void EraseAtTextureCoord(Vector2 textureCoord)
        {
            int px = (int)(textureCoord.x * grid.Width);
            int py = (int)(textureCoord.y * grid.Height);

            // Scale brush radius by upscale multiplier for finer control
            int scaledRadius = eraseBrushRadius * upscaleMultiplier;

            for (int x = -scaledRadius; x <= scaledRadius; x++)
            {
                for (int y = -scaledRadius; y <= scaledRadius; y++)
                {
                    int tx = px + x;
                    int ty = py + y;

                    int index = grid.GetIndex(tx, ty);
                    if (index >= 0)
                    {
                        grid.SetParticleByIndex(index, SandGrid.CreateEmptyParticle());
                    }
                }
            }
        }

        /// <summary>
        /// Erase particles of matching color at texture coordinates.
        /// </summary>
        public bool EraseByColorAtCoord(Vector2 textureCoord, Color32 targetColor)
        {
            bool erasedAny = false;
            int px = (int)(textureCoord.x * grid.Width);
            int py = (int)(textureCoord.y * grid.Height);

            int scaledRadius = eraseBrushRadius * upscaleMultiplier;

            for (int x = -scaledRadius; x <= scaledRadius; x++)
            {
                for (int y = -scaledRadius; y <= scaledRadius; y++)
                {
                    int tx = px + x;
                    int ty = py + y;

                    int index = grid.GetIndex(tx, ty);
                    if (index < 0)
                        continue;

                    Particle particle = grid.GetParticleByIndex(index);
                    if (IsColorSimilar(particle.Color, targetColor, eraseColorMatchThreshold))
                    {
                        grid.SetParticleByIndex(index, SandGrid.CreateEmptyParticle());
                        erasedAny = true;
                    }
                }
            }

            return erasedAny;
        }

        /// <summary>
        /// Check if two colors are similar within threshold.
        /// </summary>
        private bool IsColorSimilar(Color32 a, Color32 b, byte threshold)
        {
            int rDiff = Mathf.Abs(a.r - b.r);
            int gDiff = Mathf.Abs(a.g - b.g);
            int bDiff = Mathf.Abs(a.b - b.b);
            return rDiff < threshold && gDiff < threshold && bDiff < threshold;
        }

        /// <summary>
        /// Check if raycast hit the display renderer.
        /// </summary>
        private bool IsDisplayHit(RaycastHit hit)
        {
            if (hit.collider == null)
                return false;

            if (hit.collider.transform == displayRenderer.transform)
                return true;

            MeshRenderer hitRenderer = hit.collider.GetComponentInParent<MeshRenderer>();
            return hitRenderer == displayRenderer;
        }
    }
}
