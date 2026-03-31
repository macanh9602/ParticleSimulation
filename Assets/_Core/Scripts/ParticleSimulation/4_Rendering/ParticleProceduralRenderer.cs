using Sirenix.OdinInspector;
using UnityEngine;

namespace ParticleSim.Rendering
{
    [ExecuteAlways]
    public class ParticleProceduralRenderer : MonoBehaviour
    {
        [Title("Procedural Points (Soft Brush)")]
        [SerializeField] private Material proceduralMaterial;
        [SerializeField, Min(1f)] private float pointSize = 12f;
        [SerializeField, Range(0f, 1f)] private float cornerRadius = 0.35f;
        [SerializeField] private bool scalePointSizeByDpi = true;

        [Title("Post-Process (Metaball)")]
        [SerializeField] private Material postProcessMaterial;
        [SerializeField, Min(0f)] private float threshold = 0.5f;
        [SerializeField, Min(0f)] private float outlineWidth = 0.1f;
        [SerializeField] private Color outlineColor = Color.white;

        [Title("Debug")]
        [SerializeField] private Bounds renderBounds = new Bounds(Vector3.zero, Vector3.one * 100f);

        private ComputeBuffer positionBuffer;
        private ComputeBuffer colourBuffer;
        [SerializeField, ReadOnly] private int particleCount;
        private RenderTexture fluidRenderTexture;

        private static readonly int PositionBufferId = Shader.PropertyToID("_Positions");
        private static readonly int ColourBufferId = Shader.PropertyToID("_Colors");
        private static readonly int PointSizeId = Shader.PropertyToID("_PointSize");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");

        void Awake()
        {
            if (proceduralMaterial == null)
            {
                Shader shader = Shader.Find("ParticleSim/SoftBrushParticles");
                if (shader != null)
                {
                    proceduralMaterial = new Material(shader);
                }
            }

            if (postProcessMaterial == null)
            {
                Shader shader = Shader.Find("ParticleSim/MetaballPostProcess");
                if (shader != null)
                {
                    postProcessMaterial = new Material(shader);
                }
            }
        }

        public void Initialize(ComputeBuffer positions, ComputeBuffer colours, int count)
        {
            positionBuffer = positions;
            colourBuffer = colours;
            particleCount = count;
        }

        public void Clear()
        {
            positionBuffer = null;
            colourBuffer = null;
            particleCount = 0;
        }

        void LateUpdate()
        {
            if (!CanRender())
            {
                return;
            }

            RenderParticles();
        }

        private bool CanRender()
        {
            if (proceduralMaterial == null || postProcessMaterial == null || positionBuffer == null || colourBuffer == null || particleCount <= 0)
            {
                return false;
            }

            return true;
        }

        private void EnsureFluidRenderTexture()
        {
            int width = Screen.width;
            int height = Screen.height;

            // Create or recreate RT if needed
            if (fluidRenderTexture == null || !fluidRenderTexture.IsCreated() ||
                fluidRenderTexture.width != width || fluidRenderTexture.height != height)
            {
                ReleaseFluidRenderTexture();

                fluidRenderTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
                {
                    name = "ParticleFluidRT",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    useMipMap = false,
                    autoGenerateMips = false,
                    antiAliasing = 1
                };
                fluidRenderTexture.Create();
            }
        }

        private void RenderParticles()
        {
            // Ensure fluid RT is ready
            EnsureFluidRenderTexture();

            // Step 1: Render fluid density to RT using SoftBrushParticles shader
            RenderParticlesToFluidTexture();

            // Step 2: Apply post-process (MetaballPostProcess) via OnRenderImage or blit
            ApplyMetaballPostProcess();
        }

        private void RenderParticlesToFluidTexture()
        {
            // Set RenderTexture as active target
            RenderTexture previousRT = RenderTexture.active;
            RenderTexture.active = fluidRenderTexture;

            // Clear to transparent
            GL.Clear(true, true, Color.clear);

            // Setup material and buffers
            proceduralMaterial.SetBuffer(PositionBufferId, positionBuffer);
            proceduralMaterial.SetBuffer(ColourBufferId, colourBuffer);
            proceduralMaterial.SetFloat(PointSizeId, GetAdaptivePointSize());
            proceduralMaterial.SetFloat(CornerRadiusId, cornerRadius);

            // Draw procedural quads directly to RT
            Graphics.DrawProceduralNow(MeshTopology.Triangles, particleCount * 6, 1);

            // Restore previous RT
            RenderTexture.active = previousRT;
        }

        private void ApplyMetaballPostProcess()
        {
            if (postProcessMaterial == null || fluidRenderTexture == null)
            {
                return;
            }

            // Setup post-process parameters
            postProcessMaterial.SetTexture("_MainTex", fluidRenderTexture);
            postProcessMaterial.SetFloat("_Threshold", threshold);
            postProcessMaterial.SetFloat("_OutlineWidth", outlineWidth);
            postProcessMaterial.SetColor("_OutlineColor", outlineColor);

            // Draw to screen using post-process
            Graphics.Blit(fluidRenderTexture, (RenderTexture)null, postProcessMaterial);
        }

        private float GetAdaptivePointSize()
        {
            if (!scalePointSizeByDpi)
            {
                return pointSize;
            }

            float dpi = Screen.dpi > 0f ? Screen.dpi : 160f;
            float dpiScale = Mathf.Clamp(dpi / 160f, 1f, 2.5f);
            return pointSize * dpiScale;
        }

        void OnDisable()
        {
            Clear();
            ReleaseFluidRenderTexture();
        }

        void OnDestroy()
        {
            ReleaseFluidRenderTexture();
        }

        private void ReleaseFluidRenderTexture()
        {
            if (fluidRenderTexture == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(fluidRenderTexture);
            }
            else
            {
                DestroyImmediate(fluidRenderTexture);
            }

            fluidRenderTexture = null;
        }


#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            // Đổi màu viền để dễ nhìn trong Scene View
            Gizmos.color = Color.yellow;

            // Vẽ một khối lập phương dạng lưới (wireframe) dựa trên renderBounds
            Gizmos.DrawWireCube(renderBounds.center, renderBounds.size);

            // Tùy chọn: Vẽ thêm một điểm nhỏ ở tâm để dễ định vị
            Gizmos.color = new Color(1f, 1f, 0f, 0.5f);
            Gizmos.DrawSphere(renderBounds.center, 0.5f);
        }
#endif
    }
}
