using GameClass.Effect;
using GameCore.Layer;
using UnityEngine;


public class EffectAssetWrap
{
    private enum EffectAssetState
    {
        Stop,
        Play,
        Pause,
    }
    public string EffectName { get; private set; }
    public long GId { get; private set; }
    public GameObject GameObject { get; private set; }
    public EffectPropsProxy Proxy { get; private set; }
    private EffectAssetState State { get; set; }
    private EffectLevelPropsProxy[] LevelProxys { get; set; }

    private Renderer[] _renderers;
    private I3DPos _owner;
    private DepthControl _depthControl = new DepthControl();

    public EffectAssetWrap()
    {

    }

    public void InitAsset(Object asset, long gid, string effectName, int level)
    {
        GId = gid;
        EffectName = effectName;
        Proxy = (asset as GameObject).GetComponent<EffectPropsProxy>();
        State = EffectAssetState.Stop;
        LevelProxys = new EffectLevelPropsProxy[Proxy.Levels.Length];
        GameObject = new GameObject();
        SetLevel(level, false);
#if UNITY_EDITOR
        GameObject.name = EffectName + "(" + GId + ")";
#endif
    }

    public void OnReset(I3DPos owner = null)
    {
        _owner = owner;
        Stop();
        _depthControl.SetDepth(_renderers, Proxy.depthType, _owner);
    }

    public void SetLevel(int level, bool isUpdateDepth = true)
    {
        if (GameObject == null)
        {
            Debug.LogError("EffectAssetWrap Warning!!");
            return;
        }
        for (int i = 0; i < LevelProxys.Length; ++i)
        {
            EffectLevelPropsProxy levelproxy = LevelProxys[i];
            if (level > i && levelproxy == null && Proxy.Levels[i] != null && Proxy.Levels[i] is GameObject)
            {
                GameObject levelGameObject = Object.Instantiate<GameObject>(Proxy.Levels[i]);
                levelGameObject.transform.SetParent(GameObject.transform, false);
                //GameLayer.SetLayer(levelGameObject, GameObject.layer, true);
                levelproxy = levelGameObject.GetComponent<EffectLevelPropsProxy>();
                LevelProxys[i] = levelproxy;
                switch (State)
                {
                    case EffectAssetState.Play:
                        levelproxy.Play();
                        break;
                    case EffectAssetState.Pause:
                        levelproxy.Pause();
                        break;
                    case EffectAssetState.Stop:
                        levelproxy.Stop();
                        break;
                }
            }
            else if (levelproxy != null && level <= i)
            {
                LevelProxys[i] = null;
                GameObject levelGameObject = levelproxy.gameObject;
                Object.Destroy(levelproxy);
                Object.Destroy(levelGameObject);
            }
        }
        _renderers = GameObject.GetComponentsInChildren<Renderer>(true);
        if (isUpdateDepth)
        {
            _depthControl.SetDepth(_renderers, Proxy.depthType, _owner);
        }

    }



    public void SetParent(Transform parent, Vector3? position)
    {
        if (parent != null && GameObject != null)
        {
            GameObject.transform.SetParent(parent);
            GameObject.transform.localScale = Vector3.one;
            GameObject.transform.localEulerAngles = Vector3.zero;
            if (position != null)
            {
                GameObject.transform.localPosition = position.Value;
            }
            GameLayer.SetLayer(GameObject, parent.gameObject.layer, true);
        }
    }

    public void SetTrasnformLocalScale(Vector3 scale)
    {
        if (GameObject != null)
        {
            EffectAssetUtil.SetTransformLocalScale(GameObject, scale);
        }
    }

    public void SetEffectSpeed(float speed)
    {
        foreach (var proxy in LevelProxys)
        {
            if (proxy != null)
            {
                proxy.SetEffectSpeed(speed);
            }
        }
    }

    public void Play(bool replay = false)
    {
        if (replay || EffectAssetState.Play != State)
        {
            State = EffectAssetState.Play;
            foreach (var proxy in LevelProxys)
            {
                if (proxy != null)
                {
                    proxy.Play();
                }
            }
        }
    }

    public void Pause()
    {
        if (EffectAssetState.Play == State)
        {
            State = EffectAssetState.Pause;
            foreach (var proxy in LevelProxys)
            {
                if (proxy != null)
                {
                    proxy.Pause();
                }
            }
        }
    }

    public void Resume()
    {
        if (EffectAssetState.Pause == State)
        {
            State = EffectAssetState.Play;
            foreach (var proxy in LevelProxys)
            {
                if (proxy != null)
                {
                    proxy.Resume();
                }
            }
        }
    }

    public void Stop()
    {
        if (EffectAssetState.Stop != State)
        {
            State = EffectAssetState.Stop;
            foreach (var proxy in LevelProxys)
            {
                if (proxy != null)
                {
                    proxy.Stop();
                }
            }
        }
    }

    public void SetCache(Transform parent, Vector3 position)
    {
        _owner = null;
        SetTrasnformLocalScale(Vector3.one);
        SetEffectSpeed(1);
        Stop();
        SetParent(parent, position);
        _depthControl.Disable();
    }

    public void Dispose()
    {
        SetLevel(-1, false);
        Proxy = null;
        LevelProxys = null;
        if (GameObject != null)
        {
            Object.Destroy(GameObject);
        }
        _depthControl.Disable();
    }
}

