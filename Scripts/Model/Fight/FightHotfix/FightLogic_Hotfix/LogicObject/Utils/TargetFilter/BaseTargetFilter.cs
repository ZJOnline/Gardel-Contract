using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject.Utils.TargetFilter
{
    public abstract class BaseTargetFilter
    {
        protected abstract bool IsInRange(LogicLiveObject liveObject, object[] datas);

        private List<LogicLiveObject> _list = new List<LogicLiveObject>();
        public List<LogicLiveObject> Filt(DictList<long, LogicLiveObject> dic, long selfGid, CampEnum selfCamp, TARGET_CAMP_TYPE campMask, bool ignorBasement, params object[] datas)
        {
            _list.Clear();
            if (campMask == TARGET_CAMP_TYPE.Self)
            {
                var selfLiveObject = dic.GetValueByKey(selfGid);
                if (selfLiveObject != null)
                {
                    _list.Add(selfLiveObject);
                }
            }
            else
            {
                LogicLiveObject liveObject;
                for (int i = 0, count = dic.Count; i < count; i++)
                {
                    liveObject = dic.GetValueByIndex(i);
                    if ((liveObject.IsSelectable || liveObject.Gid == selfGid)
                        && (!ignorBasement || liveObject.LogicObjectType != LogicObjectType.Basement)
                        && LogicObjectUtil.IsTargetCamp(campMask, selfGid, selfCamp, liveObject.Gid, liveObject.Camp)
                        && IsInRange(liveObject, datas)
                        )
                    {
                        _list.Add(liveObject);
                    }

                }
            }
            return _list;
        }
    }
}
