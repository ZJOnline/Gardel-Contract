using ETModel;
using GameClass.Effect;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class EffectAssetManager
{
    #region Singleton
    private static EffectAssetManager m_Instance;
    public static EffectAssetManager Instance
    {
        get
        {
            if (m_Instance == null)
            {
                m_Instance = new EffectAssetManager();
                m_Instance.m_AssetLevel = EffectAssetUtil.EffectAssetLevelCount;
                m_Instance.m_AssetCacheRoot = new GameObject("_Effect_Asset_Cache");
                m_Instance.m_AssetCacheRoot.SetActive(false);
                m_Instance.m_CacheTransform = m_Instance.m_AssetCacheRoot.transform;
                Object.DontDestroyOnLoad(m_Instance.m_AssetCacheRoot);
            }
            return m_Instance;
        }
    }
    #endregion

    private long m_AssetGId = 0;
    private int m_AssetLevel = 3;
    private GameObject m_AssetCacheRoot;
    private Transform m_CacheTransform;


    private long AssetGid
    {
        get
        {
            return ++m_AssetGId;
        }
    }

    public int AssetLevel
    {
        get
        {
            return m_AssetLevel;
        }
        set
        {
            if (m_AssetLevel != value)
            {
                m_AssetLevel = value;
                using (Dictionary<long, EffectAssetWrap>.Enumerator e = m_ActiveDic.GetEnumerator())
                {
                    while (e.MoveNext())
                    {
                        e.Current.Value.SetLevel(m_AssetLevel);
                    }
                }
                using (Dictionary<string, Stack<EffectAssetWrap>>.Enumerator e = m_CacheDic.GetEnumerator())
                {
                    while (e.MoveNext())
                    {
                        foreach (var effect in e.Current.Value)
                        {
                            effect.SetLevel(m_AssetLevel);
                        }
                    }
                }
            }
        }
    }


    #region Effect Asset
    //类缓存池，资源已销毁
    private Stack<EffectAssetWrap> m_WrapPool = new Stack<EffectAssetWrap>();
    //缓存的特效资源
    private Dictionary<string, Stack<EffectAssetWrap>> m_CacheDic = new Dictionary<string, Stack<EffectAssetWrap>>();
    //活跃的特效资源
    private Dictionary<long, EffectAssetWrap> m_ActiveDic = new Dictionary<long, EffectAssetWrap>();
    //活跃的引用计数
    private Dictionary<string, int> m_ActiveCountDic = new Dictionary<string, int>();
    //不活跃队列
    private List<string> m_DeactiveList = new List<string>();

    private int m_CacheLimitCount = 10;
    /// <summary> UI实例缓存最大数量限制 </summary>
    public int CacheLimitCount
    {
        get { return m_CacheLimitCount; }
        set
        {
            m_CacheLimitCount = value;
        }
    }

    public async ETTask<EffectAssetWrap> GetEffectAsset(string effectName, I3DPos owner = null)
    {
        PlusActive(effectName);
        EffectAssetWrap effect;
        GetEffectAssetCacheStack(effectName, out Stack<EffectAssetWrap> stack);
        if (stack.Count > 0)
        {
            effect = stack.Pop();
        }
        else
        {
            effect = await LoadEffectAsset(effectName);
            if (effect == null)
            {
                return null;
            }
        }
        effect.OnReset(owner);
        m_ActiveDic.Add(effect.GId, effect);
        return effect;
    }

    public void ReclaimEffectAsset(EffectAssetWrap effect)
    {
        if(m_ActiveDic.ContainsKey(effect.GId))
        {
            m_ActiveDic.Remove(effect.GId);
            GetEffectAssetCacheStack(effect.EffectName, out Stack<EffectAssetWrap> stack);
            stack.Push(effect);
            if (m_AssetCacheRoot != null)
            {
                effect.SetCache(m_AssetCacheRoot.transform, Vector3.zero);
            }
            MinusActive(effect.EffectName);
        }
    }

    private void GetEffectAssetCacheStack(string effectName, out Stack<EffectAssetWrap> stack)
    {
        if (m_CacheDic.TryGetValue(effectName, out stack) == false)
        {
            stack = new Stack<EffectAssetWrap>();
            m_CacheDic.Add(effectName, stack);
        }
    }

    private async ETTask<EffectAssetWrap> LoadEffectAsset(string effectName)
    {
        Object asset = await ResourcesHelper.LoadSingleAssetAsync(effectName, AssetType.Effect);
        if (asset != null)
        {
            EffectAssetWrap effect = GetEffectAssetWrap();
            effect.InitAsset(asset, AssetGid, effectName, AssetLevel);
            return effect;
        }
        return null;
    }

    private EffectAssetWrap GetEffectAssetWrap()
    {
        if (m_WrapPool.Count > 0)
        {
            return m_WrapPool.Pop();
        }
        else
        {
            return new EffectAssetWrap();
        }
    }

    private void PlusActive(string effectName)
    {
        if (m_ActiveCountDic.TryGetValue(effectName, out int count))
        {
            m_ActiveCountDic[effectName] = count + 1;
        }
        else
        {
            m_ActiveCountDic[effectName] = 1;
        }
        if (m_DeactiveList.Contains(effectName))
        {
            m_DeactiveList.Remove(effectName);
        }
    }

    private void MinusActive(string effectName)
    {
        if (m_ActiveCountDic.TryGetValue(effectName, out int count))
        {
            if (count > 0)
            {
                m_ActiveCountDic[effectName] = count - 1;
                if (count == 1)
                {
                    m_DeactiveList.Remove(effectName);
                    m_DeactiveList.Add(effectName);
                    if (m_DeactiveList.Count > m_CacheLimitCount)
                    {
                        DisposeCachAssets(m_DeactiveList[0]);
                    }
                }
                return;
            }
        }
        Log.Error($"特效资源引用计数异常！ModelId:{effectName}，count:{count}");
    }


    private void DisposeCachAssets(string effectName)
    {
        GetEffectAssetCacheStack(effectName, out Stack<EffectAssetWrap> stack);
        if (stack != null)
        {
            foreach (var assetWrap in stack)
            {
                assetWrap.Dispose();
                m_WrapPool.Push(assetWrap);
            }
            ResourcesHelper.UnloadBundle(effectName, AssetType.Effect, stack.Count);
            stack.Clear();
        }
        m_DeactiveList.Remove(effectName);
    }

    public void DisposeAllCachAssets()
    {
        if(m_ActiveDic.Count > 0)
        {
            var activeList = m_ActiveDic.Values.ToList();
            foreach (var assetWrap in activeList)
            {
                ReclaimEffectAsset(assetWrap);
            }
        }
        
        foreach (var kv in m_CacheDic)
        {
            string effectName = kv.Key;
            Stack<EffectAssetWrap> stack = kv.Value;
            foreach (var assetWrap in stack)
            {
                assetWrap.Dispose();
                m_WrapPool.Push(assetWrap);
            }
            ResourcesHelper.UnloadBundle(effectName, AssetType.Effect, stack.Count);
            stack.Clear();
        }
        m_CacheDic.Clear();
        m_DeactiveList.Clear();
    }
    #endregion
}
