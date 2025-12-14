using ETHotfix;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillBtnGroupController : UIControllerBase
{
    [UIFieldInit("PrepareWarSkillItem")]
    public List<PrepareWarSkillItem> prepareWarSkillItems;

    private TeamTypeEnum CurTypeEnum;
    private BattleSubTypeEnum CurBattleType;
    private bool CursetPerfect = false;
    private bool m_interactable = true;
    public bool Interactable
    {
        get { return m_interactable; }
        set
        {
            if (m_interactable == value) return;

            m_interactable = value;
            foreach (var item in prepareWarSkillItems)
            {
                item.Interactable = m_interactable;
            }
        }
    }

    private bool isChange = false;
    protected override void OnAwake()
    {
        foreach (var item in prepareWarSkillItems)
        {
            item.ClickAction = SkillClickAction;
        }
    }
    protected override void OnShow()
    {
        GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate += PrepareWarManager_OnPrepareWarUpdate;
        GameDocument.Instance.PrepareWarManager.OnPrepareSelectWarUpdate += PrepareWarManager_OnPrepareSelectWarUpdate;
    }

    private void PrepareWarManager_OnPrepareWarUpdate(ETHotfix.Proto.TeamTypeEnum typeEnum)
    {
        if (isChange)
        {
            if (CurTypeEnum == typeEnum)
                SetData(typeEnum, CurBattleType, CursetPerfect);
        }

    }
    private void PrepareWarManager_OnPrepareSelectWarUpdate()
    {
        if (isChange)
            SetData(CurTypeEnum, CurBattleType, CursetPerfect);
    }
    public void SetData(TeamTypeEnum typeEnum, BattleSubTypeEnum battleSubTypeEnum, bool setPerfect = false)
    {
        isChange = true;
        CurTypeEnum = typeEnum;
        CurBattleType = battleSubTypeEnum;
        CursetPerfect = setPerfect;
        List<TeamNumEnum> teamNums = GameDocument.Instance.PrepareWarManager.GetTeamNumbersByTeamType(typeEnum);
        switch (typeEnum)
        {
            case TeamTypeEnum.TteCommon:
                if (GameDocument.Instance.PrepareWarManager.TeamInfos != null)
                {
                    var select = GameDocument.Instance.PrepareWarManager.Selection;
                    List<string> names = new List<string>();
                    prepareWarSkillItems[0].setSkill(GameDocument.Instance.PrepareWarManager.TeamInfos[select].LinkSkillId1, prepareWarSkillItems, false, true, CursetPerfect);
                    prepareWarSkillItems[1].setSkill(GameDocument.Instance.PrepareWarManager.TeamInfos[select].LinkSkillId2, prepareWarSkillItems, false, true, CursetPerfect);
                }
                break;
            case TeamTypeEnum.TteMine:
                {
                    if (GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos != null)
                    {
                        var select = GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex;
                        prepareWarSkillItems[0].setSkill(GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[select].LinkSkillId1, prepareWarSkillItems, false, true, CursetPerfect);
                        prepareWarSkillItems[1].setSkill(GameDocument.Instance.PrepareWarManager.MiningAreaTeamInfos[select].LinkSkillId2, prepareWarSkillItems, false, true, CursetPerfect);
                    }

                }
                break;
            case TeamTypeEnum.TteFriendHelp:
                break;
            case TeamTypeEnum.TteArena:
                break;
            case TeamTypeEnum.TteTheWar:
                for (int i = 0; i < prepareWarSkillItems.Count; i++)
                {
                    prepareWarSkillItems[i].setSkill(GameDocument.Instance.TheWarManager.Environment.TeamManager.CurrentUse.GetOnlySkillIdBySlotId(i), prepareWarSkillItems, false, true, CursetPerfect);
                }
                break;
            case TeamTypeEnum.TteEpisode:
                {
                    for (int i = 0; i < prepareWarSkillItems.Count; i++)
                    {
                        if (i < GameDocument.Instance.MainLineEpisodeManager.Defaultskill.Count)
                        {
                            prepareWarSkillItems[i].setSkill(GameDocument.Instance.MainLineEpisodeManager.Defaultskill[i][0], prepareWarSkillItems, false, true, CursetPerfect, GameDocument.Instance.MainLineEpisodeManager.Defaultskill[i][1]);
                        }
                        else
                        {
                            prepareWarSkillItems[i].setSkill(0, prepareWarSkillItems, false, true, CursetPerfect);
                        }
                    }
                }
                break;
            default:
                if (teamNums.Count == 1)
                {
                    var teamInfo = GameDocument.Instance.PrepareWarManager.GetTeamInfoByTeamNumber(teamNums[0]);
                    prepareWarSkillItems[0].setSkill(teamInfo.LinkSkillId1, prepareWarSkillItems, false, true, CursetPerfect);
                    prepareWarSkillItems[1].setSkill(teamInfo.LinkSkillId2, prepareWarSkillItems, false, true, CursetPerfect);
                }
                else
                {
                    Debug.LogError($"未实现{typeEnum}的逻辑");
                }
                break;
        }

    }

    public void SetEnemySkill(int skillId1, int skillId2)
    {
        isChange = false;
        prepareWarSkillItems[0].gameObject.SetActive(skillId1 != 0);
        prepareWarSkillItems[1].gameObject.SetActive(skillId2 != 0);
        if (skillId1 != 0)
        {
            prepareWarSkillItems[0].setSkill(skillId1, prepareWarSkillItems, false, true, false);
        }
        if (skillId2 != 0)
            prepareWarSkillItems[1].setSkill(skillId2, prepareWarSkillItems, false, true, false);
    }

    public void SkillClickAction(PrepareWarSkillItem skillItem)
    {
        if (isChange && skillItem.SkillId == 0)
        {
            switch (CurTypeEnum)
            {
                case TeamTypeEnum.TteTraining:
                case TeamTypeEnum.TtePatrol:
                    GameDocument.Instance.UIManager.ShowUI<PatrolPrepareWarView>().SetData(CurBattleType);
                    break;
                case TeamTypeEnum.TteLtCp://组队副本里战前界面不能打开编队界面
                    break;
                default:
                    GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(CurBattleType, CurTypeEnum);
                    break;
            }
        }
    }
    protected override void OnHide()
    {
        GameDocument.Instance.PrepareWarManager.OnPrepareWarUpdate -= PrepareWarManager_OnPrepareWarUpdate;
        GameDocument.Instance.PrepareWarManager.OnPrepareSelectWarUpdate -= PrepareWarManager_OnPrepareSelectWarUpdate;
    }

}
