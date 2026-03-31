using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

[BurstCompile]
struct CountParticlesJob : IJob
{
    [ReadOnly] public NativeArray<Particle> grid;
    public NativeReference<int> remainingCount;

    public void Execute()
    {
        int count = 0;
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i].Type != 0)
            {
                count++;
            }
        }

        remainingCount.Value = count;
    }
}