using UnityEngine;
using SandJob.Boostrap;
using SandJob.Data;

namespace SandJob.Entities.Domain
{
    public class Bucket : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SandSimulation sandSimulation;
        [SerializeField] private Transform firePoint;

        [Header("Fire Settings")]
        [SerializeField] private Vector3 localFireAxis = Vector3.forward;
        [SerializeField, Min(0.1f)] private float fireDistance = 50f;

        [Header("Color Erase")]
        [SerializeField] private bool eraseByColor = true;
        [SerializeField, Min(0)] private int colorStatIndex = 0;

        [Header("Debug")]
        [SerializeField] private bool drawDebugRay = true;
        [SerializeField] private Color debugRayColor = Color.red;

        void Reset()
        {
            firePoint = transform;
            if (sandSimulation == null)
            {
                sandSimulation = FindAnyObjectByType<SandSimulation>();
            }
        }

        void Update()
        {
            if (sandSimulation == null)
            {
                return;
            }

            Transform origin = firePoint != null ? firePoint : transform;
            Vector3 axis = localFireAxis.sqrMagnitude > 0.0001f ? localFireAxis.normalized : Vector3.forward;
            Vector3 direction = origin.TransformDirection(axis);

            Ray fireRay = new Ray(origin.position, direction);
            if (drawDebugRay)
            {
                Debug.DrawRay(fireRay.origin, fireRay.direction * fireDistance, debugRayColor, 0f);
            }

            if (eraseByColor && TryGetTargetColor(out Color32 targetColor))
            {
                sandSimulation.TryEraseByColorFromWorldRay(fireRay, fireDistance, targetColor, true);
            }
            else
            {
                sandSimulation.TryEraseFromWorldRay(fireRay, fireDistance, true);
            }
        }

        private bool TryGetTargetColor(out Color32 color)
        {
            color = default;

            SandDataAsset data = sandSimulation != null ? sandSimulation.SandData : null;
            if (data == null)
                return false;

            var stats = data.InitialColorStats;
            if (stats == null || stats.Count == 0)
                return false;

            int safeIndex = Mathf.Clamp(colorStatIndex, 0, stats.Count - 1);
            colorStatIndex = safeIndex;
            color = stats[safeIndex].color;
            return true;
        }

        void OnDrawGizmosSelected()
        {
            Transform origin = firePoint != null ? firePoint : transform;
            Vector3 axis = localFireAxis.sqrMagnitude > 0.0001f ? localFireAxis.normalized : Vector3.forward;
            Vector3 direction = origin.TransformDirection(axis);

            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(origin.position, 0.03f);
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(origin.position, origin.position + direction * fireDistance);
        }

    }
}