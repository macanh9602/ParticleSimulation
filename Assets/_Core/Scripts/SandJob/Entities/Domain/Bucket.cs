using UnityEngine;
using SandJob.Boostrap;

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

            sandSimulation.TryEraseFromWorldRay(fireRay, fireDistance, true);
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