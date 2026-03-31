using Unity.Collections;
using Unity.Jobs;

namespace SandJob.Boostrap
{
    /// <summary>
    /// Manages the physics simulation job pipeline.
    /// Orchestrates UpdateSandJob → ResetUpdateFlagJob execution with proper dependency chaining.
    /// </summary>
    public class SimulationProcessor
    {
        private SandGrid grid;
        private int diagonalSlideChancePercent;
        private bool randomizeScanDirection;
        private int randomSeed;

        public SimulationProcessor(SandGrid grid, int diagonalSlidePercent, bool randomizeScan, int seed)
        {
            this.grid = grid;
            this.diagonalSlideChancePercent = diagonalSlidePercent;
            this.randomizeScanDirection = randomizeScan;
            this.randomSeed = seed;
        }

        /// <summary>
        /// Update simulation settings.
        /// </summary>
        public void UpdateSettings(int diagonalSlidePercent, bool randomizeScan, int seed)
        {
            this.diagonalSlideChancePercent = diagonalSlidePercent;
            this.randomizeScanDirection = randomizeScan;
            this.randomSeed = seed;
        }

        /// <summary>
        /// Execute simulation for given number of substeps.
        /// Returns whether grid was modified.
        /// </summary>
        public bool Simulate(int substeps, uint frameCount, out NativeReference<int> gridChangedRef)
        {
            gridChangedRef = new NativeReference<int>(Allocator.TempJob);
            gridChangedRef.Value = 0;

            if (grid == null || !grid.IsCreated)
                return false;

            JobHandle chain = default;

            // Run substeps with job chaining
            for (int step = 0; step < substeps; step++)
            {
                var updateJob = new UpdateSandJob
                {
                    width = grid.Width,
                    height = grid.Height,
                    grid = grid.ParticleGrid,
                    hasGridChanged = gridChangedRef,
                    diagonalSlideChancePercent = diagonalSlideChancePercent,
                    randomizeScanDirection = randomizeScanDirection,
                    frameSeed = (uint)(randomSeed + frameCount * 73856093 + step * 19349663)
                };

                JobHandle updateHandle = updateJob.Schedule(chain);

                var resetJob = new ResetUpdateFlagJob
                {
                    grid = grid.ParticleGrid
                };

                chain = resetJob.Schedule(grid.ParticleGrid.Length, 64, updateHandle);
            }

            // Wait for all jobs to complete
            chain.Complete();

            return gridChangedRef.Value != 0;
        }
    }
}
