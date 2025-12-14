using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Coffee.UIExtensions;

public class BlurImage : MonoBehaviour
{
    public RawImage img;
    public FilterMode filterMode = FilterMode.Bilinear;
    public BlurMode m_BlurMode = BlurMode.DetailBlur;
    public Color m_EffectColor = Color.white;
    [Range(0, 1)]
    public float m_EffectFactor = 1;
    public DesamplingRate m_ReductionRate = DesamplingRate.x1;
    [Range(1, 8)]
    public int m_BlurIterations = 3;
    [Range(0, 1)]
    public float m_BlurFactor = 1;

    [SerializeField] private Material blurMat;
    private RenderTexture RT_texture;
    private RenderTargetIdentifier rtId;

    readonly int copyId = Shader.PropertyToID("_CopyScreen");
    readonly int effectId1 = Shader.PropertyToID("_EffectId1");
    readonly int effectId2 = Shader.PropertyToID("_EffectId2");
    readonly int effectFactorId = Shader.PropertyToID("_EffectFactor");
    readonly int colorFactorId = Shader.PropertyToID("_ColorFactor");

    private void OnEnable()
    {
        if (RT_texture == null)
        {
            RT_texture = RenderTexture.GetTemporary(Screen.width, Screen.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
            RT_texture.filterMode = FilterMode.Bilinear;
            RT_texture.useMipMap = false;
            RT_texture.wrapMode = TextureWrapMode.Clamp;
            rtId = new RenderTargetIdentifier(RT_texture);
            img.texture = RT_texture;
        }

        Capture();
    }

    /// <summary>
    /// Desampling rate.
    /// </summary>
    public enum DesamplingRate
    {
        None = 0,
        x1 = 1,
        x2 = 2,
        x4 = 4,
        x8 = 8,
    }
    /// <summary>
    /// Blur effect mode.
    /// </summary>
    public enum BlurMode
    {
        None = 0,
        FastBlur = 1,
        MediumBlur = 2,
        DetailBlur = 3,
    }

    /// <summary>
    /// Gets the size of the desampling.
    /// </summary>
    public void GetDesamplingSize(DesamplingRate rate, out int w, out int h)
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            var res = UnityEditor.UnityStats.screenRes.Split('x');
            w = int.Parse(res[0]);
            h = int.Parse(res[1]);
        }
        else
#endif
        {
            w = Screen.width;
            h = Screen.height;
        }

        if (rate == DesamplingRate.None)
            return;

        float aspect = (float)w / h;
        if (w < h)
        {
            h = Mathf.ClosestPowerOfTwo(h / (int)rate);
            w = Mathf.CeilToInt(h * aspect);
        }
        else
        {
            w = Mathf.ClosestPowerOfTwo(w / (int)rate);
            h = Mathf.CeilToInt(w / aspect);
        }
    }

    public async void Capture()
    {
        img.enabled = false;

        CommandBuffer cb = new CommandBuffer();
        cb.GetTemporaryRT(copyId, Screen.width, Screen.height, 24, filterMode);
        cb.Blit(BuiltinRenderTextureType.BindableTexture, copyId);

        // Set properties for effect.
        cb.SetGlobalVector(effectFactorId, new Vector4(m_EffectFactor, 0));
        cb.SetGlobalVector(colorFactorId, new Vector4(m_EffectColor.r, m_EffectColor.g, m_EffectColor.b, m_EffectColor.a));

        // [2] Apply base effect with reduction buffer (copied screen -> effect1).
        GetDesamplingSize(m_ReductionRate, out int w, out int h);
        cb.GetTemporaryRT(effectId1, w, h, 0, filterMode);
        cb.Blit(copyId, effectId1, blurMat, 0);
        cb.ReleaseTemporaryRT(copyId);

        // Iterate blurring operation.
        if (m_BlurMode != BlurMode.None)
        {
            cb.GetTemporaryRT(effectId2, w, h, 0, filterMode);
            for (int i = 0; i < m_BlurIterations * 10; i++)
            {
                // [3] Apply blurring with reduction buffer (effect1 -> effect2, or effect2 -> effect1).
                cb.SetGlobalVector(effectFactorId, new Vector4(m_BlurFactor, 0));
                cb.Blit(effectId1, effectId2, blurMat, 1);
                cb.SetGlobalVector(effectFactorId, new Vector4(0, m_BlurFactor));
                cb.Blit(effectId2, effectId1, blurMat, 1);
            }
            cb.ReleaseTemporaryRT(effectId2);
        }
        cb.Blit(effectId1, rtId);
        cb.ReleaseTemporaryRT(effectId1);

        Canvas uiCanvas = img.canvas;

        uiCanvas.worldCamera.AddCommandBuffer(CameraEvent.AfterEverything, cb);
        await Awaiters.NextFrame;
        uiCanvas.worldCamera.RemoveCommandBuffer(CameraEvent.AfterEverything, cb);
        if (img.gameObject == null) return;
        img.enabled = true;
    }

}
