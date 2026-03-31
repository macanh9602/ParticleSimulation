using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

[BurstCompile]
struct ResetUpdateFlagJob : IJobParallelFor
{
    public NativeArray<Particle> grid;
    public void Execute(int i)
    {
        Particle p = grid[i];
        p.IsUpdated = false;
        grid[i] = p;
    }
}