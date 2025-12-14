using Assets.Scripts.Model.GameScripts.Core.Utils;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using UnityEngine;

public class PetRange
{
    private UnitUIModel _dragModel;
    private PetRangeSprite _petRange;
    private PetRangeSprite _petSkillRange;
    public int BornSkillId { get; private set; }
    public int BornSkillLvl { get; private set; }

    public PetRange()
    {
        _petRange = new PetRangeSprite();
        _petSkillRange = new PetRangeSprite();
        _petRange.Create(RangeName.PetRange);
    }

    public void Dispose()
    {
        Hide();
        _petRange.Destroy();
        _petRange = null;
        _petSkillRange.Destroy();
        _petSkillRange = null;
    }

    public void Show(LogicPetData petData)
    {
        CreateModel(petData.spineCfgId, petData.camp);
        _petRange.SetActive(true);
        SkillInfo onBattleSkillInfo = GetOnBattleSkillInfo(petData);
        if(onBattleSkillInfo != null)
        {
            if(onBattleSkillInfo.skillRangeType == SKILL_SEEK_RANGE_TYPE.AroundCircle)
            {
                _petSkillRange.Create(RangeName.PetSkillRangeCircle);
                _petSkillRange.SetLocalScale(new Vector3(onBattleSkillInfo.skillRange, onBattleSkillInfo.skillRange / FightMapSetting.XZ_RATIO));
            }
            else
            {
                _petSkillRange.Create(RangeName.PetSkillRangeSquare);
                _petSkillRange.SetLocalScale(new Vector3(onBattleSkillInfo.skillRange, onBattleSkillInfo.skillRangeZ / FightMapSetting.XZ_RATIO));
            }
        }
    }

    public void Hide()
    {
        DestroyModel();
        _petRange.SetActive(false);
        _petSkillRange.Destroy();
    }

    public void Move(Vector3 pos, bool isAvaiable)
    {
        MovePetRange(pos, isAvaiable);
        MoveModel(pos);
    }

    private void CreateModel(int spineId, CampEnum camp)
    {
        LogicUIModelData uiModelData = new LogicUIModelData();
        uiModelData.spineCfgId = spineId;
        uiModelData.useSceneScale = true;
        uiModelData.camp = camp;
        _dragModel = NonBattleObjectManager.Instance.CreateUnit(uiModelData) as UnitUIModel;
        _dragModel.SetAlpha(0.5f);
    }

    private void DestroyModel()
    {
        if (_dragModel != null)
        {
            _dragModel.LogicLiveObject?.OnDispose();
            _dragModel.Dispose();
            _dragModel = null;
        }
    }


    private void MovePetRange(Vector3 pos, bool isAvaiable)
    {
        _petRange.Move(pos, isAvaiable);
        _petSkillRange.Move(pos, isAvaiable);
    }

    private void MoveModel(Vector3 pos)
    {
        if (_dragModel != null)
        {
            _dragModel.Transform.position = pos;
        }
    }

    private SkillInfo GetOnBattleSkillInfo(LogicPetData petData)
    {
        BornSkillId = 0;
        BornSkillLvl = 0;
        foreach (var skillData in petData.skillList)
        {
            PetSkillConfig skillConfig = PetConfigUtil.GetSkillConfig(skillData.skillId);
            if(skillConfig.kind == (int)SkillKindEnum.Born)
            {
                BornSkillId = skillData.skillId;
                BornSkillLvl = skillData.skillLevel;
                break;
            }
        }
        if(BornSkillId > 0)
        {
            return PetConfigUtil.GetPetSkillInfo(BornSkillId);
        }
        return null;
    }


    class PetRangeSprite
    {
        private readonly Color AVAIABLE_COLOR = Color.white;
        private readonly Color UNAVAIABLE_COLOR = new Color(1, 0, 0, 1f);

        private string _name;
        private GameObject _petRange;
        private Transform _petRangeTrans;
        private SpriteRenderer _petRangeSp;

        public void Create(string name)
        {
            Destroy();
            _name = name;
            _petRange = RangeShowUtil.GetRange(_name, null);
            _petRangeTrans = _petRange.transform;
            _petRangeTrans.localScale = Vector3.one;
            _petRangeSp = _petRange.GetComponent<SpriteRenderer>();
            _petRangeSp.sortingOrder = DepthConst.BattleGround + 2;
            _petRangeSp.color = AVAIABLE_COLOR;
        }

        public void Destroy()
        {
            if (_petRange != null)
            {
                RangeShowUtil.ReleaseRange(_name, _petRange);
                _petRange = null;
                _petRangeTrans = null;
                _petRangeSp = null;
            }
        }

        public void SetActive(bool isActive)
        {
            _petRange?.SetActive(isActive);
        }

        public void SetLocalScale(Vector3 localScale)
        {
            if (_petRangeTrans != null)
                _petRangeTrans.localScale = localScale;
        }

        public void Move(Vector3 pos, bool isAvaiable)
        {
            if (_petRangeTrans != null)
            {
                _petRangeTrans.position = pos;
                var logicPos = pos.ViewPosToLogicPos();
                _petRangeSp.color = isAvaiable ? AVAIABLE_COLOR : UNAVAIABLE_COLOR;
            }
        }
    }
}
