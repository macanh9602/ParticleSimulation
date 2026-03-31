using UnityEngine;
using Unity.Collections;
using Unity.Jobs;
using Sirenix.OdinInspector;
using SandJob.Boostrap;

namespace SandJob.Management
{
    /// <summary>
    /// Handles debug functionality and utilities.
    /// Provides buttons and hotkeys for debug operations.
    /// </summary>
    public class DebugTools
    {
        private SandJob.Boostrap.SandGrid grid;
        private ColorStatsTracker statsTracker;

        public DebugTools(SandJob.Boostrap.SandGrid grid, ColorStatsTracker statsTracker)
        {
            this.grid = grid;
            this.statsTracker = statsTracker;
        }

        /// <summary>
        /// Clear all particles and reset stats.
        /// </summary>
        public int ClearAllParticles(Color32 emptyCellColor)
        {
            if (!grid.IsCreated)
                return 0;

            Particle empty = SandGrid.CreateEmptyParticle(emptyCellColor);
            grid.ClearAll(empty);

            statsTracker.ColorStatsDirty = true;
            int count = statsTracker.UpdateStats();

            Debug.Log($"[DebugTools] Cleared all particles. Remaining: {count}");
            return count;
        }

        /// <summary>
        /// Count particles using job.
        /// </summary>
        public int CountParticles()
        {
            if (!grid.IsCreated)
                return 0;

            NativeReference<int> countRef = new NativeReference<int>(Allocator.TempJob);
            countRef.Value = 0;

            var countJob = new CountParticlesJob
            {
                grid = grid.ParticleGrid,
                remainingCount = countRef
            };

            JobHandle handle = countJob.Schedule();
            handle.Complete();

            int count = countRef.Value;
            countRef.Dispose();

            //Debug.Log($"[DebugTools] Particle count: {count}");
            return count;
        }

        /// <summary>
        /// Force color stats update.
        /// </summary>
        public void ForceStatsUpdate()
        {
            statsTracker.ColorStatsDirty = true;
            statsTracker.UpdateStats();
            Debug.Log("[DebugTools] Color stats updated");
        }
    }
}
