using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using GPCommon;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    public interface IPoolLoader
    {
        /// <summary>
        /// ui恢复
        /// </summary>
        void RecoveryCommItem();
        /// <summary>
        /// 回收
        /// </summary>
        void HardReleaseItems();
    }

    /// <summary>
    /// 局部池子
    /// </summary>
    public partial class UIPoolItem : UIControllerBase
    {
        /// <summary>
        /// 一共的最大数量
        /// </summary>        
        int maxPoolCount = 60;
        int minPoolCount = 30;

        [UISerializable]
        public int max;
        [UISerializable]
        public int min;
        Dictionary<string, GameObject> prefabDic = new Dictionary<string, GameObject>();
        Dictionary<GameObject, UIControllerBase> allPool = new Dictionary<GameObject, UIControllerBase>();
        Dictionary<GameObject, string> insPrefabNameMap = new Dictionary<GameObject, string>();
        Dictionary<string, List<UIControllerBase>> itemFreePool = new Dictionary<string, List<UIControllerBase>>();
        public Func<Type, object, string> GetPrfabNameFunc;
        protected override void OnAwake()
        {
            //if (max > 0 && min > 0)
            {
                InitSetting(min, max);
            }
        }
        public void InitSetting(int min, int max)
        {
            maxPoolCount = max;
            minPoolCount = min;
        }
        public void InitPrefab<TControl>(int initNum, object parameter = null) where TControl : UIControllerBase, new()
        {
            Type poolEnum = typeof(TControl);
            string prefabName = GetPrefabName(poolEnum, parameter);

            if (!itemFreePool.ContainsKey(prefabName))
            {
                itemFreePool.Add(prefabName, new List<UIControllerBase>());
            }
            var list = itemFreePool[prefabName];
            for (int i = 0; i < initNum; i++)
            {
                var it = InsNewObj<TControl>(this, gameObject.transform, parameter);
                list.Add(it);
                AddChild(it);
            }
            Debug.Log($"InitPrefab {prefabName} :{initNum}");
        }
        private TControl GetItemFromPool<TControl>(UIObject parent, Transform parentPos, object parameter) where TControl : UIControllerBase, new()
        {
            TControl it = null;
            Type poolEnum = typeof(TControl);

            string prefabName = GetPrefabName(poolEnum, parameter);
            if (itemFreePool.ContainsKey(prefabName))
            {
                var list = itemFreePool[prefabName];
                //Debug.LogError("prefabName=>"+ prefabName + ": "+list.Count);
                if (list.Count == 0)
                {
                    it = InsNewObj<TControl>(parent, parentPos, parameter);
                    list.Add(it);
                    AddChild(it);
                }
                else
                {
                    it = (TControl)list.First();
                    it.gameObject.transform.SetParent(parentPos, false);
                }
                list.Remove(it);
            }
            else
            {
                //Debug.LogError("prefabName=>" + prefabName + ": 0" );
                itemFreePool.Add(prefabName, new List<UIControllerBase>());
                it = InsNewObj<TControl>(parent, parentPos, parameter);
                AddChild(it);
            }
            RemoveChild(it);

            //Debug.Log($"uiPoolView  freePool:{GetPoolSum()} allPool:{allPool.Count} prefabDic:{prefabDic.Count}");
            return it;
        }
        public TControl InsNewObj<TControl>(UIObject parent, Transform parentPos, object parameter) where TControl : UIControllerBase, new()
        {
            Type poolEnum = typeof(TControl);

            string prefabName = null;
            prefabName = GetPrefabName(poolEnum, parameter);
            GameObject prefab = GetOrAddPrefab(prefabName);
            GameObject prefabIns = GameObject.Instantiate(prefab, parentPos, false);
            TControl control = parent.AddMissingController<TControl>(prefabIns);
            allPool.Add(prefabIns, control);
            insPrefabNameMap[prefabIns] = prefabName;
            return control;
        }
        List<UIControllerBase> needDestroy = new List<UIControllerBase>();
        public void CheckCount()
        {
            if (maxPoolCount == 0 && minPoolCount == 0)//池子最大最小值为0时，不处理移除
                return;
            needDestroy.Clear();
            int poolSum = GetPoolSum();
            if (poolSum > maxPoolCount)
            {
                List<UIControllerBase> list = new List<UIControllerBase>();
                foreach (var it in itemFreePool)
                {
                    list.AddRange(it.Value);
                }
                for (int i = 0; i < list.Count - minPoolCount; i++)
                {
                    needDestroy.Add(list[i]);
                }
            }
            if (needDestroy.Count > 0)
            {
                DestroyItem(needDestroy);
                //Debug.Log($"uiPoolView start clear cache min:{commItemMinPoolCount} max:{commItemMaxPoolCount} cur:{poolSum}");
            }
            //Debug.Log($"uiPoolView  freePool:{GetPoolSum()} allPool:{allPool.Count} prefabDic:{prefabDic.Count}");
        }
        public int GetPoolSum()
        {
            int sum = 0;
            foreach (var it in itemFreePool)
            {
                sum += it.Value.Count;
            }
            return sum;
        }
        public void DestroyItem(List<UIControllerBase> needDestroy)
        {
            foreach (var it in needDestroy)
            {
                string key = GetPrefabNameByIns(it);
                if (key == null)
                {
                    Debug.LogError($"not find prefab name it is {it.gameObject.name}");
                }
                else
                {
                    List<UIControllerBase> list = itemFreePool[key];
                    RemoveChild(it);//ui列表清除
                    if (list.Contains(it))//空闲缓存列表删除
                    {
                        list.Remove(it);
                    }
                    else
                    {
                        Debug.Log("Error");
                    }
                }
                if (allPool.ContainsKey(it.gameObject))//all引用列表删除
                {
                    allPool.Remove(it.gameObject);
                    insPrefabNameMap.Remove(it.gameObject);
                }
                else
                {
                    Debug.Log("removeError");
                }
                it.Dispose();//删除物体
            }
        }
        public UIControllerBase GetUIContorl(GameObject gameObject)
        {
            if (allPool.ContainsKey(gameObject))//all引用列表删除
                return allPool[gameObject];
            return null;
        }

        public string GetPrefabNameByIns(UIControllerBase taret)
        {
            if (insPrefabNameMap.ContainsKey(taret.gameObject))
                return insPrefabNameMap[taret.gameObject];
            return null;
        }
        private string GetPrefabName(Type poolEnum, object parameter)
        {
            string controllerAssetName = null;
            if (GetPrfabNameFunc != null)
            {
                controllerAssetName = GetPrfabNameFunc(poolEnum, parameter);
            }
            else if (poolEnum == typeof(SimpleItem))
            {
                controllerAssetName = AssetList.SimpleItem;
            }
            else if (poolEnum == typeof(PetPetDebrisItem))
            {
                controllerAssetName = AssetList.PetPetDebrisItem;
            }
            else if (poolEnum == typeof(RewardPetItem))
            {
                controllerAssetName = AssetList.RewardPetItem;
            }
            else if (poolEnum == typeof(SimpleRuneItem))
            {
                controllerAssetName = AssetList.SimpleRuneItem;
            }
            //else if (poolEnum == typeof(GemstoneItem))
            //{
            //    controllerAssetName = AssetList.GemstoneItem;
            //}
            else if (poolEnum == typeof(SimpleGemItem))
            {
                controllerAssetName = AssetList.SimpleGemItem;
            }
            else if (poolEnum == typeof(SimpleInscription))
            {
                controllerAssetName = AssetList.SimpleInscription;
            }
            else if (poolEnum == typeof(CommPetItem))
            {
                if (parameter == null)
                {
                    controllerAssetName = AssetList.CommPetItem;
                }
                else
                {
                    switch ((CommPetItemPrefabType)(parameter))
                    {
                        case CommPetItemPrefabType.CommPetItem:
                            controllerAssetName = AssetList.CommPetItem;
                            break;
                        case CommPetItemPrefabType.CommPetItemSkin:
                            controllerAssetName = AssetList.CommPetItemSkin;
                            break;
                        default:
                            controllerAssetName = AssetList.CommPetItem;
                            break;
                    }
                }
            }

            return controllerAssetName;
        }

        private GameObject GetOrAddPrefab(string controllerAssetName)
        {
            GameObject prefabIns = null;
            if (!prefabDic.ContainsKey(controllerAssetName))
            {
                var info = GameDocument.Instance.UIManager.GetUIControllerInfo(controllerAssetName);
                if (info != null)
                {
                    var assetName = controllerAssetName;
                    var assetBundleName = info.UIControllerAssetBundleName;
                    var className = info.UIControllerClassName;
                    GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(assetBundleName);
                    var prefabObj = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(assetBundleName, assetName) as GameObject;
                    prefabIns = GameObject.Instantiate(prefabObj, gameObject.transform, false);
                    prefabIns.name = controllerAssetName + "_prefab";


                    prefabDic.Add(controllerAssetName, prefabIns);
                }
            }
            else
            {
                prefabIns = prefabDic[controllerAssetName];
            }
            return prefabIns;
        }

        public TControl CreateItem<TControl>(UIObject parent, Transform parentPos, object parameter = null) where TControl : UIControllerBase, new()
        {
            return GetItemFromPool<TControl>(parent, parentPos, parameter);
        }
        public void ReleaseChildren(Transform parentPos, UIObject parent, Func<GameObject, bool> check = null)
        {
            List<UIControllerBase> needReleas = new List<UIControllerBase>();
            if (parentPos == null || parentPos.Equals(null))
            {
                Debug.LogError(parent + "已被销毁");
                return;
            }
            foreach (Transform it in parentPos)
            {
                UIControllerBase item = GetUIContorl(it.gameObject);
                needReleas.Add(item);
            }

            foreach (var item in needReleas)
            {
                if (item != null && (check == null || check.Invoke(item.gameObject)))
                {
                    ReleaseItem(item, parent);
                }
            }
        }
        /// <summary>
        /// 回收
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="checkFunc"></param>
        public void ReleaseItem(UIControllerBase target, UIObject parent)
        {
            string key = GetPrefabNameByIns(target);
            if (target != null)
            {
                parent.RemoveChild(target);
                AddChild(target);
                if (itemFreePool.ContainsKey(key))
                {
                    var list = itemFreePool[key];
                    if (!list.Contains(target))
                    {
                        list.Add(target);
                    }
                    else
                    {
                        Debug.LogError("多次释放预制池");
                    }
                }
                target.gameObject.transform.SetParent(gameObject.transform, false);
            }
            CheckCount();
        }
        ///// <summary>
        ///// 是否需要回收
        ///// </summary>
        ///// <param name="parent"></param>
        ///// <param name="checkFunc"></param>
        ///// <returns></returns>
        //public bool CanReleaseCommItem()
        //{
        //    if (GetPoolSum() < (maxPoolCount - 1))
        //    {
        //        return true;
        //    }
        //    return false;
        //}
        protected override void OnDispose()
        {
            base.OnDispose();
            Debug.Log("UIPoolItem onDispose");
            UIPoolView.RelaseAllItemByValue(this);
            GetPrfabNameFunc = null;
        }


    }

}