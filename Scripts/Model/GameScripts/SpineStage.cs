using GameCore.Layer;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpineStage : MonoBehaviour
{
    public static int SpineStageIndex;

    public Camera StageCamera;
    public Transform SpineFix;


    public void SetTargetTexture(RenderTexture rt)
    {
        StageCamera.targetTexture = rt;
        StageCamera.enabled = true;
    }

    public GameObject SetSpineModel(GameObject spineModelSource, Vector2 offset)
    {
        Transform modelTrans = spineModelSource.transform;
        modelTrans.SetParent(SpineFix);
        modelTrans.localPosition = Vector3.zero;
        modelTrans.localRotation = Quaternion.identity;

        SpineFix.localPosition = offset;
        SpineFix.localScale = Vector3.one;

        return spineModelSource;
    }

    public void OnDispose()
    {
        StageCamera.targetTexture = null;
        StageCamera.enabled = false;
    }
}
