/* Author:          ezhex1991@outlook.com
 * CreateTime:      2018-12-18 20:43:20
 * Organization:    #ORGANIZATION#
 * Description:     
 */
using UnityEngine;

namespace EZhex1991.EZSoftBone
{
    public static class EZSoftBoneUtility
    {
        public static Vector3 Abs(this Vector3 v)
        {
            return new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        }
        public static float Max(this Vector3 v)
        {
            return Mathf.Max(v.x, Mathf.Max(v.y, v.z));
        }

        public static bool Contains(this LayerMask mask, int layer)
        {
            return (mask | (1 << layer)) == mask;
        }

        public static void GetCapsuleParams(CapsuleCollider collider, out Vector3 center0, out Vector3 center1, out float radius)
        {
            Vector3 scale = collider.transform.lossyScale.Abs();
            radius = collider.radius;
            center0 = center1 = collider.center;
            float height = collider.height * 0.5f;
            switch (collider.direction)
            {
                case 0:
                    radius *= Mathf.Max(scale.y, scale.z);
                    height = Mathf.Max(0, height - radius / scale.x);
                    center0.x -= height;
                    center1.x += height;
                    break;
                case 1:
                    radius *= Mathf.Max(scale.x, scale.z);
                    height = Mathf.Max(0, height - radius / scale.y);
                    center0.y -= height;
                    center1.y += height;
                    break;
                case 2:
                    radius *= Mathf.Max(scale.x, scale.y);
                    height = Mathf.Max(0, height - radius / scale.z);
                    center0.z -= height;
                    center1.z += height;
                    break;
            }
            center0 = collider.transform.TransformPoint(center0);
            center1 = collider.transform.TransformPoint(center1);
        }
        public static void GetCylinderParams(Transform transform, out Vector3 center, out Vector3 direction, out float radius, out float height)
        {
            Vector3 size = transform.lossyScale.Abs();
            center = transform.position;
            direction = transform.up;
            radius = Mathf.Max(size.x, size.z) * 0.5f;
            height = size.y;
        }

        public static void PointOutsideSphere(ref Vector3 position, SphereCollider collider, float spacing)
        {
            Vector3 scale = collider.transform.lossyScale.Abs();
            float radius = collider.radius * scale.Max();
            PointOutsideSphere(ref position, collider.transform.TransformPoint(collider.center), radius + spacing);
        }
        private static void PointOutsideSphere(ref Vector3 position, Vector3 spherePosition, float radius)
        {
            Vector3 bounceDir = position - spherePosition;
            if (bounceDir.magnitude < radius)
            {
                position = spherePosition + NormalizeOr(bounceDir, Vector3.up) * radius;
            }
        }

        public static void PointInsideSphere(ref Vector3 position, SphereCollider collider, float spacing)
        {
            Vector3 scale = collider.transform.lossyScale.Abs();
            float radius = collider.radius * scale.Max();
            PointInsideSphere(ref position, collider.transform.TransformPoint(collider.center), Mathf.Max(0, radius - spacing));
        }
        private static void PointInsideSphere(ref Vector3 position, Vector3 spherePosition, float radius)
        {
            Vector3 bounceDir = position - spherePosition;
            if (bounceDir.magnitude > radius)
            {
                position = spherePosition + NormalizeOr(bounceDir, Vector3.up) * radius;
            }
        }

        public static void PointOutsideCapsule(ref Vector3 position, CapsuleCollider collider, float spacing)
        {
            Vector3 center0, center1;
            float radius;
            GetCapsuleParams(collider, out center0, out center1, out radius);
            PointOutsideCapsule(ref position, center0, center1, radius + spacing);
        }
        private static void PointOutsideCapsule(ref Vector3 position, Vector3 center0, Vector3 center1, float radius)
        {
            Vector3 capsuleDir = center1 - center0;
            Vector3 pointDir = position - center0;

            float dot = Vector3.Dot(capsuleDir, pointDir);
            if (dot <= 0)
            {
                PointOutsideSphere(ref position, center0, radius);
            }
            else if (dot >= capsuleDir.sqrMagnitude)
            {
                PointOutsideSphere(ref position, center1, radius);
            }
            else
            {
                Vector3 bounceDir = pointDir - Vector3.Project(pointDir, capsuleDir);
                float bounceDis = radius - bounceDir.magnitude;
                if (bounceDis > 0)
                {
                    position += NormalizeOr(bounceDir, GetPerpendicularDirection(capsuleDir)) * bounceDis;
                }
            }
        }

        public static void PointInsideCapsule(ref Vector3 position, CapsuleCollider collider, float spacing)
        {
            Vector3 center0, center1;
            float radius;
            GetCapsuleParams(collider, out center0, out center1, out radius);
            PointInsideCapsule(ref position, center0, center1, Mathf.Max(0, radius - spacing));
        }
        private static void PointInsideCapsule(ref Vector3 position, Vector3 center0, Vector3 center1, float radius)
        {
            Vector3 capsuleDir = center1 - center0;
            Vector3 pointDir = position - center0;

            float dot = Vector3.Dot(capsuleDir, pointDir);
            if (dot <= 0)
            {
                PointInsideSphere(ref position, center0, radius);
            }
            else if (dot >= capsuleDir.sqrMagnitude)
            {
                PointInsideSphere(ref position, center1, radius);
            }
            else
            {
                Vector3 bounceDir = pointDir - Vector3.Project(pointDir, capsuleDir);
                float bounceDis = radius - bounceDir.magnitude;
                if (bounceDis < 0)
                {
                    position += NormalizeOr(bounceDir, GetPerpendicularDirection(capsuleDir)) * bounceDis;
                }
            }
        }

        public static void PointOutsideCylinder(ref Vector3 position, Transform transform, float spacing)
        {
            Vector3 center, direction;
            float radius, height;
            GetCylinderParams(transform, out center, out direction, out radius, out height);
            PointOutsideCylinder(ref position, center, direction, radius + spacing, height + spacing);
        }
        private static void PointOutsideCylinder(ref Vector3 position, Vector3 center, Vector3 direction, float radius, float height)
        {
            Vector3 pointDir = position - center;
            Vector3 directionAlong = Vector3.Project(pointDir, direction);
            float distanceAlong = height - directionAlong.magnitude;
            if (distanceAlong > 0)
            {
                Vector3 directionSide = pointDir - directionAlong;
                float distanceSide = radius - directionSide.magnitude;
                if (distanceSide > 0)
                {
                    if (distanceSide < distanceAlong)
                    {
                        position += NormalizeOr(directionSide, GetPerpendicularDirection(direction)) * distanceSide;
                    }
                    else
                    {
                        position += NormalizeOr(directionAlong, direction) * distanceAlong;
                    }
                }
            }
        }

        public static void PointInsideCylinder(ref Vector3 position, Transform transform, float spacing)
        {
            Vector3 center, direction;
            float radius, height;
            GetCylinderParams(transform, out center, out direction, out radius, out height);
            PointInsideCylinder(ref position, center, direction, Mathf.Max(0, radius - spacing), Mathf.Max(0, height - spacing));
        }
        private static void PointInsideCylinder(ref Vector3 position, Vector3 center, Vector3 direction, float radius, float height)
        {
            Vector3 pointDir = position - center;
            Vector3 directionAlong = Vector3.Project(pointDir, direction);
            float distanceAlong = height - directionAlong.magnitude;
            Vector3 directionSide = pointDir - directionAlong;
            float distanceSide = radius - directionSide.magnitude;
            if (distanceAlong < 0 || distanceSide < 0)
            {
                if (distanceSide < distanceAlong)
                {
                    position += NormalizeOr(directionSide, GetPerpendicularDirection(direction)) * distanceSide;
                }
                else
                {
                    position += NormalizeOr(directionAlong, direction) * distanceAlong;
                }
            }
        }

        public static void PointOutsideBox(ref Vector3 position, BoxCollider collider, float spacing)
        {
            Vector3 positionToCollider = collider.transform.InverseTransformPoint(position) - collider.center;
            PointOutsideBox(ref positionToCollider, collider.size.Abs() / 2 + GetLocalSpacing(collider.transform, spacing), collider.transform.lossyScale.Abs());
            position = collider.transform.TransformPoint(collider.center + positionToCollider);
        }
        private static void PointOutsideBox(ref Vector3 position, Vector3 boxSize, Vector3 scale)
        {
            Vector3 distanceToCenter = position.Abs();
            if (distanceToCenter.x < boxSize.x && distanceToCenter.y < boxSize.y && distanceToCenter.z < boxSize.z)
            {
                // Compare in world units, so non-uniform scale does not pick a face that is actually farther away
                Vector3 distance = Vector3.Scale((distanceToCenter - boxSize).Abs(), scale);
                if (distance.x < distance.y)
                {
                    if (distance.x < distance.z)
                    {
                        position.x = SignOrPositive(position.x) * boxSize.x;
                    }
                    else
                    {
                        position.z = SignOrPositive(position.z) * boxSize.z;
                    }
                }
                else
                {
                    if (distance.y < distance.z)
                    {
                        position.y = SignOrPositive(position.y) * boxSize.y;
                    }
                    else
                    {
                        position.z = SignOrPositive(position.z) * boxSize.z;
                    }
                }
            }
        }

        public static void PointInsideBox(ref Vector3 position, BoxCollider collider, float spacing)
        {
            Vector3 positionToCollider = collider.transform.InverseTransformPoint(position) - collider.center;
            PointInsideBox(ref positionToCollider, Vector3.Max(Vector3.zero, collider.size.Abs() / 2 - GetLocalSpacing(collider.transform, spacing)));
            position = collider.transform.TransformPoint(collider.center + positionToCollider);
        }
        private static void PointInsideBox(ref Vector3 position, Vector3 boxSize)
        {
            Vector3 distanceToCenter = position.Abs();
            if (distanceToCenter.x > boxSize.x) position.x = Mathf.Sign(position.x) * boxSize.x;
            if (distanceToCenter.y > boxSize.y) position.y = Mathf.Sign(position.y) * boxSize.y;
            if (distanceToCenter.z > boxSize.z) position.z = Mathf.Sign(position.z) * boxSize.z;
        }

        private static SphereCollider s_Probe;
        // Hidden trigger sphere representing a bone in Physics.ComputePenetration. Its own position is irrelevant
        // because poses are passed explicitly; it is kept far away so it never produces trigger events.
        private static SphereCollider GetProbe()
        {
            if (s_Probe == null)
            {
                GameObject probeObject = new GameObject("EZSoftBone_CollisionProbe");
                probeObject.transform.position = new Vector3(0, -100000, 0);
                if (Application.isPlaying)
                {
                    probeObject.hideFlags = HideFlags.HideInHierarchy;
                    Object.DontDestroyOnLoad(probeObject);
                }
                else
                {
                    probeObject.hideFlags = HideFlags.HideAndDontSave;
                }
                s_Probe = probeObject.AddComponent<SphereCollider>();
                s_Probe.isTrigger = true;
            }
            return s_Probe;
        }

        public static void PointOutsideCollider(ref Vector3 position, Collider collider, float spacing)
        {
            spacing = Mathf.Max(spacing, 1e-4f);
            Bounds bounds = collider.bounds;
            bounds.Expand(spacing * 2);
            if (!bounds.Contains(position)) return;

            SphereCollider probe = GetProbe();
            if (probe.radius != spacing) probe.radius = spacing;

            Transform colliderTransform = collider.transform;
            Vector3 direction;
            float distance;
            if (Physics.ComputePenetration(probe, position, Quaternion.identity,
                                           collider, colliderTransform.position, colliderTransform.rotation,
                                           out direction, out distance))
            {
                position += direction * distance;
            }
        }

        public static void DrawGizmosArrow(Vector3 startPoint, Vector3 direction, float halfWidth, Vector3 normal)
        {
            Vector3 sideDir = Vector3.Cross(direction, normal).normalized * halfWidth;
            Vector3[] vertices = new Vector3[8];
            vertices[0] = startPoint + sideDir * 0.5f;
            vertices[1] = vertices[0] + direction * 0.5f;
            vertices[2] = vertices[1] + sideDir * 0.5f;
            vertices[3] = startPoint + direction;
            vertices[4] = startPoint - sideDir + direction * 0.5f;
            vertices[5] = vertices[4] + sideDir * 0.5f;
            vertices[6] = startPoint - sideDir * 0.5f;
            vertices[7] = vertices[0];
            DrawGizmosPolyLine(vertices);
        }

        private static Vector3 NormalizeOr(Vector3 value, Vector3 fallback)
        {
            if (value.sqrMagnitude > 1e-12f) return value.normalized;
            return fallback.sqrMagnitude > 1e-12f ? fallback.normalized : Vector3.up;
        }

        private static Vector3 GetPerpendicularDirection(Vector3 direction)
        {
            Vector3 perpendicular = Vector3.Cross(direction, Vector3.up);
            if (perpendicular.sqrMagnitude <= 1e-12f)
                perpendicular = Vector3.Cross(direction, Vector3.right);
            return NormalizeOr(perpendicular, Vector3.right);
        }

        // Converts a world-space distance to each local axis; unlike InverseTransformVector, the result does not depend on rotation.
        private static Vector3 GetLocalSpacing(Transform transform, float spacing)
        {
            Vector3 scale = transform.lossyScale.Abs();
            return new Vector3(spacing / Mathf.Max(scale.x, 1e-6f), spacing / Mathf.Max(scale.y, 1e-6f), spacing / Mathf.Max(scale.z, 1e-6f));
        }

        private static float SignOrPositive(float value)
        {
            return value < 0 ? -1 : 1;
        }

        public static void DrawGizmosPolyLine(params Vector3[] vertices)
        {
            for (int i = 0; i < vertices.Length - 1; i++)
            {
                Gizmos.DrawLine(vertices[i], vertices[i + 1]);
            }
        }
    }
}
