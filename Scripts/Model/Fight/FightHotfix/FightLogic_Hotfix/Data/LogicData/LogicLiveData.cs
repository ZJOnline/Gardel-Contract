using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData
{
    public class LogicLiveData : LogicDataBase
    {
        /// <summary>
        /// 形象配置Id
        /// </summary>
        public int spineCfgId;
        /// <summary>
        /// 初始位置
        /// </summary>
        public FixVector3 pos;
        /// <summary>
        /// 初始朝向
        /// </summary>
        public FaceDir initDir;
        /// <summary>
        /// 范围半径
        /// </summary>
        public Fix64 rangeRadias;
        /// <summary>
        /// 受击点高度
        /// </summary>
        public Fix64 hitPos;
        /// <summary>
        /// 属性
        /// </summary>
        public Dictionary<AttributeEnum, Fix64> property;
        /// <summary>
        /// 初始当前血量
        /// </summary>
        public Fix64 curHp;
        /// <summary>
        /// 死亡配置Id
        /// </summary>
        public int deathId;
        /// <summary>
        /// 出生配置
        /// </summary>
        public int bornId;
        /// <summary>
        /// 技能列表
        /// </summary>
        public List<PetSkillData> skillList;
        public override LogicObjectType type => LogicObjectType.UnKnown;
    }
}
