using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public class MultiAssetGUIlayout<T> where T : ScriptableObject
    {
        private List<T> _configList;

        public MultiAssetGUIlayout(List<T> configList)
        {
            _configList = configList;
        }

        public void FloatField(string label, Func<T, float> get, Action<T, float> set)
        {
            DrawField(label, (x) =>
            {
                set(x, EditorHelper.DrawFloatField(x.name, get(x), x.name.Length * 8));
            });
        }

        public void IntField(string label, Func<T, int> get, Action<T, int> set)
        {
            DrawField(label, (x) =>
            {
                set(x, EditorHelper.DrawIntField(x.name, get(x), x.name.Length * 8));
            });
        }

        private void DrawField(string label, Action<T> field)
        {
            EditorHelper.HorizontalLayout(() =>
            {
                EditorHelper.DrawLabel(label, Color.white);

                _configList.ForEach(x =>
                {
                    EditorHelper.SpaceLayout(3);

                    EditorGUI.BeginChangeCheck();
                    field(x);
                    if(EditorGUI.EndChangeCheck())
                        EditorUtility.SetDirty(x);
                });
            });
        }
    }
}