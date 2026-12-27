using System.Collections.Generic;
using ARShooter.Core.Targets;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace ARShooter.Shots
{
    /// <summary>
    /// Hit test for one shot, against two worlds at once: game objects with colliders (targets, the opponent's
    /// hitbox) through Physics, and real surfaces the phone has detected (floor, tables, walls, and with depth
    /// anything solid, such as a sofa) through AR Foundation. The nearer hit wins, so a target in front of a wall is hit, not the wall.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ArShotResolver : MonoBehaviour, IShotResolver, ISurfaceProbe
    {
        /// <summary>Squared metres: a ray starting this near the lens counts as the camera's own.</summary>
        private const float CameraRayTolerance = 0.0001f;

        [Tooltip("The AR Raycast Manager on the XR Origin.")]
        [SerializeField] private ARRaycastManager _raycastManager;

        [Tooltip("Layers that game targets and hitboxes are on.")]
        [SerializeField] private LayerMask _targetLayers = ~0;

        [Tooltip("Which real-world things shots can hit. Depth = anything solid the phone measures. Planes = detected floors, tables, walls. Feature points = " +
                 "single tracked points, so walls without a detected plane still catch shots.")]
        [SerializeField] private TrackableType _surfaceTypes = TrackableType.Depth | TrackableType.PlaneWithinPolygon | TrackableType.FeaturePoint;

        [Tooltip("Optional: the AR camera. Needed for depth (real furniture stops shots), because the phone measures " +
                 "depth only for what its camera sees.")]
        [SerializeField] private Camera _arCamera;

        private readonly List<ARRaycastHit> _arHits = new List<ARRaycastHit>(8);

        void Awake()
        {
            if (_raycastManager != null) return;
            Debug.LogError($"{nameof(ArShotResolver)}: Raycast Manager is empty: drag in the XR Origin " +
                           "(it has the AR Raycast Manager component).", this);
            enabled = false;
        }

        public bool Resolve(Ray ray, float range, out ShotHit hit)
        {
            hit = default;
            float best = range;
            bool found = false;

            if (Physics.Raycast(ray, out RaycastHit physicsHit, range, _targetLayers, QueryTriggerInteraction.Collide))
            {
                best = physicsHit.distance;
                var target = physicsHit.collider.GetComponentInParent<IDamageable>();
                hit = new ShotHit(physicsHit.point, physicsHit.normal, physicsHit.distance, ShotHitKind.Target, target);
                found = true;
            }

            if (TryFindSurface(ray, best, out Vector3 point, out Vector3 normal, out float distance))
            {
                hit = new ShotHit(point, normal, distance, ShotHitKind.Surface, null);
                found = true;
            }

            return found;
        }

        public bool TryFindSurface(Ray ray, float range, out Vector3 point, out Vector3 normal, out float distance)
        {
            point = default;
            normal = default;
            distance = 0f;
            if (!enabled || !Raycast(ray)) return false;

            // Results are sorted nearest first.
            ARRaycastHit nearest = _arHits[0];
            distance = Vector3.Distance(ray.origin, nearest.pose.position);
            if (distance >= range) return false;
            point = nearest.pose.position;
            bool hasNormal = nearest.hitType.IsPlane() || (nearest.hitType & TrackableType.Depth) != 0;
            normal = hasNormal ? nearest.pose.up : -ray.direction;
            return true;
        }

        /// <summary>
        /// A ray that starts at the camera and is on screen is asked for as a screen point, which is the form the
        /// phone can answer from its depth picture. Any other ray can only meet detected planes and points.
        /// </summary>
        private bool Raycast(Ray ray)
        {
            if (_arCamera != null && (ray.origin - _arCamera.transform.position).sqrMagnitude < CameraRayTolerance)
            {
                Vector3 screen = _arCamera.WorldToScreenPoint(ray.GetPoint(1f));
                if (screen.z > 0f && _arCamera.pixelRect.Contains(screen))
                {
                    return _raycastManager.Raycast((Vector2)screen, _arHits, _surfaceTypes);
                }
            }

            return _raycastManager.Raycast(ray, _arHits, _surfaceTypes & ~TrackableType.Depth);
        }
    }
}
