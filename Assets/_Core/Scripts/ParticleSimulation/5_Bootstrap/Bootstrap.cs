using ParticleSim.Core;
using ParticleSim.GPU;
using ParticleSim.Rendering;
using Reusable.ImageCoordinateColor;
using Unity.Mathematics;
using UnityEngine;

namespace ParticleSim.Sample
{
    public class Bootstrap : MonoBehaviour
    {
        [SerializeField] private Texture2D image;
        [SerializeField] private ParticleProceduralRenderer particleRenderer;
        [SerializeField] private Vector2 spawnCentre = Vector2.zero;
        [SerializeField] private Vector2 spawnSize = Vector2.one;
        [SerializeField] private float jitterStr = 0f;

        //Buffers]
        public ComputeBuffer positionBuffer { get; private set; }
        public ComputeBuffer colourBuffer { get; private set; }

        public int numParticles { get; private set; }

        void Start()
        {
            ParticleSpawnData data = GetDataFromImage();
            numParticles = data.positions.Length;
            // Create and upload GPU data for all particles.
            positionBuffer = ComputeHelper.CreateStructuredBuffer(data.positions);

            float4[] colors = new float4[numParticles];
            for (int i = 0; i < numParticles; i++)
            {
                Color c = data.colors[i];
                colors[i] = new float4(c.r, c.g, c.b, c.a);
            }

            colourBuffer = ComputeHelper.CreateStructuredBuffer(colors);

            if (particleRenderer == null)
            {
                particleRenderer = GetComponent<ParticleProceduralRenderer>();
            }

            if (particleRenderer != null)
            {
                particleRenderer.Initialize(positionBuffer, colourBuffer, numParticles);
            }

        }

        void OnDestroy()
        {
            ComputeHelper.Release(positionBuffer, colourBuffer);
            positionBuffer = null;
            colourBuffer = null;

        }
        ParticleSpawnData GetDataFromImage()
        {
            var map = ImageCoordinateColorConverter.Convert(image);
            ParticleSpawnData data = new ParticleSpawnData(map.points.Count);

            float widthDenominator = Mathf.Max(1, map.width - 1);
            float heightDenominator = Mathf.Max(1, map.height - 1);

            var rng = new Unity.Mathematics.Random(42);

            for (int i = 0; i < map.points.Count; i++)
            {
                ImageCoordinateColorPoint point = map.points[i];
                float tx = map.width <= 1 ? 0.5f : point.coordinate.x / widthDenominator;
                float ty = map.height <= 1 ? 0.5f : point.coordinate.y / heightDenominator;

                float angle = (float)rng.NextDouble() * Mathf.PI * 2;
                Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                Vector2 jitter = dir * jitterStr * ((float)rng.NextDouble() - 0.5f);

                data.positions[i] = new Vector2((tx - 0.5f) * spawnSize.x, (ty - 0.5f) * spawnSize.y) + jitter + spawnCentre;
                data.colors[i] = map.points[i].color;
            }
            return data;
        }


    }
}
