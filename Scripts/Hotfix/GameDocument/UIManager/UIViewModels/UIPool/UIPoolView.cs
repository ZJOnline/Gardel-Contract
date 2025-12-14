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
    public class PoolItemList
    {
        public const string CommItem = "CommItem";
        public const string Patrol = "Patrol";
    }
    public class PoolControlSetting
    {
        /// <summary>
        /// 一共的最大数量
        /// </summary>
        public int maxPoolCount;
        public int minPoolCount;
    }
    /// <summary>
    /// 用来管理全局uicontorl的池子 目前只有commitem的相关子item
    /// </summary>
    [UIViewModel("UIPoolView", EnumUIType.Page)]
    public partial class UIPoolView : UIViewModelBase
    {
        public static UIPoolView Ins;
        private static Dictionary<string, UIPoolItem> dic = new Dictionary<string, UIPoolItem>();
        static Dictionary<string, PoolControlSetting> settings = new Dictionary<string, PoolControlSetting>();
        protected override void OnAwake()
        {
            Ins = this;
            settings.Add(PoolItemList.CommItem, new PoolControlSetting() { maxPoolCount = 60, minPoolCount = 30 });
            var uipoolItem = TryGetControl(PoolItemList.CommItem);
            uipoolItem.InitPrefab<SimpleItem>(20);
            uipoolItem.InitPrefab<PetPetDebrisItem>(10);
            uipoolItem.InitPrefab<RewardPetItem>(3);
        }
        protected async override void OnDispose()
        {
            Debug.Log("UIPoolView onDispose");
            dic.Clear();
            settings.Clear();
            Ins = null;
        }
        public static UIPoolItem TryGetControl(string key)
        {
            UIPoolItem uIPool = null;

            if (Ins == null || Ins.gameObject.Equals(null))
            {
                GameDocument.Instance.UIManager.ShowUI<UIPoolView>();
                if (Ins == null || Ins.gameObject.Equals(null))
                {
                    Debug.LogError("获取失败，UIPoolView还未准备好，调用时机是否正确？");
                    return default;
                }
            }

            if (!dic.ContainsKey(key))
            {
                uIPool = Ins.CreateChildController<UIPoolItem>(AssetList.UIPoolItem, Ins.Pool.transform);
                if (settings.ContainsKey(key))
                {
                    var setting = settings[key];
                    uIPool.InitSetting(setting.minPoolCount, setting.maxPoolCount);
                }
                uIPool.gameObject.name = $"[{key}]";
                Debug.Log($"创建uipoolItem：{key}");
                dic.Add(key, uIPool);
            }
            uIPool = dic[key];
            if (uIPool == null || uIPool.gameObject.Equals(null))
            {
                //#if !ILRuntime
                //                if (Define.IsEditorMode)
                //                {
                //                    UnityEditor.EditorUtility.DisplayDialog("发现ui缓存池异常", "请联系相关人员来查看", "确定");
                //                }
                //#endif 
                Debug.LogError("发现异常uipoolitem已被销毁");
                if (uIPool == null)
                {
                    Debug.LogError("uIPool == null");
                }
                else if (uIPool.gameObject.Equals(null))
                {
                    Debug.LogError("uIPool.gameObject.Equals(null)");
                }

                dic.Remove(key);
                uIPool = Ins.CreateChildController<UIPoolItem>(AssetList.UIPoolItem, Ins.Pool.transform);
                if (settings.ContainsKey(key))
                {
                    var setting = settings[key];
                    uIPool.InitSetting(setting.minPoolCount, setting.maxPoolCount);
                }
                uIPool.gameObject.name = $"[{key}]";
                dic.Add(key, uIPool);
                return uIPool;
            }
            return uIPool;
        }

        public static TControl CreateItem<TControl>(UIControllerBase parent, Transform parentNode, string key = null, object parameter = null) where TControl : UIControllerBase, new()
        {
            if (key == null)
            {//默认commitem
                key = PoolItemList.CommItem;
            }
            return TryGetControl(key).CreateItem<TControl>(parent, parentNode, parameter) as TControl;
        }
        public static void ReleaseChildren(Transform parentNode, UIControllerBase parent, Func<GameObject, bool> check = null, string key = null)
        {
            if (string.IsNullOrEmpty(key))
            {//默认commitem
                key = PoolItemList.CommItem;
            }
            if ((Ins?.UIState ?? EnumViewState.Disposed) != EnumViewState.Disposed)//uipoolview 销毁时，不执行回收
            {
                TryGetControl(key).ReleaseChildren(parentNode, parent, check);
            }
        }
        /// <summary>
        /// 回收
        /// </summary>
        /// <param name="parent"></param>
        /// <param name="checkFunc"></param>
        public static void ReleaseItem(UIControllerBase target, UIControllerBase parent, string key = null)
        {
            if (string.IsNullOrEmpty(key))
            {//默认commitem
                key = PoolItemList.CommItem;
            }
            TryGetControl(key).ReleaseItem(target, parent);
        }
        public static void RelaseAllItemByKey(string key)
        {
            if (dic.ContainsKey(key))
            {
                dic[key].Dispose();
                dic.Remove(key);
            }
        }
        public static void RelaseAllItemByValue(UIPoolItem value)
        {
            string key = null;
            foreach (var it in dic)
            {
                if (it.Value == value)
                {
                    key = it.Key;
                }
            }
            if (key != null)
            {
                dic.Remove(key);
            }
        }
    }
}