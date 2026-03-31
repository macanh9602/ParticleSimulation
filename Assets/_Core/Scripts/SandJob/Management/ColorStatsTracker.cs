using Unity.Collections;
using Unity.Jobs;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;

namespace SandJob.Management
{
    /// <summary>
    /// Tracks and manages color statistics for grid particles.
    /// Implements dirty-flag pattern to minimize job execution.
    /// </summary>
    public class ColorStatsTracker
    {
        private SandJob.Boostrap.SandGrid grid;
        private byte colorStatsTolerance;
        public List<ColorStat> ColorStats { get; private set; }
        public int RemainingParticles { get; private set; }
        public bool ColorStatsDirty { get; set; }

        public ColorStatsTracker(SandJob.Boostrap.SandGrid grid, byte tolerance)
        {
            this.grid = grid;
            this.colorStatsTolerance = tolerance;
            this.ColorStats = new List<ColorStat>();
            this.ColorStatsDirty = true;
            this.RemainingParticles = 0;
        }

        /// <summary>
        /// Update tolerance for color grouping.
        /// </summary>
        public void SetTolerance(byte tolerance)
        {
            colorStatsTolerance = tolerance;
            ColorStatsDirty = true;
        }

        /// <summary>
        /// Update color statistics (runs CountColorStatsJob).
        /// Returns total particle count.
        /// </summary>
        public int UpdateStats()
        {
            if (!grid.IsCreated)
            {
                ColorStats.Clear();
                RemainingParticles = 0;
                return 0;
            }

            NativeParallelHashMap<uint, int> colorCounts = new NativeParallelHashMap<uint, int>(grid.ParticleGrid.Length, Allocator.TempJob);

            var countColorStatsJob = new CountColorStatsJob
            {
                grid = grid.ParticleGrid,
                colorTolerance = colorStatsTolerance,
                colorCounts = colorCounts
            };

            JobHandle handle = countColorStatsJob.Schedule();
            handle.Complete();

            int totalParticles = 0;
            foreach (var kv in colorCounts)
            {
                totalParticles += kv.Value;
            }

            RemainingParticles = totalParticles;

            if (totalParticles == 0)
            {
                ColorStats.Clear();
                colorCounts.Dispose();
                return 0;
            }

            // Build stats list
            ColorStats.Clear();
            foreach (var kv in colorCounts)
            {
                int count = kv.Value;
                ColorStats.Add(new ColorStat
                {
                    color = UintToColor(kv.Key),
                    count = count,
                    percentage = (float)count / totalParticles * 100f
                });
            }

            // Sort by count descending
            ColorStats.Sort((a, b) => b.count.CompareTo(a.count));
            colorCounts.Dispose();

            ColorStatsDirty = false;
            return totalParticles;
        }

        /// <summary>
        /// Convert uint color to Color32.
        /// </summary>
        private Color32 UintToColor(uint packed)
        {
            byte r = (byte)((packed >> 24) & 0xFF);
            byte g = (byte)((packed >> 16) & 0xFF);
            byte b = (byte)((packed >> 8) & 0xFF);
            byte a = (byte)(packed & 0xFF);
            return new Color32(r, g, b, a);
        }
    }
}
