/* Author:          ezhex1991@outlook.com
 * CreateTime:      2026-12-14 10:35:09
 * Organization:    #ORGANIZATION#
 * Description:     Displays usage hints on screen for the demo scene.
 */
using UnityEngine;

namespace EZhex1991.EZSoftBone.Demo
{
    // ExecuteAlways keeps OnGUI running in edit mode, so the hints are visible in the Game view before playing
    [ExecuteAlways]
    public class EZSoftBoneDemoHint : MonoBehaviour
    {
        [SerializeField, TextArea]
        private string[] m_Hints =
        {
            "1. Play this scene.",
            "2. In the Scene view, select the cube and drag it around.",
        };
        public string[] hints { get { return m_Hints; } set { m_Hints = value; } }

        [SerializeField]
        private int m_FontSize = 20;
        public int fontSize { get { return m_FontSize; } set { m_FontSize = value; } }

        private GUIStyle m_Style;

        private void OnGUI()
        {
            if (m_Hints == null || m_Hints.Length == 0) return;

            if (m_Style == null)
            {
                m_Style = new GUIStyle(GUI.skin.box)
                {
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    padding = new RectOffset(10, 10, 6, 6),
                };
            }
            m_Style.fontSize = m_FontSize;

            // Flexible spaces around the block and each line center the hints on screen
            GUILayout.BeginArea(new Rect(10, 10, Screen.width - 20, Screen.height - 20));
            GUILayout.FlexibleSpace();
            for (int i = 0; i < m_Hints.Length; i++)
            {
                GUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                GUILayout.Label(m_Hints[i], m_Style, GUILayout.ExpandWidth(false));
                GUILayout.FlexibleSpace();
                GUILayout.EndHorizontal();
            }
            GUILayout.FlexibleSpace();
            GUILayout.EndArea();
        }
    }
}