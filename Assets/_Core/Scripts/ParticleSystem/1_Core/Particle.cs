using Unity.Mathematics;
using UnityEngine;

namespace ParticleSim.Core
{
    public struct Particle
    {
        public Vector3 Position;
        public Color Color;

    }

    public struct ParticleSpawnData
    {
        public float2[] positions;
        public float2[] velocities;
        public Color[] colors;

        public ParticleSpawnData(int num)
        {
            positions = new float2[num];
            velocities = new float2[num];
            colors = new Color[num];
        }
    }
}
