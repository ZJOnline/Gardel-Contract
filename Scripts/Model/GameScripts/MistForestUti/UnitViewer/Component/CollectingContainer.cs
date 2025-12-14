using ETModel;
using GameCore.Utils;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class CollectingContainer : MonoBehaviour
    {
        public string EffectName;
        public GameObject[] PosArray;
        private List<GameObject> _effectList = new List<GameObject>();

        public void Dispose()
        {
            foreach (var effect in _effectList)
            {
                MistBattleEnvironment.Instance?.ReleaseEffect(effect);
            }
            _effectList.Clear();
        }

        public void SetNum(int num)
        {
            num = Mathf.Min(num, PosArray.Length);
            int count = _effectList.Count;
            if (count == num)
            {
                return;
            }
            else if (count < num)
            {
                for (var i = count; i < num; i++)
                {
                    var go = MistBattleEnvironment.MistEffectGetter(EffectName);
                    GameObjectUtil.AttachChild(PosArray[i], go);
                    _effectList.Add(go);
                }
            }
            else
            {
                for (var i = count - 1; i >= num; i--)
                {
                    MistBattleEnvironment.EffectReleaser(_effectList[i]);
                    _effectList.RemoveAt(i);
                }
            }
        }
    }
}