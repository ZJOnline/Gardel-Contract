using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace WarTileTriggers
{
    [Serializable]
    public class TriggerAction
    {
        public float Delay;
        public ActionType Type;

        #region SetSprite
        public int SpriteIndex;
        #endregion
        #region CreateEffect
        public GameObject EffectGo;
        public bool DelayRemove;
        public float DelayRemoveTime;
        public Vector3 Scale = Vector3.one;
        public Vector3 LocalOffset = Vector3.zero;
        #endregion

        public IEnumerator StartAction(WarTileTrigger trigger)
        {
            yield return new WaitForSeconds(Delay);
            var itor = InvokeAction(trigger);
            if (itor != null)
            {
                while (itor.MoveNext()) yield return itor.Current;
            }
        }

        private IEnumerator InvokeAction(WarTileTrigger trigger)
        {
            switch (Type)
            {
                case ActionType.SetSprite: return ActionFuncs.SetSprite(trigger.HostManager.HostWarTile, SpriteIndex);
                case ActionType.CreateEffect: return ActionFuncs.CreateEffect(trigger, EffectGo, DelayRemove, DelayRemoveTime, Scale, LocalOffset);
                default: return null;
            }
        }

        public enum ActionType
        {
            [EnumLabel("修改图片")]
            SetSprite,
            [EnumLabel("创建特效")]
            CreateEffect
        }
    }
}
