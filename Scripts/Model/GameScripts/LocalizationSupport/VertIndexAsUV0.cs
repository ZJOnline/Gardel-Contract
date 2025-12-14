using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;
public class VertIndexAsUV0 : BaseMeshEffect
{
    private Image mImage;
    private Vector4 outUV;
    private Material mMat;
    public override void ModifyMesh(VertexHelper vh)
    {
        if (!gameObject.activeSelf)
            return;

        if (mImage == null)
            mImage = GetComponent<Image>();

        if (mImage.sprite == null)
            return;

        if (mMat == null)
            mMat = mImage.material;

        outUV = DataUtility.GetOuterUV(mImage.overrideSprite);
        UIVertex vert = new UIVertex();
        for (var i = 0; i < vh.currentVertCount; i++)
        {
            vh.PopulateUIVertex(ref vert, i);
            vert.uv0.x = (i >> 1);
            vert.uv0.y = ((i >> 1) ^ (i & 1));
            // vert.uv1 = Caluv1 (vert.uv0);
            vh.SetUIVertex(vert, i);
        }
        mMat.SetVector("rectUV", outUV);
    }

}
