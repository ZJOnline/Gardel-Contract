using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class CameraFog : MonoBehaviour
    {
        public Shader fogShader;
        public Camera sceneCamera;

        private Material m_fogMaterial;

        public Color LightColor;
        List<Vector4> LightPos = new List<Vector4>();

        public float LightLerp;

        public void ClearLightPos()
        {
            LightPos.Clear();
        }
        public void AddLightPos(Vector3 pos,float lightRange)
        {
            //计算光照范围到屏幕坐标对应的距离
            var pos1 = sceneCamera.WorldToScreenPoint(Vector3.zero);
            var pos2 = sceneCamera.WorldToScreenPoint(Vector3.zero + new Vector3(lightRange, 0, 0));
            lightRange = Vector3.Distance(pos1, pos2);
            LightPos.Add(new Vector4(pos.x, pos.y, pos.z, lightRange));
        }

        private void Awake()
        {
            m_fogMaterial = new Material(fogShader);
            //填充10个,shader特性决定数组参数以第一次传入的数据为准
            for (int i = 0; i < 10; i++)
                posCache.Add(new Vector4());
        }

        private List<Vector4> posCache = new List<Vector4>();
        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (LightPos.Count == 0)
            {
                Graphics.Blit(source, destination);
                return;
            }
            for (int i = 0; i < posCache.Count; i++)
            {
                if (LightPos.Count > i)
                    posCache[i] = LightPos[i];
            }

            m_fogMaterial.SetTexture("_MainTex", source);
            m_fogMaterial.SetVectorArray("_LightPos", posCache);
            m_fogMaterial.SetFloat("_LightPosLength", LightPos.Count);
            m_fogMaterial.SetColor("_LightColor", LightColor);
            m_fogMaterial.SetFloat("_LightLerp", LightLerp);

            Graphics.Blit(source, destination, m_fogMaterial);
        }
    }

}
