using ETModel;
using GPCommon;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Model.GameScripts.Core.Utils
{
    public static class RangeName
    {
        public const string Shadow = "Shadow";
        public const string PetRange = "PetRange";
        public const string PlayerSkillRange = "PlayerSkillRange";
        public const string PetSkillRangeCircle = "PetSkillRangeCircle";
        public const string PetSkillRangeSquare = "PetSkillRangeSquare";
    }
    public static class RangeShowUtil
    {
        private static Dictionary<string, GameObjectPool> _poolDic = new Dictionary<string, GameObjectPool>();
        private static Dictionary<string, GameObject> _templateDic = new Dictionary<string, GameObject>();

        public static GameObject GetRange(string name, Transform parent)
        {
            return Get(name, parent);
        }

        public static void ReleaseRange(string name, GameObject petSkillRange)
        {
            Release(name, petSkillRange);
        }


        private static GameObject Get(string name, Transform parent)
        {
            if (!_poolDic.TryGetValue(name, out GameObjectPool pool))
            {
                pool = GameObjectPool.CreateSetActivePool(name);
                _poolDic.Add(name, pool);
            }
            if (!_templateDic.TryGetValue(name, out GameObject template))
            {
                template = ResourcesHelper.LoadSingleAsset(name, AssetType.Misc) as GameObject;
                _templateDic.Add(name, template);
            }
            return pool.Get(template, parent);
        }

        private static void Release(string name, GameObject go)
        {
            if (go != null)
            {
                _poolDic[name].Release(go);
            }
        }



    }
}
