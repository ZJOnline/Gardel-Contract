using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace GPCommon
{
    /// <summary>
    /// Data structure to keep GameObjectPool record
    /// </summary>
    public class GameObjectPoolCacheCore
    {
        public int CacheCount = 0;
        public int CacheCountCanDestroy = 0;

        // all cached instances
        private readonly HashSet<GameObject> _poolSet = new HashSet<GameObject>();

        // instance -> item
        private readonly Dictionary<GameObject, GameObjectPoolItem> _allItems =
            new Dictionary<GameObject, GameObjectPoolItem>();

        public void CreatePoolRecord(GameObject instance, GameObject prefab, GameObjectPool pool)
        {
            if (_allItems.ContainsKey(instance)) return;

            if (instance.GetComponent<GameObjectPoolItem>() == null)
                instance.AddComponent<GameObjectPoolItem>().Set(pool, prefab, _poolSet);
        }

        public void OnItemAwake(GameObject instance, GameObjectPoolItem com)
        {
            if (_allItems.ContainsKey(instance)) return;
            _allItems.Add(instance, com);
        }

        public void OnItemDestroy(GameObject instance)
        {
            if (!_allItems.ContainsKey(instance))
                return;

            var item = _allItems[instance];

            if (item.IsInPool)
            {
                item.IsInPool = false;

                CacheCount--;

                if (item.CanDestroy)
                    CacheCountCanDestroy--;
            }

            _allItems.Remove(instance);
        }

        public GameObject Get(GameObject prefab)
        {
            foreach (var instance in _poolSet)
            {
                var item = _allItems[instance];

                if (item.IsInPool && item.Prefab == prefab)
                {
                    item.IsInPool = false;

                    CacheCount--;

                    if (item.CanDestroy)
                        CacheCountCanDestroy--;

                    return instance;
                }
            }

            return null;
        }

        public bool Release(GameObject instance)
        {
            if (!_allItems.ContainsKey(instance))
            {
#if UNITY_EDITOR
                var com = instance.GetComponent<GameObjectPoolItem>();
                if (com != null && !com.HasAwake) // If prefab is not active will cause this problem.
                {
                    Debug.LogWarning(
                        $"GameObjectPool:Release failed! instance {instance} awake function was not invoked, destroyed!");
                }
                else
                {
                    Debug.LogWarning(
                        $"GameObjectPool:Release failed! instance {instance} was not created from pool, destroyed!");
                }
#endif
                instance.DetachAndDestroy();

                return false;
            }

            if (_allItems[instance] == null)
            {
                Debug.LogWarning("GameObjectPool:Release failed! com == null, destroyed!");

                _allItems.Remove(instance);

                instance.DetachAndDestroy();

                return false;
            }

            var item = _allItems[instance];
            if (item.IsInPool)
            {
                Debug.LogWarning("GameObjectPool:Release failed! item.IsInPool, ignored!");
                return false;
            }

            // Find prefab
            var prefab = item.Prefab;
            if (prefab == null)
            {
                Debug.LogWarning("GameObjectPool:Release failed! prefab == null, destroyed!");

                instance.DetachAndDestroy();
                return false;
            }

            item.CacheTimestamp = Time.time;
            item.IsInPool = true;
            CacheCount++;

            if (item.CanDestroy)
                CacheCountCanDestroy++;

            return true;
        }

        public void ClearAll()
        {
            _allItems.Where(x => x.Value.IsInPool).ToList().ForEach(x => { x.Key.DetachAndDestroy(); });
        }

        public void ClearOnePrefab(GameObject prefab)
        {
            _allItems.Where(x => x.Value.IsInPool && x.Value.Prefab == prefab).ToList()
                .ForEach(x => { x.Key.DetachAndDestroy(); });
        }

        public void DestroyCacheByTime(int count)
        {
            var items = _allItems.Values.Where(x => x.IsInPool && x.CanDestroy).ToList();

            // Descending order by last cache time (eg.[0.5 0.4 0.3 0.2 0.1 ...])
            items.Sort((x, y) => y.CacheTimestamp.CompareTo(x.CacheTimestamp));
            var pending = items.TakeLast(count, false);

            Debug.Log("DestroyCacheByTime: " + pending.ToDebuggingStr());

            // Execute destroy
            pending.ForEach(x =>
            {
                OnItemDestroy(x.gameObject);
                x.gameObject.DetachAndDestroy();
            });
        }

        public string ReportDetailCacheInfo()
        {
            var sb = new StringBuilder();

            foreach (var instance in _poolSet)
            {
                var item = _allItems[instance];
                sb.AppendLine($"instance:{instance} prefab:{item.Prefab} canDestroy:{item.CanDestroy}\n");
            }

            sb.AppendLine("");

            sb.AppendLine(ReportSummary());

            return sb.ToString();
        }

        public string ReportAllInfo()
        {
            var sb = new StringBuilder();

            foreach (var item in _allItems)
            {
                sb.AppendLine($"instance:{item.Key} prefab:{item.Value.Prefab} isInPool:{item.Value.IsInPool} \n");
            }

            return sb.ToString();
        }

        public string ReportSummary()
        {
            return $"{_allItems.Count} / {CacheCount} / {CacheCountCanDestroy}";
        }
    }
}