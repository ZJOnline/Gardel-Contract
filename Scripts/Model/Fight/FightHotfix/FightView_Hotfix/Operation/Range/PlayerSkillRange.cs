using Assets.Scripts.Model.GameScripts.Core.Utils;
using ETModel;
using FightLogic_Hotfix.Scripts.Skill;
using UnityEngine;

public class PlayerSkillRange
{
    private readonly Color AVAIABLE_COLOR = Color.white;
    private readonly Color UNAVAIABLE_COLOR = new Color(1, 0, 0, 1f);

    private GameObject _playerSkillRange;
    private Transform _playerSkillRangeTrans;
    private SpriteRenderer[] _playerSkillRangeSp;

    public PlayerSkillRange()
    {
        _playerSkillRange = RangeShowUtil.GetRange(RangeName.PlayerSkillRange, null);
        _playerSkillRangeTrans = _playerSkillRange.transform;
       
        _playerSkillRangeSp = _playerSkillRange.GetComponentsInChildren<SpriteRenderer>();
        foreach (var sp in _playerSkillRangeSp)
        {
            sp.sortingOrder = DepthConst.BattleGround + 2;
            sp.color = AVAIABLE_COLOR;
        }
    }

    public void Dispose()
    {
        if (_playerSkillRange != null)
        {
            RangeShowUtil.ReleaseRange(RangeName.PlayerSkillRange, _playerSkillRange);
            _playerSkillRange = null;
            _playerSkillRangeTrans = null;
            _playerSkillRangeSp = null;
        }
    }

    public void Show(int skillId)
    {
        SkillInfo skillInfo = PetConfigUtil.GetPetSkillInfo(skillId);
        float scale = skillInfo.skillRange / 2;
        _playerSkillRange.SetActive(true);
        _playerSkillRangeTrans.localScale = new Vector3(scale, scale);
    }

    public void Hide()
    {
        _playerSkillRange.SetActive(false);
    }

    public void Move(Vector3 pos, bool isAvaiable)
    {
        if (_playerSkillRangeTrans != null)
        {
            _playerSkillRangeTrans.position = pos;
            var logicPos = pos.ViewPosToLogicPos();
            foreach (var sp in _playerSkillRangeSp)
            {
                sp.color = isAvaiable ? AVAIABLE_COLOR : UNAVAIABLE_COLOR;
            }
        }
    }
}
