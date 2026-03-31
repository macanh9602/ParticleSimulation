using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

[BurstCompile]
struct UpdateSandJob : IJob
{
    public int width;
    public int height;
    public NativeArray<Particle> grid;
    public NativeReference<int> hasGridChanged;
    public int diagonalSlideChancePercent;
    public bool randomizeScanDirection;
    public uint frameSeed;

    public void Execute()
    {
        for (int y = 1; y < height; y++)
        {
            bool scanLeftToRight = !randomizeScanDirection || Hash01((uint)y + frameSeed * 17u) < 0.5f;
            if (scanLeftToRight)
            {
                for (int x = 0; x < width; x++)
                {
                    int i = y * width + x;
                    Particle p = grid[i];

                    if (p.Type == 1 && !p.IsUpdated)
                    {
                        UpdateParticle(x, y, i);
                    }
                }
            }
            else
            {
                for (int x = width - 1; x >= 0; x--)
                {
                    int i = y * width + x;
                    Particle p = grid[i];

                    if (p.Type == 1 && !p.IsUpdated)
                    {
                        UpdateParticle(x, y, i);
                    }
                }
            }
        }
    }

    void UpdateParticle(int x, int y, int index)
    {
        int below = (y - 1) * width + x;

        if (grid[below].Type == 0)
        {
            Swap(index, below);
        }
        // 2. Rơi chéo (Sử dụng ngẫu nhiên trái/phải để tránh lệch một bên)
        else
        {
            if (!CanSlideDiagonally(x, y))
            {
                return;
            }

            bool canLeft = x > 0 && grid[(y - 1) * width + (x - 1)].Type == 0;
            bool canRight = x < width - 1 && grid[(y - 1) * width + (x + 1)].Type == 0;

            if (!canLeft && !canRight)
            {
                return;
            }

            // Dùng parity để cân bằng ưu tiên trái/phải mà không cần RNG không xác định trong Burst.
            bool preferLeft = Hash01((uint)(x * 73856093) ^ (uint)(y * 19349663) ^ frameSeed) < 0.5f;

            if (canLeft && canRight)
            {
                int target = preferLeft
                    ? (y - 1) * width + (x - 1)
                    : (y - 1) * width + (x + 1);

                Swap(index, target);
                return;
            }

            if (canLeft)
            {
                Swap(index, (y - 1) * width + (x - 1));
                return;
            }

            if (canRight)
            {
                Swap(index, (y - 1) * width + (x + 1));
            }
        }
    }

    bool CanSlideDiagonally(int x, int y)
    {
        if (diagonalSlideChancePercent >= 100)
        {
            return true;
        }

        if (diagonalSlideChancePercent <= 0)
        {
            return false;
        }

        float roll = Hash01((uint)(x * 83492791) ^ (uint)(y * 2971215073) ^ frameSeed ^ 0x9E3779B9u);
        return roll <= diagonalSlideChancePercent * 0.01f;
    }

    float Hash01(uint value)
    {
        value ^= 2747636419u;
        value *= 2654435769u;
        value ^= value >> 16;
        value *= 2654435769u;
        value ^= value >> 16;
        return (value & 0x00FFFFFFu) / 16777215f;
    }

    void Swap(int a, int b)
    {
        Particle temp = grid[a];
        temp.IsUpdated = true;
        grid[a] = grid[b];
        grid[b] = temp;
        hasGridChanged.Value = 1;
    }
}