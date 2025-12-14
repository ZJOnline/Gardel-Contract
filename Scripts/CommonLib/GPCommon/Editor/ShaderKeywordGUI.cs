using System;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public class ShaderKeywordGUI : ShaderGUI
    {
        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            // Render the default gui
            base.OnGUI(materialEditor, properties);
            var targetMat = materialEditor.target as Material;
            OnDrawKeywords(targetMat);
        }

        protected virtual void OnDrawKeywords(Material targetMat)
        {

        }

        protected void ProcessKeyword(string keyword, Material mat)
        {
            // see if it is set, and show a checkbox
            var enabled = Array.IndexOf(mat.shaderKeywords, keyword) != -1;
            EditorGUI.BeginChangeCheck();

            enabled = EditorGUILayout.Toggle(keyword, enabled);

            if (EditorGUI.EndChangeCheck())
            {
                // enable or disable the keyword based on checkbox
                if (enabled)
                    mat.EnableKeyword(keyword);
                else
                    mat.DisableKeyword(keyword);
            }
        }
    }
}