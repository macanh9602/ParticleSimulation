using Sirenix.OdinInspector;
using UnityEngine;

namespace ParticleSim.Rendering
{
    [ExecuteAlways]
    public class ParticleProceduralRenderer : MonoBehaviour
    {
        [Title("Procedural Points")]
        [SerializeField] private Material proceduralMaterial;
        [SerializeField, Min(1f)] private float pointSize = 12f;
        [SerializeField, Range(0f, 1f)] private float cornerRadius = 0.35f;
        [SerializeField] private bool scalePointSizeByDpi = true;

        [Title("Debug")]
        [SerializeField] private Bounds renderBounds = new Bounds(Vector3.zero, Vector3.one * 100f);

        private ComputeBuffer positionBuffer;
        private ComputeBuffer colourBuffer;
        [SerializeField, ReadOnly] private int particleCount;

        private static readonly int PositionBufferId = Shader.PropertyToID("_Positions");
        private static readonly int ColourBufferId = Shader.PropertyToID("_Colors");
        private static readonly int PointSizeId = Shader.PropertyToID("_PointSize");
        private static readonly int CornerRadiusId = Shader.PropertyToID("_CornerRadius");

        void Awake()
        {
            if (proceduralMaterial == null)
            {
                Shader shader = Shader.Find("ParticleSim/ProceduralPoints");
                if (shader != null)
                {
                    proceduralMaterial = new Material(shader);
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
            if (proceduralMaterial == null || positionBuffer == null || colourBuffer == null || particleCount <= 0)
            {
                return false;
            }

            return true;
        }

        private void RenderParticles()
        {
            proceduralMaterial.SetBuffer(PositionBufferId, positionBuffer);
            proceduralMaterial.SetBuffer(ColourBufferId, colourBuffer);
            proceduralMaterial.SetFloat(PointSizeId, GetAdaptivePointSize());
            proceduralMaterial.SetFloat(CornerRadiusId, cornerRadius);

            Graphics.DrawProcedural(proceduralMaterial, renderBounds, MeshTopology.Triangles, particleCount * 6, 1);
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
        }

        void OnDestroy()
        {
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
