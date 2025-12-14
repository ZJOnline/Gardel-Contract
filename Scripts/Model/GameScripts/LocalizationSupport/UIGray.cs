using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//=====================================================
// - FileName:      UIGray.cs
// - Created:       codingriver
//======================================================

using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 图片置灰
/// </summary>
public static class UIGray
{
    private static Material grayMat;

    private static Material defaultMat;
    /// <summary>
    /// 创建置灰材质球
    /// </summary>
    /// <returns></returns>
    private static Material GetGrayMat()
    {
        if (grayMat == null)
        {
            Shader shader = ShaderManager.Instance.Find("Custom/UI-Gray");
            if (shader == null)
            {
                Debug.Log("null");
                return null;
            }
            Material mat = new Material(shader);
            grayMat = mat;
        }

        return grayMat;
    }

    private static Material GetdefaultMat()
    {
        if (defaultMat == null)
        {
            Shader shader = ShaderManager.Instance.Find("UI/Default");
            if (shader == null)
            {
                Debug.Log("null");
                return null;
            }
            Material mat = new Material(shader);
            defaultMat = mat;
        }

        return defaultMat;
    }
    /// <summary>
    /// 图片置灰
    /// </summary>
    /// <param name="img"></param>
    public static void SetUIGray(this Text text)
    {
        text.material = GetGrayMat();
        text.SetMaterialDirty();
    }

    /// <summary>
    /// 图片恢复
    /// </summary>
    /// <param name="img"></param>
    public static void Recovery(this Text text, Material source = null)
    {
        if (text.material == GetGrayMat())
            text.material = source;
    }
    /// <summary>
    /// 图片置灰
    /// </summary>
    /// <param name="img"></param>
    public static void SetUIGray(this Image image)
    {
        if (image.material == null || image.material != null && image.material.shader.name.Equals("UI/Default"))
        {
            image.material = GetGrayMat();
            image.SetMaterialDirty();
        }

    }

    /// <summary>
    /// 图片恢复
    /// </summary>
    /// <param name="img"></param>
    public static void Recovery(this Image image, Material source = null)
    {
        if (image.material == GetGrayMat())
            image.material = source;
    }
    public static void SetUIGrayInChildren(this GameObject gameObject)
    {
        var imgs = gameObject.GetComponentsInChildren<Image>();
        var Length = imgs.Length;
        for (int i = 0; i < Length; i++)
        {
            imgs[i].SetUIGray();
        }
        var texts = gameObject.GetComponentsInChildren<Text>();
        Length = texts.Length;
        for (int i = 0; i < Length; i++)
        {
            texts[i].SetUIGray();
        }
    }
    public static void RecoveryInChildren(this GameObject gameObject)
    {
        var imgs = gameObject.GetComponentsInChildren<Image>();
        var Length = imgs.Length;
        for (int i = 0; i < Length; i++)
        {
            imgs[i].Recovery();
        }
        var texts = gameObject.GetComponentsInChildren<Text>();
        Length = texts.Length;
        for (int i = 0; i < Length; i++)
        {
            texts[i].Recovery();
        }
    }
}
