using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPCommon
{
    public class GameObjectPoolItem : MonoBehaviour
    {
        public GameObjectPool Pool;
        public GameObject Prefab;
        public float CacheTimestamp;
        public HashSet<GameObject> PoolSet;

        [Header("GameObjectPool auto clear cache whitelist")]
        public bool CanDestroy = true;

        [Header("Don't set")]
        public bool HasAwake;

        [Header("Don't set")]
        public bool HasSet;

        private bool _isInPool;

        public bool IsInPool
        {
            get { return _isInPool; }
            set
            {
                _isInPool = value;

                if (_isInPool && !PoolSet.Contains(gameObject))
                {
                    PoolSet.Add(gameObject);
                }
                else if (!_isInPool && PoolSet.Contains(gameObject))
                {
                    PoolSet.Remove(gameObject);
                }
            }
        }

        public void Set(GameObjectPool pool, GameObject prefab, HashSet<GameObject> poolSet)
        {
            HasSet = true;

            Pool = pool;
            Prefab = prefab;
            PoolSet = poolSet;

            if (HasAwake)
            {
                pool.OnItemAwake(gameObject, this);
            }
        }

        void Awake()
        {
            HasAwake = true;

            if (HasSet)
            {
                Pool.OnItemAwake(gameObject, this);
            }
        }

        void OnDestroy()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
                return;
#endif

            if (Pool != null)
                Pool.OnItemDestroy(gameObject);
        }
    }
}