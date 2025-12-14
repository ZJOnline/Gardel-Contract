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

namespace ETHotfix
{
    /// <summary>
    /// 简易池子
    /// </summary>
    public class UIControlPool : UIControllerBase
    {
        [UIFieldInit("prefab")]
        GameObject prefab;
        List<GameObject> activtyPool = new List<GameObject>();
        List<GameObject> freePool = new List<GameObject>();
        Dictionary<GameObject, UIControllerBase> dic = new Dictionary<GameObject, UIControllerBase>();
        List<UIControllerBase> uIControllerBases = new List<UIControllerBase>();
        int startSiblingIndex = 0;
        public int ChildNum => freePool.Count + activtyPool.Count;
        public int ActivtyNum => activtyPool.Count;
        protected override void OnAwake()
        {
            if (prefab == null)
            {
                prefab = ChildrenUIList.Count > 0 ? ChildrenUIList.First().Value : null;
            }
            if (prefab != null)
            {
                prefab.SetActive(false);
                startSiblingIndex = prefab.transform.GetSiblingIndex();
            }
        }
        public void Init()
        {
            ReleaseAll();
            uIControllerBases.Clear();
        }
        public void AddItem<TData, TControl>(TData item, Action<TControl> action = null) where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            if (item == null)
                return;
            TControl control = GetItem<TControl>();
            int index = uIControllerBases.Count;
            int siblingIndex = startSiblingIndex + index;
            control.gameObject.transform.SetSiblingIndex(siblingIndex);
            control.PoolSetData(item);
            if (control is IUIPoolIndex poolIndex)
            {
                poolIndex.SetIndex(index);
            }
            uIControllerBases.Add(control);
            action?.Invoke(control);
        }
        public void AddList<TData, TControl>(IList<TData> list, Action<TControl> action = null) where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            if (list == null)
                return;
            for (int i = 0; i < list.Count; i++)
            {
                var it = list[i];
                TControl control = GetItem<TControl>();
                int index = uIControllerBases.Count + i;
                int siblingIndex = startSiblingIndex + index;
                control.gameObject.transform.SetSiblingIndex(siblingIndex);
                control.PoolSetData(it);
                if (control is IUIPoolIndex poolIndex)
                {
                    poolIndex.SetIndex(index);
                }
                uIControllerBases.Add(control);
                action?.Invoke(control);
            }
        }
        /// <summary>
        ///直接使用原control设置数据，【不会隐藏】。
        /// </summary>
        /// <typeparam name="TData"></typeparam>
        /// <typeparam name="TControl"></typeparam>
        /// <param name="list"></param>
        /// <param name="action"></param>
        public void RefreshItemDatas<TData, TControl>(IList<TData> list, Action<TControl> action = null) where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            if (list == null)
                return;
            for (int i = 0; i < list.Count; i++)
            {
                var it = list[i];
                TControl control = null;
                if (uIControllerBases.Count > i)
                {
                    control = uIControllerBases[i] as TControl;
                }
                else
                {
                    control = GetItem<TControl>();
                    int siblingIndex = startSiblingIndex + i;
                    control.gameObject.transform.SetSiblingIndex(siblingIndex);
                    uIControllerBases.Add(control);
                }
                control.PoolSetData(it);
                if (control is IUIPoolIndex poolIndex)
                {
                    poolIndex.SetIndex(i);
                }
                action?.Invoke(control);
            }
            if (list.Count < uIControllerBases.Count)
            {
                int count = uIControllerBases.Count;
                int min = list.Count;
                for (int i = min; i < count; i++)
                {
                    GameObject item = uIControllerBases[i].gameObject;
                    Release(item);
                }
            }
        }
        public void UpdateList<TData, TControl>(IList<TData> list, Action<TControl> action = null) where TControl : UIControllerBase, IUIPool<TData>, new()
        {
            Init();
            if (list == null)
                return;
            for (int i = 0; i < list.Count; i++)
            {
                var it = list[i];
                TControl control = GetItem<TControl>();
                int siblingIndex = startSiblingIndex + i;
                control.gameObject.transform.SetSiblingIndex(siblingIndex);
                control.PoolSetData(it);
                if (control is IUIPoolIndex poolIndex)
                {
                    poolIndex.SetIndex(i);
                }
                uIControllerBases.Add(control);
                action?.Invoke(control);
            }
        }
        public TControl GetItem<TControl>() where TControl : UIControllerBase, new()
        {
            if (prefab == null)
            {
                Debug.LogError("prefab is null");
                return null;
            }
            TControl item = null;
            GameObject ins = null;
            if (freePool.Count == 0)
            {
                ins = GameObject.Instantiate(prefab);
                ins.SetParent(gameObject.transform);
                ins.SetActive(true);
                ins.transform.localScale = Vector3.one;
                ins.transform.localPosition = Vector3.zero;
                freePool.Add(ins);
            }
            ins = freePool[0];
            freePool.RemoveAt(0);
            activtyPool.Add(ins);

            item = TryGetControl<TControl>(ins);
            item.Show();
            return item;
        }
        public TControl TryGetControl<TControl>(GameObject prefabIns) where TControl : UIControllerBase, new()
        {
            if (dic.ContainsKey(prefabIns))
                return dic[prefabIns] as TControl;
            TControl control = AddMissingController<TControl>(prefabIns);
            dic.Add(prefabIns, control);

            return control;
        }
        public void Release(GameObject item)
        {
            if (activtyPool.Contains(item))
                activtyPool.Remove(item);
            if (!freePool.Contains(item))
                freePool.Add(item);
            item.SetActive(false);
        }
        public void ReleaseAll()
        {
            foreach (GameObject it in activtyPool)
            {
                if (!freePool.Contains(it))
                    freePool.Add(it);
                it.SetActive(false);
            }
            activtyPool.Clear();
        }
        protected override void OnHide()
        {
            //ReleaseAll();
        }
        //public void RefreshPools()
        //{
        //}
        /// <summary>
        /// 遍历
        /// </summary>
        /// <param name="action"></param>
        public void Forech<T>(System.Action<T> action) where T : UIControllerBase
        {
            foreach (var it in uIControllerBases)
            {
                action?.Invoke(it as T);
            }
        }
        public T GetItemByIndex<T>(int index) where T : UIControllerBase
        {
            if (uIControllerBases.Count <= index)
                return null;
            return uIControllerBases[index] as T;
        }
    }
    public interface IUIPool<TData>
    {
        void PoolSetData(TData data);
    }


    public interface IUIPoolIndex
    {
        void SetIndex(int index);
    }
}