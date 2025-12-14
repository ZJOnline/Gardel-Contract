using ETModel;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class AvatarAssetsManager
{
    #region Singleton
    private static AvatarAssetsManager m_Instance;
    private GameObject AssetRoot { get; set; }
    private Transform RootTransform { get; set; }
    public static AvatarAssetsManager Instance
    {
        get
        {
            if (m_Instance == null)
            {
                m_Instance = new AvatarAssetsManager();
                m_Instance.AssetRoot = new GameObject("_Avatar_Asset_Cache");
                m_Instance.AssetRoot.SetActive(false);
                m_Instance.RootTransform = m_Instance.AssetRoot.transform;
                Object.DontDestroyOnLoad(m_Instance.AssetRoot);
            }
            return m_Instance;
        }
    }
    #endregion

    //类缓存池，资源已销毁
    private Stack<AvatarAssetModelWrap> m_ModelWrapPool = new Stack<AvatarAssetModelWrap>();
    //缓存的模型资源
    private Dictionary<int, Stack<AvatarAssetModelWrap>> m_ModelCacheDic = new Dictionary<int, Stack<AvatarAssetModelWrap>>();
    //活跃的引用计数
    private Dictionary<int, int> m_ActiveCountDic = new Dictionary<int, int>();
    //不活跃队列
    private List<int> m_DeactiveList = new List<int>();
    private const int MAX_DEACTIVE_COUNT = 10;

    public async ETTask<AvatarAssetModelWrap> GetModelAsset(int id)
    {
        PlusActive(id);
        Stack<AvatarAssetModelWrap> stack;
        GetModelAssetCacheStack(id, out stack);
        if (stack.Count > 0)
        {
            return stack.Pop();
        }
        else
        {
            return await LoadModelAsset(id);
        }
    }

    public void ReclaimModelAsset(AvatarAssetModelWrap model)
    {
        if(model !=null)
        {
            model.Away(RootTransform);
            GetModelAssetCacheStack(model.Id, out Stack<AvatarAssetModelWrap> stack);
            stack.Push(model);
            MinusActive(model.Id);
        }
    }

    private void GetModelAssetCacheStack(int id, out Stack<AvatarAssetModelWrap> stack)
    {
        if (!m_ModelCacheDic.TryGetValue(id, out stack))
        {
            stack = new Stack<AvatarAssetModelWrap>();
            m_ModelCacheDic.Add(id, stack);
        }
    }

    private async ETTask<AvatarAssetModelWrap> LoadModelAsset(int id)
    {
        Object asset = await ResourcesHelper.LoadSingleAssetAsync(id.ToString(), AssetType.Model);
        if (asset != null)
        {
            AvatarAssetModelWrap model = GetModelAssetWrap();
            if(model.Init(GameObject.Instantiate(asset) as GameObject, id))
            {
                return model;
            }
            else
            {
                Log.Error($"【Avatar Model Load Error】==> Model Asset({id}) Init Failure");
            }
        }
        return null;
    }

    private AvatarAssetModelWrap GetModelAssetWrap()
    {
        if (m_ModelWrapPool.Count > 0)
        {
            return m_ModelWrapPool.Pop();
        }
        else
        {
            return new AvatarAssetModelWrap();
        }
    }

    private void PlusActive(int modelId)
    {
        if(m_ActiveCountDic.TryGetValue(modelId, out int count))
        {
            m_ActiveCountDic[modelId] = count + 1;
        }
        else
        {
            m_ActiveCountDic[modelId] = 1;
        }
        if(m_DeactiveList.Contains(modelId))
        {
            m_DeactiveList.Remove(modelId);
        }
    }

    private void MinusActive(int modelId)
    {
        if (m_ActiveCountDic.TryGetValue(modelId, out int count))
        {
            if(count > 0)
            {
                m_ActiveCountDic[modelId] = count - 1;
                if(count == 1)
                {
                    m_DeactiveList.Remove(modelId);
                    m_DeactiveList.Add(modelId);
                    if(m_DeactiveList.Count > MAX_DEACTIVE_COUNT)
                    {
                        DisposeCachAssets(m_DeactiveList[0]);
                    }
                }
                return;
            }
        }
        Log.Error($"宠物Spine资源引用计数异常！ModelId:{modelId}，count:{count}");
    }

    private bool HasActive(int modelId)
    {
        if (m_ActiveCountDic.TryGetValue(modelId, out int count))
        {
            if (count > 0)
            {
                return true;
            }
        }
        return false;
    }

    private void DisposeCachAssets(int modelId)
    {
        GetModelAssetCacheStack(modelId, out Stack<AvatarAssetModelWrap> stack);
        if(stack != null)
        {
            foreach (var assetWrap in stack)
            {
                assetWrap.Dispose();
                m_ModelWrapPool.Push(assetWrap);
            }
            ResourcesHelper.UnloadBundle(modelId.ToString(), AssetType.Model, stack.Count);
            stack.Clear();
        }
        m_DeactiveList.Remove(modelId);
    }

    public void DisposeAllCachAssets()
    {
        foreach (var kv in m_ModelCacheDic)
        {
            int modelId = kv.Key;
            Stack<AvatarAssetModelWrap> stack = kv.Value;
            foreach (var assetWrap in stack)
            {
                assetWrap.Dispose();
                m_ModelWrapPool.Push(assetWrap);
            }
            ResourcesHelper.UnloadBundle(modelId.ToString(), AssetType.Model, stack.Count);
            stack.Clear();
        }
        m_ModelCacheDic.Clear();
        m_DeactiveList.Clear();
    }
}
