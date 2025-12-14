using GPCommon;
using System;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage)), DisallowMultipleComponent]
public class SpineShower : MonoBehaviour
{
    public static Action<RawImage, SpineShower> OnAwakeAction;
    public static Action<RawImage> OnEnableAction;
    public static Action<RawImage> OnDisableAction;
    public static Action<RawImage> OnDestroyAction;

    public GameObject SpineStageTemplate { set; private get; }

    private RawImage _rawImage;
    private RenderTexture _renderTexture;
    private SpineStage spineStageInstance;

    static GameObjectPool spineStagePool;

    private const float RtScale = 1.5f;

    public void Awake()
    {
        if (spineStagePool == null)
            spineStagePool = GameObjectPool.CreateSetActivePool("SpineStagePool");

        _rawImage = GetComponent<RawImage>();

        OnAwakeAction?.Invoke(_rawImage, this);
    }

    private void OnEnable()
    {
        if (spineStageInstance == null)
        {
            spineStageInstance = spineStagePool.Get(SpineStageTemplate, null).GetComponent<SpineStage>();
        }
        _renderTexture = RenderTexture.GetTemporary((int)(_rawImage.rectTransform.rect.width * RtScale), (int)(_rawImage.rectTransform.rect.height * RtScale), 0);
        _rawImage.texture = _renderTexture;
        spineStageInstance.SetTargetTexture(_renderTexture);
        OnEnableAction?.Invoke(_rawImage);
    }

    private void OnDisable()
    {
        if (spineStageInstance != null && spineStageInstance.gameObject != null)
        {
            spineStagePool.Release(spineStageInstance.gameObject);
            spineStageInstance.OnDispose();
            spineStageInstance = null;
        }
        _rawImage.texture = null;
        if (_renderTexture != null)
        {
            RenderTexture.ReleaseTemporary(_renderTexture);
            _renderTexture = null;
        }
        OnDisableAction?.Invoke(_rawImage);
    }

    private void OnDestroy()
    {
        if (!_isQuit)
            OnDestroyAction?.Invoke(_rawImage);
    }

    private bool _isQuit;
    private void OnApplicationQuit()
    {
        _isQuit = true;
    }

    public void SetSpine(GameObject spineAsset, Vector2 offset)
    {
        if (SpineStage.SpineStageIndex > 100)
        {
            SpineStage.SpineStageIndex = 0;
        }
        else
        {
            SpineStage.SpineStageIndex++;
        }
        spineStageInstance.SetSpineModel(spineAsset, offset);
        spineStageInstance.transform.localPosition = new Vector3(SpineStage.SpineStageIndex * 10, 0, 0);
    }
}
