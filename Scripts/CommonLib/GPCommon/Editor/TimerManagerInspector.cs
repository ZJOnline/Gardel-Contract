using UnityEngine;
using UnityEditor;

namespace GPCommon
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(TimerManager))]
    public class TimerManagerInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            var list = (serializedObject.targetObject as TimerManager)?.GetCurrentList();

            GUILayout.BeginVertical();

            list.ForEach(x =>
            {
                if (GUILayout.Button(x.ToString()))
                {
                    UnityEngine.Debug.Log(x.CallStack);
                }
            });

            GUILayout.EndHorizontal();
        }
    }
}