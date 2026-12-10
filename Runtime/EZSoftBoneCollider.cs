/* Author:          ezhex1991@outlook.com
 * CreateTime:      2018-12-18 19:34:31
 * Organization:    #ORGANIZATION#
 * Description:     
 */
using UnityEngine;

namespace EZhex1991.EZSoftBone
{
    [RequireComponent(typeof(Collider))]
    public class EZSoftBoneCollider : EZSoftBoneColliderBase
    {
        [SerializeField]
        private Collider m_ReferenceCollider;
        public Collider referenceCollider
        {
            get
            {
                if (m_ReferenceCollider == null)
                    m_ReferenceCollider = GetComponent<Collider>();
                return m_ReferenceCollider;
            }
        }

        [SerializeField]
        private float m_Margin;
        public float margin { get { return m_Margin; } set { m_Margin = value; } }

        [SerializeField]
        private bool m_InsideMode;
        public bool insideMode { get { return m_InsideMode; } set { m_InsideMode = value; } }

        // Warn instead of disabling: Collide runs while EnabledColliders is being iterated.
        private bool m_InsideModeWarned;

        public override void Collide(ref Vector3 position, float spacing)
        {
            if (referenceCollider is SphereCollider)
            {
                SphereCollider collider = referenceCollider as SphereCollider;
                if (insideMode) EZSoftBoneUtility.PointInsideSphere(ref position, collider, spacing + margin);
                else EZSoftBoneUtility.PointOutsideSphere(ref position, collider, spacing + margin);
            }
            else if (referenceCollider is CapsuleCollider)
            {
                CapsuleCollider collider = referenceCollider as CapsuleCollider;
                if (insideMode) EZSoftBoneUtility.PointInsideCapsule(ref position, collider, spacing + margin);
                else EZSoftBoneUtility.PointOutsideCapsule(ref position, collider, spacing + margin);
            }
            else if (referenceCollider is BoxCollider)
            {
                BoxCollider collider = referenceCollider as BoxCollider;
                if (insideMode) EZSoftBoneUtility.PointInsideBox(ref position, collider, spacing + margin);
                else EZSoftBoneUtility.PointOutsideBox(ref position, collider, spacing + margin);
            }
            else if (referenceCollider != null)
            {
                // Other collider types (MeshCollider, TerrainCollider, ...) go through Physics.ComputePenetration.
                // Non-convex meshes are surfaces, so only bones touching the surface are pushed out.
                if (insideMode)
                {
                    if (!m_InsideModeWarned)
                    {
                        Debug.LogWarning("Inside Mode is only supported on Sphere, Capsule and Box colliders", this);
                        m_InsideModeWarned = true;
                    }
                    return;
                }
                EZSoftBoneUtility.PointOutsideCollider(ref position, referenceCollider, spacing + margin);
            }
        }

        private void Reset()
        {
            m_ReferenceCollider = GetComponent<Collider>();
        }
    }
}
