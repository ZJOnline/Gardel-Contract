using UnityEngine;
using System.Collections.Generic;
using System;
using System.Text;
using System.Linq;

namespace GPCommon
{
    public class GameObjectPool : MonoBehaviour
    {
        #region Create Interfaces

        public static GameObjectPool CreateSetActivePool(string displayName, Transform trans = null,
            bool createGo = true)
        {
            var pool = CreateRaw(displayName, trans, createGo);
            pool.CacheProcessor = new SetActiveProcessor();

            return pool;
        }

        public static GameObjectPool CreateSetScalePool(string displayName, Transform trans = null,
            bool createGo = true)
        {
            var pool = CreateRaw(displayName, trans, createGo);
            pool.CacheProcessor = new SetScaleProcessor();

            return pool;
        }

        public static GameObjectPool CreateRaw(string displayName, Transform trans = null, bool createGo = true)
        {
            GameObjectPool pool = null;

            if (createGo)
            {
                var go = new GameObject($"[{displayName}]");
                go.transform.SetParent(trans, false);

                // DontDestroyOnLoad only work for root GameObjects or components on root GameObjects.
                if (Application.isPlaying && go.transform.parent == null)
                    DontDestroyOnLoad(go);

                pool = go.AddComponent<GameObjectPool>();
                pool.DisplayName = displayName;
            }
            else
            {
                if (trans != null)
                {
                    pool = trans.gameObject.AddComponent<GameObjectPool>();
                    pool.DisplayName = displayName;
                }
                else
                {
                    Debug.LogError($"Create GameObjectPool parent not found! {displayName}");
                }
            }

            return pool;
        }

        #endregion

        private static readonly string OnPopMessage = "OnPopFromPool";

        public ICacheProcessor CacheProcessor;
        public string DisplayName;

        private readonly GameObjectPoolCacheCore _core = new GameObjectPoolCacheCore();

        private int _maxCacheCount = -1;
        private int _minCacheCount = -1;

        public void StartCacheCountControl(int minCacheCount, int maxCacheCount)
        {
            _minCacheCount = minCacheCount;
            _maxCacheCount = maxCacheCount;

            CheckCacheCount();
        }

        public void StopCacheCountControl()
        {
            _minCacheCount = -1;
            _maxCacheCount = -1;
        }

        public void Prepare(GameObject prefab, Transform parent, int count, Action<GameObject> onInstantiate = null)
        {
            Constrain(prefab, parent, count, onInstantiate);
            Constrain(prefab, parent, 0);
        }

        public void Constrain(GameObject prefab, Transform parent, int count, Action<GameObject> onInstantiate = null)
        {
            if (parent == null)
                throw new Exception(nameof(parent) + "should not be null in GameObject::Constrain");

            if (parent == transform)
                throw new Exception(nameof(parent) + " transform should not be pool itself!");

            var curCount = parent.childCount;

            while (curCount != count)
            {
                if (curCount > count)
                {
                    Release(parent);
                    curCount--;
                }
                else
                {
                    Get(prefab, parent, onInstantiate);
                    curCount++;
                }
            }
        }

        public List<GameObject> ConstrainAndGetList(GameObject prefab, Transform parent, int count)
        {
            Constrain(prefab, parent, count);

            var list = new List<GameObject>();
            for (var i = 0; i < parent.childCount; i++)
            {
                list.Add(parent.GetChild(i).gameObject);
            }

            return list;
        }

        public List<T> ConstrainAndGetList<T>(GameObject prefab, Transform parent, int count,
            Action<T, int> update = null) where T : Component
        {
            Constrain(prefab, parent, count);

            var list = new List<T>();

            for (var i = 0; i < parent.childCount; i++)
            {
                var item = parent.GetChild(i).gameObject.GetComponent<T>();

                update?.Invoke(item, i);

                list.Add(item);
            }

            return list;
        }

        public void Get<T>(GameObject prefab, Transform parent, int count, Action<T, int> update = null,
            Action<GameObject> onInstantiate = null) where T : Component
        {
            for (var i = 0; i < count; i++)
            {
                var go = Get(prefab, parent, onInstantiate);

                if (update == null) continue;

                var item = go.GetComponent<T>();
                update(item, i);
            }
        }

        public GameObject Get(GameObject prefab, Transform parent, Action<GameObject> onInstantiate = null)
        {
            GameObject instance = null;
            if (prefab == null)
            {
                Debug.LogError("GameObjectPool Get prefab == null");
                return null;
            }

            instance = _core.Get(prefab);
            if (instance != null) // If cache exist
            {
                instance.transform.SetParent(parent, false);
                CacheProcessor.OnPop(instance);
                instance.SendMessage(OnPopMessage, SendMessageOptions.DontRequireReceiver);
                return instance;
            }

            // If cache does not exist, create one
            var localScale = prefab.transform.localScale; // Keep prefab localScale

#if UNITY_EDITOR
            if (prefab.GetComponent<GameObjectPoolItem>() != null)
                throw new Exception(
                    $"GameObjectPool::{prefab} prefab.GetComponent<GameObjectPoolItem>() != null\n" +
                    "把实例当做prefab用了。有可能是从资源池GetAsset<GameObject>的时候，生成的资源池自带对象池实例。");
#endif

            instance = UnityUtils.InstantiateEnsureAwake(prefab, parent,
                (go) => { _core.CreatePoolRecord(go, prefab, this); });

            instance.transform.localScale = localScale;

            onInstantiate?.Invoke(instance);

            return instance;
        }

        public void ReleaseForPrefab(GameObject instance, GameObject prefab)
        {
            _core.CreatePoolRecord(instance, prefab, this);

            Release(instance);
        }

        public void Release(Transform parentTrans)
        {
            var targetTrans = parentTrans.GetChild(0);
            Release(targetTrans.gameObject);
        }

        public void ReleaseAllChildren(Transform parentTrans, GameObject prefab, Func<GameObject, bool> check = null)
        {
            var pending = new List<GameObject>();

            var count = parentTrans.childCount;
            for (var i = 0; i < count; i++)
            {
                var go = parentTrans.GetChild(i).gameObject;
                if (check != null && !check(go))
                    continue;

                pending.Add(go);
            }

            pending.ForEach(x => ReleaseForPrefab(x, prefab));
        }

        private HashSet<GameObject> m_willReleaseGo = new HashSet<GameObject>();

        public bool Release(GameObject instance)
        {
            if (instance == null)
                return false; // just ignore

            m_willReleaseGo.Add(instance);

            return true;
        }

        private void LateUpdate()
        {
            if (m_willReleaseGo.Count > 0)
            {
                foreach (var go in m_willReleaseGo)
                {
                    if (go != null)
                    {
                        if (!_core.Release(go)) continue;

                        go.transform.SetParent(transform, false);
                        CacheProcessor.OnCached(go, this);
                    }
                }

                m_willReleaseGo.Clear();
                CheckCacheCount();
            }
        }

        public void ClearAll()
        {
            _core.ClearAll();
        }

        public void ClearOnePrefab(GameObject prefab)
        {
            _core.ClearOnePrefab(prefab);
        }

        internal void OnItemDestroy(GameObject instance)
        {
            _core.OnItemDestroy(instance);
        }

        internal void OnItemAwake(GameObject instance, GameObjectPoolItem com)
        {
            _core.OnItemAwake(instance, com);
        }

        void OnDestroy()
        {
            ClearAll();
        }

        public override string ToString()
        {
            return _core.ReportDetailCacheInfo();
        }

        private void CheckCacheCount()
        {
            if (_maxCacheCount < 0 || _minCacheCount < 0)
                return;

            if (_core.CacheCountCanDestroy >= _maxCacheCount)
            {
                Debug.Log(
                    $"{DisplayName} start clear cache min:{_minCacheCount} max:{_maxCacheCount} cur:{_core.CacheCountCanDestroy}");

                _core.DestroyCacheByTime(_core.CacheCountCanDestroy - _minCacheCount);
            }
        }

        [ContextMenu("ReportAllInfo")]
        public void ReportAllInfo()
        {
            Debug.Log(_core.ReportAllInfo());
        }

        [ContextMenu("TestClearCache")]
        public void TestClearCache()
        {
            _core.DestroyCacheByTime(1);
        }

        //#if UNITY_EDITOR
        //        void Update()
        //        {
        //            gameObject.name = $"[{DisplayName}, {_core.ReportSummary()}]";
        //        }
        //#endif
    }
}