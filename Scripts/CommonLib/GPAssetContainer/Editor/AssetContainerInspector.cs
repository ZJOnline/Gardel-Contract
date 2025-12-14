using UnityEngine;
using UnityEditor;

namespace GPCommon
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(AssetContainerComponent))]
    public class AssetContainerInspector : Editor
    {
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            GUILayout.BeginHorizontal();
            var com = (AssetContainerComponent) target;
            EditorGUILayout.TextArea(com.Container.ReportDetailInfo());
            GUILayout.EndHorizontal();
        }
    }
}