using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Data.LogicData
{
    public enum BulletType
    {
        Normal,
        Around,
    }
    public class LogicBulletData : LogicDataBase
    {
        public BulletType bulletType;
        public int skillId;
        public int skillLv;
        public SkillInfo skillInfo;
        public LogicLiveObject caster;
        public BulletInfo bulletInfo;
        //子弹追踪目标
        public LogicLiveObject target;
        //环绕子弹命中效果
        public List<SkillEffectBase> skillEffectListForAround;
        //环绕子弹命中特效Id
        public int hitEffectIdForAround;
        //子弹反弹计数
        public int bounceCounter;

        public override LogicObjectType type => LogicObjectType.Bullet;
    }


}
