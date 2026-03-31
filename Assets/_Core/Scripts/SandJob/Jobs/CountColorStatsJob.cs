using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

[BurstCompile]
struct CountColorStatsJob : IJob
{
    [ReadOnly] public NativeArray<Particle> grid;
    [ReadOnly] public byte colorTolerance;
    // Key: Color32 packed as uint, Value: number of particles of that color.
    public NativeParallelHashMap<uint, int> colorCounts;

    public void Execute()
    {
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i].Type == 0) continue;

            uint colorKey = ColorToUint(ApplyTolerance(grid[i].Color, colorTolerance));
            if (colorCounts.TryGetValue(colorKey, out int currentCount))
            {
                colorCounts[colorKey] = currentCount + 1;
            }
            else
            {
                colorCounts.TryAdd(colorKey, 1);
            }
        }
    }

    uint ColorToUint(Color32 c)
    {
        return ((uint)c.r << 24)
               | ((uint)c.g << 16)
               | ((uint)c.b << 8)
               | c.a;
    }

    Color32 ApplyTolerance(Color32 c, byte tolerance)
    {
        if (tolerance <= 1)
        {
            return c;
        }

        byte r = QuantizeChannel(c.r, tolerance);
        byte g = QuantizeChannel(c.g, tolerance);
        byte b = QuantizeChannel(c.b, tolerance);
        return new Color32(r, g, b, c.a);
    }

    byte QuantizeChannel(byte value, byte step)
    {
        int half = step / 2;
        int quantized = ((value + half) / step) * step;
        if (quantized > 255)
        {
            quantized = 255;
        }

        return (byte)quantized;
    }
}