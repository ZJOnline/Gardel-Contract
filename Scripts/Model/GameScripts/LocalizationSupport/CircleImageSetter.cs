using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class CircleImageSetter : MonoBehaviour
{
    Image image;

    public Material CircleMate => image != null ? image.material : default;

    [Header("非运行状态下,材质球的参数值")]
    public float LengthRate = 0.11f;

    [ContextMenu("RefreshShader")]
    public void RefreshCircleShader()
    {
        if (image == null)
            image = GetComponent<Image>();

        if (image == null) return;

        var UVCenter = image.sprite.GetSpriteUVCenterInAtlas();

        var sprite = image.sprite;
        image.material = new Material(image.material);
        var w = sprite.texture.width;
        var h = sprite.texture.height;
        var sx = sprite.textureRect.x * 1.0f / w;
        var sy = sprite.textureRect.y * 1.0f / h;
        var wr = sprite.textureRect.width / w;
        var hr = sprite.textureRect.height / h;
        var wr_2 = wr / 2;
        var hr_2 = hr / 2;
        image.material.SetFloat("_CenterX", sx + wr_2);
        image.material.SetFloat("_CenterY", sy + hr_2);
        image.material.SetFloat("_Width", wr_2);
        image.material.SetFloat("_Height", hr_2);
        image.material.SetFloat("_LengthRate", LengthRate * 4);//magic number,我也没搞懂
    }
}
