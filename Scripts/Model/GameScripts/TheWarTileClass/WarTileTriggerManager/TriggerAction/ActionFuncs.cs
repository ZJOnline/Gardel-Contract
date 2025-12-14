using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace WarTileTriggers
{
    public static class ActionFuncs
    {
        public static IEnumerator SetSprite(WarTile targetTile, int spriteIndex)
        {
            targetTile.SpriteIndex = spriteIndex;
            targetTile.Refresh();

            yield break;
        }

        public static IEnumerator CreateEffect(WarTileTrigger trigger, GameObject effectSource, bool delayRemove, float delayRemoveTime, Vector3 scale, Vector3 localOffset)
        {
            if (TheWarMapController.Instance == null) yield break;

            var effectGo = TheWarMapController.Instance.EffectManager.GetEffect(effectSource);
            if (effectGo != null)
            {
                var tileMap = trigger.HostManager.HostWarTile.HostTile;
                effectGo.transform.position = tileMap.CellToWorld(trigger.HostManager.HostWarTile.CurrentPos);
                effectGo.transform.localScale = scale;
                effectGo.transform.localPosition += localOffset;
                trigger.RuntimeEffects.Add(effectGo);
            }

            if (delayRemove)
            {
                yield return new WaitForSeconds(delayRemoveTime);
                TheWarMapController.Instance.EffectManager.ReleaseEffect(effectGo);
                trigger.RuntimeEffects.Remove(effectGo);

            }
        }
    }
}
