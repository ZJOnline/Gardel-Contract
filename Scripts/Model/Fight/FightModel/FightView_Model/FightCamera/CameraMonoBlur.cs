using UnityEngine;
using System.ComponentModel;

namespace GameCore.CameraExt
{
    public class CameraMonoBlur : MonoBehaviour
    {
        [Description("时间")]
        public float time;
        [Description("系数")]
        public float factor = 2;
        [Description("幅度")]
        public int amount = 15;
        [Description("中心")]
        private Vector2 center = new Vector2(0.5f, 0.5f);
        [Description("计时")]
        private float _Tick;

        private Material _Material;

        public void SetCameraBlur(float time, float factor, int amount, Vector2 center)
        {
            if (time <= 0)
            {
                return;
            }
            this.enabled = true;
            this.time = _Tick = time;
            this.factor = factor;
            this.amount = amount;
            this.center = center;
            if (_Material == null)
            {
                _Material = new Material(ShaderManager.Instance.Find("Custom/RadialBlur"));
                _Material.hideFlags = HideFlags.HideAndDontSave;
            }
        }

        public void Dispose()
        {
            this.enabled = false;
            if (_Material != null)
            {
                Destroy(_Material);
            }
        }

        void Update()
        {
            if (time > 0)
            {
                _Tick -= Time.unscaledDeltaTime;
                if (_Tick <= 0)
                {
                    Dispose();
                }
            }
        }

        void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (_Material == null)
            {
                Graphics.Blit(source, destination);
                return;
            }
            _Material.SetInt("_Amount", amount);
            _Material.SetFloat("_Factor", factor);
            _Material.SetVector("_Center", center);
            source.filterMode = FilterMode.Bilinear;
            Graphics.Blit(source, destination, _Material);
        }
    }
}
