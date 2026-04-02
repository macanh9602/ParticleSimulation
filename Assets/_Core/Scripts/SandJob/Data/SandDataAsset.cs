using System.Collections.Generic;
using UnityEngine;

namespace SandJob.Data
{
    [CreateAssetMenu(fileName = "SandData", menuName = "SandJob/Sand Data Asset")]
    public class SandDataAsset : ScriptableObject
    {
        [SerializeField, Min(1)] private int width = 1;
        [SerializeField, Min(1)] private int height = 1;
        [SerializeField, Min(1)] private int bakedUpscaleMultiplier = 1;
        [SerializeField] private Particle[] particles;
        [SerializeField] private List<ColorStat> initialColorStats = new List<ColorStat>();
        [SerializeField, Min(0)] private int totalParticles;

        public int Width => width;
        public int Height => height;
        public int BakedUpscaleMultiplier => bakedUpscaleMultiplier;
        public Particle[] Particles => particles;
        public IReadOnlyList<ColorStat> InitialColorStats => initialColorStats;
        public int TotalParticles => totalParticles;

        public bool IsValid => width > 0
                               && height > 0
                               && particles != null
                               && particles.Length == width * height;

        public void SetData(int width, int height, Particle[] particles, List<ColorStat> initialColorStats, int totalParticles, int bakedUpscaleMultiplier = 1)
        {
            this.width = Mathf.Max(1, width);
            this.height = Mathf.Max(1, height);
            this.bakedUpscaleMultiplier = Mathf.Max(1, bakedUpscaleMultiplier);
            this.particles = particles ?? new Particle[this.width * this.height];
            this.initialColorStats = initialColorStats ?? new List<ColorStat>();
            this.totalParticles = Mathf.Max(0, totalParticles);
        }
    }
}
