using Sirenix.OdinInspector;
using UnityEngine;

namespace ParticleSim.Rendering
{
    [ExecuteAlways]
    public class ParticleProceduralRenderer : MonoBehaviour
    {
        [Title("Pass 1 - Soft Brush")]
        [SerializeField] private Material brushMaterial;
        [SerializeField, Min(1f)] private float pointSize = 12f;
        [SerializeField, Range(0.25f, 1f)] private float renderScale = 0.6f;
        [SerializeField] private bool scalePointSizeByDpi = true;

        [Title("Pass 2 - Metaball Post")]
        [SerializeField] private Material metaballMaterial;
        [SerializeField, Min(0f)] private float threshold = 0.45f;
        [SerializeField, Min(0f)] private float smoothWidth = 0.08f;
        [SerializeField, Min(0f)] private float outlineWidth = 0.12f;
        [SerializeField] private Color outlineColor = Color.white;

        [Title("Debug")]
        [SerializeField] private Bounds renderBounds = new Bounds(Vector3.zero, Vector3.one * 100f);
        [SerializeField, ReadOnly] private int rtWidth;
        [SerializeField, ReadOnly] private int rtHeight;

        private ComputeBuffer positionBuffer;
        private ComputeBuffer colourBuffer;
        [SerializeField, ReadOnly] private int particleCount;
        private RenderTexture brushTexture;

        private static readonly int PositionBufferId = Shader.PropertyToID("_Positions");
        private static readonly int ColourBufferId = Shader.PropertyToID("_Colors");
        private static readonly int PointSizeId = Shader.PropertyToID("_PointSize");
        private static readonly int BlobTexId = Shader.PropertyToID("_BlobTex");
        private static readonly int ThresholdId = Shader.PropertyToID("_Threshold");
        private static readonly int SmoothWidthId = Shader.PropertyToID("_SmoothWidth");
        private static readonly int OutlineWidthId = Shader.PropertyToID("_OutlineWidth");
        private static readonly int OutlineColorId = Shader.PropertyToID("_OutlineColor");
        private static readonly int SourceTexId = Shader.PropertyToID("_SourceTex");

        void Awake()
        {
            if (brushMaterial == null)
            {
                Shader shader = Shader.Find("ParticleSim/SoftBrushParticles");
                if (shader != null)
                {
                    brushMaterial = new Material(shader);
                }
            }

            if (metaballMaterial == null)
            {
                Shader shader = Shader.Find("ParticleSim/MetaballPost");
                if (shader != null)
                {
                    metaballMaterial = new Material(shader);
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
            if (!EnsureBrushTexture())
            {
                return;
            }

            RenderParticlesToBrushTexture();
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (metaballMaterial == null || brushTexture == null)
            {
                Graphics.Blit(source, destination);
                return;
            }

            metaballMaterial.SetTexture(SourceTexId, source);
            metaballMaterial.SetTexture(BlobTexId, brushTexture);
            metaballMaterial.SetFloat(ThresholdId, threshold);
            metaballMaterial.SetFloat(SmoothWidthId, smoothWidth);
            metaballMaterial.SetFloat(OutlineWidthId, outlineWidth);
            metaballMaterial.SetColor(OutlineColorId, outlineColor);

            Graphics.Blit(source, destination, metaballMaterial, 0);
        }

        private bool EnsureBrushTexture()
        {
            if (brushMaterial == null || positionBuffer == null || colourBuffer == null || particleCount <= 0)
            {
                return false;
            }

            int targetWidth = Mathf.Max(64, Mathf.RoundToInt(Screen.width * renderScale));
            int targetHeight = Mathf.Max(64, Mathf.RoundToInt(Screen.height * renderScale));

            if (brushTexture == null || !brushTexture.IsCreated() || brushTexture.width != targetWidth || brushTexture.height != targetHeight)
            {
                ReleaseBrushTexture();

                brushTexture = new RenderTexture(targetWidth, targetHeight, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear)
                {
                    name = "ParticleSoftBrushRT",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    useMipMap = false,
                    autoGenerateMips = false
                };
                brushTexture.Create();
            }

            rtWidth = brushTexture.width;
            rtHeight = brushTexture.height;
            return true;
        }

        private void RenderParticlesToBrushTexture()
        {
            RenderTexture previous = RenderTexture.active;
            Graphics.SetRenderTarget(brushTexture);
            GL.Clear(true, true, Color.clear);

            brushMaterial.SetBuffer(PositionBufferId, positionBuffer);
            brushMaterial.SetBuffer(ColourBufferId, colourBuffer);
            brushMaterial.SetFloat(PointSizeId, GetAdaptivePointSize());

            Graphics.DrawProcedural(brushMaterial, renderBounds, MeshTopology.Triangles, particleCount * 6, 1);
            RenderTexture.active = previous;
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
            ReleaseBrushTexture();
        }

        void OnDestroy()
        {
            ReleaseBrushTexture();
        }

        private void ReleaseBrushTexture()
        {
            if (brushTexture == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(brushTexture);
            }
            else
            {
                DestroyImmediate(brushTexture);
            }

            brushTexture = null;
            rtWidth = 0;
            rtHeight = 0;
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
