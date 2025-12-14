using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;

#if !FightLogic
using UnityEngine;
#endif

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public class LogicUIModel : LogicLiveObject
    {
        private LogicUIModelData _uiModelData;
        private bool _isInitSkill;
        public LogicUIModel(LogicObjectType objectType) : base(objectType)
        {
            _skillCtrl = new LogicCtrl.Skill.LogicSkillCtrl(this);
        }

        internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            _uiModelData = logicData as LogicUIModelData;
            _isInitSkill = false;
            base.OnSetData(battleLogic, logicData);
        }

#if !FightLogic
        public void UseRandomSkill()
        {
            InitSkillCtrl();
            var list = GetActiveSkillList();
            var index = Random.Range(0, list.Count);
            var skillId = list[index];
            _skillCtrl?.UseSkill(skillId);
        }
#endif

        private void InitSkillCtrl()
        {
            if (!_isInitSkill)
            {
                _isInitSkill = true;
                //_skillCtrl.InitSkillCtrl(PetConfigUtil.GetPetSkillList(PetId, 200));
            }
        }

        public int PetId { get; private set; }
        public LogicUIModelData UIModelData => _uiModelData;
        public override bool IsSelectable => false;
    }
}
