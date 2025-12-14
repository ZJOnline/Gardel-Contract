using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

[AddComponentMenu("UI/TextEx")]
[RequireComponent(typeof(RectTransform))]
[ExecuteAlways]
public class TextEx : Text, ILayoutSelfController
{
    [SerializeField] private float m_MaxWidth = -1;
    [SerializeField] private float m_MaxHeight = -1;
    [SerializeField] bool m_isAutoSetByRect = false;
    [SerializeField] bool m_isControlSize = false;
    [SerializeField] int m_fontStep = 2;
    public int CurrentFontSize;
    public override float preferredHeight
    {
        get
        {
            float preferredHeight = GetPreferredHeight();
            return m_MaxHeight > 0 ? (preferredHeight > m_MaxHeight ? m_MaxHeight : GetPreferredHeight()) : GetPreferredHeight();
        }
    }

    public override float preferredWidth => m_MaxWidth > 0 ? (GetPreferredWidth() > m_MaxWidth ? m_MaxWidth : GetPreferredWidth()) : GetPreferredWidth();


    public float GetPreferredHeight()
    {
        var settings = GetGenerationSettings(new Vector2(GetPixelAdjustedRect().size.x, 0.0f));
        return cachedTextGeneratorForLayout.GetPreferredHeight(m_Text, settings) / pixelsPerUnit;
    }

    public float GetPreferredWidth()
    {
        var settings = GetGenerationSettings(Vector2.zero);
        return cachedTextGeneratorForLayout.GetPreferredWidth(m_Text, settings) / pixelsPerUnit;
    }

    private void SetDefaultFont()
    {
        CurrentFontSize = fontSize;
        UnityEngine.Vector2 size = GetPixelAdjustedRect().size;

        char[] arr = text.ToCharArray();
        var settings = GetGenerationSettings(size);
        cachedTextGenerator.PopulateWithErrors(text, settings, gameObject);
    }

    public void UseFitSettings()
    {
        if (resizeTextForBestFit)
        {
            UnityEngine.Profiling.Profiler.BeginSample("UseFitSettings");
            UnityEngine.Vector2 size = rectTransform.rect.size;

            var settings = GetGenerationSettings(size);
            int textLength = text.Length;
            settings.resizeTextForBestFit = false;
            bool isFind = false;
            if (m_fontStep == 0)
            {
                SetDefaultFont();
                return;
            }
            for (int i = resizeTextMaxSize; i >= resizeTextMinSize; i -= m_fontStep)
            {
                settings.fontSize = i;
                cachedTextGenerator.PopulateWithErrors(text, settings, gameObject);
                if (cachedTextGenerator.characterCountVisible == textLength)
                {
                    isFind = true;
                    break;
                }
            }
            if (!isFind)
            {
                settings.fontSize = resizeTextMinSize;
                cachedTextGenerator.PopulateWithErrors(text, settings, gameObject);
            }
            CurrentFontSize = settings.fontSize;
            UnityEngine.Profiling.Profiler.EndSample();
        }
        else
        {
            SetDefaultFont();
        }
    }
    public void SetLayoutHorizontal()
    {
        HandleSelfFittingAlongAxis();
    }

    public void SetLayoutVertical()
    {
        HandleSelfFittingAlongAxis();
    }
    private DrivenRectTransformTracker m_Tracker;
    private void HandleSelfFittingAlongAxis()
    {
        m_Tracker.Clear();
        if (!m_isControlSize)
        {
            return;
        }
        if ((!m_isAutoSetByRect) && (m_MaxWidth > 0))
        {
            m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDeltaX);
            rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis.Horizontal), LayoutUtility.GetPreferredSize(rectTransform, 0));
        }
        if ((!m_isAutoSetByRect) && (m_MaxHeight > 0))
        {
            m_Tracker.Add(this, rectTransform, DrivenTransformProperties.SizeDeltaY);
            rectTransform.SetSizeWithCurrentAnchors((RectTransform.Axis.Vertical), LayoutUtility.GetPreferredSize(rectTransform, 1));
        }


    }
    readonly UIVertex[] m_TempVerts = new UIVertex[4];
    protected override void OnPopulateMesh(VertexHelper toFill)
    {
        if (font == null)
            return;

        // We don't care if we the font Texture changes while we are doing our Update.
        // The end result of cachedTextGenerator will be valid for this instance.
        // Otherwise we can get issues like Case 619238.
        m_DisableFontTextureRebuiltCallback = true;

        UseFitSettings();

        // Apply the offset to the vertices
        IList<UIVertex> verts = cachedTextGenerator.verts;
        float unitsPerPixel = 1 / pixelsPerUnit;
        //Last 4 verts are always a new line... (\n)
        int vertCount = verts.Count;

        // We have no verts to process just return (case 1037923)
        if (vertCount <= 0)
        {
            toFill.Clear();
            return;
        }

        Vector2 roundingOffset = new Vector2(verts[0].position.x, verts[0].position.y) * unitsPerPixel;
        roundingOffset = PixelAdjustPoint(roundingOffset) - roundingOffset;
        toFill.Clear();
        if (roundingOffset != Vector2.zero)
        {
            for (int i = 0; i < vertCount; ++i)
            {
                int tempVertsIndex = i & 3;
                m_TempVerts[tempVertsIndex] = verts[i];
                m_TempVerts[tempVertsIndex].position *= unitsPerPixel;
                m_TempVerts[tempVertsIndex].position.x += roundingOffset.x;
                m_TempVerts[tempVertsIndex].position.y += roundingOffset.y;
                if (tempVertsIndex == 3)
                    toFill.AddUIVertexQuad(m_TempVerts);
            }
        }
        else
        {
            for (int i = 0; i < vertCount; ++i)
            {
                int tempVertsIndex = i & 3;
                m_TempVerts[tempVertsIndex] = verts[i];
                m_TempVerts[tempVertsIndex].position *= unitsPerPixel;
                if (tempVertsIndex == 3)
                    toFill.AddUIVertexQuad(m_TempVerts);
            }
        }

        m_DisableFontTextureRebuiltCallback = false;
    }
}
