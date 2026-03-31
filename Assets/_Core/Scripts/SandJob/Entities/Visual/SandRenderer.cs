using Unity.Jobs;
using UnityEngine;
using SandJob.Boostrap;

namespace SandJob.Entities.Visual
{
    /// <summary>
    /// Handles rendering of grid to display texture.
    /// Converts colorBuffer to texture and applies to material.
    /// </summary>
    public class SandRenderer
    {
        private SandGrid grid;
        private MeshRenderer displayRenderer;
        private Texture2D displayTexture;
        private bool textureCreated;

        public SandRenderer(MeshRenderer displayRenderer, SandGrid grid, int width, int height)
        {
            this.displayRenderer = displayRenderer;
            this.grid = grid;
            this.textureCreated = false;

            InitializeTexture(width, height);
        }

        /// <summary>
        /// Initialize display texture.
        /// </summary>
        private void InitializeTexture(int width, int height)
        {
            if (displayRenderer == null)
                return;

            displayTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            displayTexture.filterMode = FilterMode.Point;
            displayRenderer.material.mainTexture = displayTexture;
            textureCreated = true;
        }

        /// <summary>
        /// Render grid to texture (runs RenderGridJob).
        /// </summary>
        public void RenderGrid(JobHandle dependency)
        {
            if (!textureCreated || grid == null || !grid.IsCreated)
                return;

            var renderJob = new RenderGridJob
            {
                grid = grid.ParticleGrid,
                colorBuffer = grid.ColorBuffer
            };

            JobHandle renderHandle = renderJob.Schedule(grid.ParticleGrid.Length, 64, dependency);
            renderHandle.Complete();

            // Update texture with color buffer
            displayTexture.SetPixelData(grid.ColorBuffer, 0);
            displayTexture.Apply();
        }

        /// <summary>
        /// Cleanup texture on dispose.
        /// </summary>
        public void Dispose()
        {
            if (displayTexture != null)
            {
                Object.Destroy(displayTexture);
            }
        }
    }
}
