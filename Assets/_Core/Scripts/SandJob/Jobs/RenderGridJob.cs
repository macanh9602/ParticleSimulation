using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

[BurstCompile]
struct RenderGridJob : IJobParallelFor
{
    [ReadOnly] public NativeArray<Particle> grid;
    public NativeArray<Color32> colorBuffer;

    public void Execute(int index)
    {
        colorBuffer[index] = grid[index].Color;
    }
}
