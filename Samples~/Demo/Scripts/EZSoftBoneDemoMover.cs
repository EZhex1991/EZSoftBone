/* Author:          ezhex1991@outlook.com
 * CreateTime:      2026-12-14 10:35:09
 * Organization:    #ORGANIZATION#
 * Description:     Moves the object back and forth along its local X axis by a relative offset range.
 */
using UnityEngine;

namespace EZhex1991.EZSoftBone.Demo
{
    public class EZSoftBoneDemoMover : MonoBehaviour
    {
        [SerializeField]
        private Vector2 m_Range = new Vector2(-2, 2);
        // x and y are the two ends of the offset range on the local X axis, relative to where the object starts, in either order
        public Vector2 range { get { return m_Range; } set { m_Range = value; } }

        [SerializeField]
        private float m_Speed = 2;
        public float speed { get { return m_Speed; } set { m_Speed = value; } }

        private float m_Distance;
        private float m_Offset;

        private void OnEnable()
        {
            // Start at offset 0 (or the nearest end if 0 is outside the range), treating the current position as that offset
            m_Distance = Mathf.Clamp(-Mathf.Min(m_Range.x, m_Range.y), 0, Mathf.Abs(m_Range.y - m_Range.x));
            m_Offset = GetOffset(m_Distance);
        }

        private void Update()
        {
            m_Distance += m_Speed * Time.deltaTime;
            float offset = GetOffset(m_Distance);

            // Apply only the change in offset, so dragging the object in the Scene view still moves it freely
            Vector3 position = transform.localPosition;
            position.x += offset - m_Offset;
            transform.localPosition = position;
            m_Offset = offset;
        }

        private float GetOffset(float distance)
        {
            float min = Mathf.Min(m_Range.x, m_Range.y);
            float length = Mathf.Abs(m_Range.y - m_Range.x);
            return length > 0 ? min + Mathf.PingPong(distance, length) : min;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 position = transform.localPosition;
            float origin = position.x - (Application.isPlaying ? m_Offset : 0);
            Vector3 start = new Vector3(origin + m_Range.x, position.y, position.z);
            Vector3 end = new Vector3(origin + m_Range.y, position.y, position.z);
            Transform parent = transform.parent;
            if (parent != null)
            {
                start = parent.TransformPoint(start);
                end = parent.TransformPoint(end);
            }
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(start, end);
        }
    }
}