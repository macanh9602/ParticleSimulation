using Unity.Collections;
using UnityEngine;

namespace SandJob.Boostrap
{
    /// <summary>
    /// Container for grid data and native memory management.
    /// Owns NativeArray allocations and handles lifecycle.
    /// </summary>
    public class SandGrid
    {
        private NativeArray<Particle> grid;
        private NativeArray<Color32> colorBuffer;

        public int Width { get; private set; }
        public int Height { get; private set; }

        public NativeArray<Particle> ParticleGrid => grid;
        public NativeArray<Color32> ColorBuffer => colorBuffer;

        public bool IsCreated => grid.IsCreated && colorBuffer.IsCreated;

        public SandGrid(int width, int height, int upScale = 4)
        {
            Width = width;
            Height = height;

            grid = new NativeArray<Particle>(width * height, Allocator.Persistent);
            colorBuffer = new NativeArray<Color32>(width * height, Allocator.Persistent);
        }

        /// <summary>
        /// Get grid index from 2D coordinates.
        /// </summary>
        public int GetIndex(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return -1;

            return y * Width + x;
        }

        /// <summary>
        /// Get particle at grid coordinates. Returns empty particle if out of bounds.
        /// </summary>
        public Particle GetParticle(int x, int y)
        {
            int index = GetIndex(x, y);
            if (index < 0) return CreateEmptyParticle();
            return grid[index];
        }

        /// <summary>
        /// Set particle at grid coordinates.
        /// </summary>
        public void SetParticle(int x, int y, Particle particle)
        {
            int index = GetIndex(x, y);
            if (index >= 0)
                grid[index] = particle;
        }

        /// <summary>
        /// Get particle by index.
        /// </summary>
        public Particle GetParticleByIndex(int index)
        {
            if (index < 0 || index >= grid.Length)
                return CreateEmptyParticle();
            return grid[index];
        }

        /// <summary>
        /// Set particle by index.
        /// </summary>
        public void SetParticleByIndex(int index, Particle particle)
        {
            if (index >= 0 && index < grid.Length)
                grid[index] = particle;
        }

        /// <summary>
        /// Clear all particles to empty state.
        /// </summary>
        public void ClearAll(Particle emptyCellTemplate)
        {
            for (int i = 0; i < grid.Length; i++)
            {
                grid[i] = emptyCellTemplate;
            }
        }

        /// <summary>
        /// Create empty particle with given color.
        /// </summary>
        public static Particle CreateEmptyParticle(Color32? color = null)
        {
            return new Particle
            {
                Type = 0,
                Color = color ?? new Color32(0, 0, 0, 0),
                VelocityY = 0,
                IsUpdated = false
            };
        }

        /// <summary>
        /// Create sand particle with given color.
        /// </summary>
        public static Particle CreateSandParticle(Color32 sourceColor)
        {
            return new Particle
            {
                Type = 1,
                Color = sourceColor,
                VelocityY = 0,
                IsUpdated = false
            };
        }

        /// <summary>
        /// Dispose native arrays.
        /// </summary>
        public void Dispose()
        {
            if (grid.IsCreated)
                grid.Dispose();

            if (colorBuffer.IsCreated)
                colorBuffer.Dispose();
        }
    }
}
