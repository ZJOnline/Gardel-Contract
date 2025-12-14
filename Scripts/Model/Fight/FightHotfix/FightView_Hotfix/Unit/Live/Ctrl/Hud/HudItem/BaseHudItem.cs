using ETModel;
using GameCore.Utils;
using UnityEngine;

public abstract class BaseHudItem
{
    protected LiveUnitHudCtrl _ctrl;
    private string _prefabPath;
    private HudItemType _hudItemType;
    private GameObject _parent;
    private GameObject _gameObject;
    protected RectTransform _rectTransform;

    protected abstract void OnInit();
    protected abstract void OnDispose();
    public abstract float GetHeight();

    public void Init(LiveUnitHudCtrl ctrl, GameObject parent, HudItemType hudItemType, float offset)
    {
        _ctrl = ctrl;
        _parent = parent;
        _hudItemType = hudItemType;
        _prefabPath = HudItemUtil.GetPrefabPath(hudItemType);
        var prefab = ResourcesHelper.LoadSingleAsset(_prefabPath, AssetType.Misc);
        _gameObject = GameObject.Instantiate(prefab) as GameObject;
        GameObjectUtil.AttachChild(parent, _gameObject);
        _rectTransform = _gameObject.GetComponent<RectTransform>();
        _rectTransform.anchoredPosition = new Vector2(0, offset);
        OnInit();
    }

    public void Dispose()
    {
        _ctrl = null;
        _parent = null;
        OnDispose();
        if (_gameObject != null)
        {
            ResourcesHelper.UnloadBundle(_prefabPath, AssetType.Misc);
            _prefabPath = null;
            GameObject.Destroy(_gameObject);
            _gameObject = null;
            _rectTransform = null;
        }
    }

    public virtual void Update(float deltaTime)
    {

    }
}
