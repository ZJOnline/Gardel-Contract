using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using GameCore.Utils;
using UnityEngine;

public partial class UnitBase
{
    #region SkillRange
    private SKILL_SEEK_RANGE_TYPE _rangeType;
    private Transform _skillRangeTrans;
    public void Editor_ShowSkillRange(SkillInfo skillInfo)
    {
        CreateSkillRange(skillInfo);
        _rangeType = skillInfo.skillRangeType;
        switch (_rangeType)
        {
            case SKILL_SEEK_RANGE_TYPE.AroundCircle:
                _skillRangeTrans.localScale = new Vector3((float)skillInfo.GetRealSkillRange(), (float)skillInfo.GetRealSkillRange() / FightMapSetting.XZ_RATIO);
                break;
            case SKILL_SEEK_RANGE_TYPE.AroundRectangle:
                _skillRangeTrans.localScale = new Vector3((float)skillInfo.GetRealSkillRange(), skillInfo.skillRangeZ / FightMapSetting.XZ_RATIO);
                break;
        }
    }

    public void Editor_DestroySkillRange()
    {
        if (_skillRangeTrans != null)
        {
            Object.DestroyImmediate(_skillRangeTrans.gameObject);
            _skillRangeTrans = null;
        }
    }

    private void CreateSkillRange(SkillInfo skillInfo)
    {
        if(skillInfo.skillRangeType != _rangeType && _skillRangeTrans != null)
        {
            Editor_DestroySkillRange();
        }
        if (_skillRangeTrans == null || _skillRangeTrans.Equals(null))
        {
            SpriteRenderer skillRangeRender;
            if (skillInfo.skillRangeType == SKILL_SEEK_RANGE_TYPE.AroundRectangle)
            {
                skillRangeRender = VisualUtil.CreateSquare();
            }
            else
            {
                skillRangeRender = VisualUtil.CreateRing();
            }
            _skillRangeTrans = skillRangeRender.transform;
            GameObjectUtil.AttachChild(GameObject, skillRangeRender.gameObject);
            skillRangeRender.sortingOrder = DepthConst.AREA_RANGE_VISUAL;
        }
    }
    #endregion
}
