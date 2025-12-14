using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;
using Excel;
using System.Linq;
using ETHotfix.GameManager;

public class BossBattlePage : UIControllerBase, IUIUpdator
{
    [UIFieldInit("BossRawImage")]
    public RawImage BossRawImage;

    [UIFieldInit("TipsText")]
    public Text TipsText;

    [UIFieldInit("PetSkillIconItem")]
    public List<PetSkillIconItem> PetSkillIconItemList;

    [UIFieldInit("Btn_Battle")]
    public ButtonEx Btn_Battle;

    [UIFieldInit("Btn_Rank")]
    public ButtonEx Btn_Rank;

    [UIFieldInit("Btn_BattlePreparation")]
    public ButtonEx Btn_BattlePreparation;

    [UIFieldInit("Btn_Reward")]
    public ButtonEx Btn_Reward;

    [UIFieldInit("Btn_Battle")]
    public Image Btn_BattleImage;

    [UIFieldInit("name")]
    public Text petName;
    [UIFieldInit("typeIcon")]
    public Image typeIcon;

    [UIFieldInit("remainTimeValue")]
    public Text remainTimeValue;

    [UIFieldInit("RemainLabelNode")]
    public GameObject RemainLabelNode;

    [UIFieldInit("OpenTimeValue")]
    public Text OpenTimeValue;
    [UIFieldInit("OpenTimeLabelNode")]
    public GameObject OpenTimeLabelNode;

    [UIFieldInit("RewardShower")]
    public ActivityView_RewardShowList RewardShower;

    [UIFieldInit("ActivityDetailBtnControl")]
    public ActivityDetailBtnControl ActivityDetailBtnControl;

    [UIFieldInit("Text")]
    public Text Btn_BattleText;

    private List<RewardView> reward;
    protected override void OnAwake()
    {
        Btn_BattlePreparation.onClick.Add(() =>
        {
            GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteActivityBoss, TeamTypeEnum.TteBoss);
        });
        Btn_Reward.onClick.Add(() =>
        {
            GameDocument.Instance.UIManager.ShowUI<BossBattleRewardView>();
        });

        Btn_Rank.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<BossBattleRankView>(); });

        Btn_Battle.onClick.Add(() =>
        {

            if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.ActivityBoss))
            {
                //var tips = string.Format(GameDocument.Instance.StrLib[795], GameDocument.Instance.BossBattleManager.UnLevel);
                //TipsView.ShowTipsView(tips);
                CommonTools.FunctionUnLcokTips(EnumFunction.ActivityBoss);
                return;
            }

            if (GameDocument.Instance.ActivityManager.BossBattleActivity.State != ETHotfix.GameManager.Activity.EnumActivityState.Activiting)
            {
                TipsView.ShowTipsView(OpenTimeValue.text);
            }
            else
            {
                if (GameDocument.Instance.BossBattleManager.Times > 0)
                {

                    //GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteActivityBoss);

                    GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BsteActivityBoss, GameDocument.Instance.BossBattleManager.FightMakeID);
                }
                else
                {
                    var reward = new RewardView(GameDocument.Instance.BossBattleManager.activityBossConfig.buyprice);

                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], string.Format(GameDocument.Instance.StrLib[362], reward.Num), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, reward, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            GameDocument.Instance.BossBattleManager.BuyTimes();
                        }
                    });
                }

            }

        });
        var all = GameDocument.Instance.BossBattleManager.GetRewardViews();
        reward = all.OrderByDescending(s => s.Quality).Take(3).ToList();
        ActivityDetailBtnControl.SetDetail(GameDocument.Instance.ActivityManager.BossBattleActivity);
    }

    protected override void OnShow()
    {
        GameDocument.Instance.BossBattleManager.TimesAction += BossBattleManager_OnBossBattleTimesUpdate;
        BossBattleManager_OnBossBattleTimesUpdate();
        InitBoss();

    }

    private void BossBattleManager_OnBossBattleTimesUpdate()
    {

        Btn_Battle.interactable = GameDocument.Instance.BossBattleManager.Times > 0;
        TipsText.text = string.Format(GameDocument.Instance.StrLib[285], GameDocument.Instance.BossBattleManager.TotalTimes.TargetColorByConCom(GameDocument.Instance.BossBattleManager.Times));
    }

    protected override void OnHide()
    {

        GameDocument.Instance.BossBattleManager.TimesAction -= BossBattleManager_OnBossBattleTimesUpdate;
    }


    public void InitBoss()
    {
        var fight = GameDocument.Instance.FightConfigManager;
        // RemainLabelNode.SetActive(GameDocument.Instance.ActivityManager.BossBattleActivity.State == ETHotfix.GameManager.Activity.EnumActivityState.Activiting);
        // OpenTimeLabelNode.SetActive(GameDocument.Instance.ActivityManager.BossBattleActivity.State != ETHotfix.GameManager.Activity.EnumActivityState.Activiting);
        RemainLabelNode.gameObject.SetActive(false);
        OpenTimeLabelNode.gameObject.SetActive(false);
        if (GameDocument.Instance.ActivityManager.BossBattleActivity.State != ETHotfix.GameManager.Activity.EnumActivityState.Activiting)
        {
            OpenTimeValue.text = GameDocument.Instance.ActivityManager.BossBattleActivity.GetActivityTimeDescribe().timeRange;
            Btn_BattleImage.SetUIGray();
            // Btn_BattleText.color = Color.gray;
        }
        else
        {
            remainTimeValue.text = GameDocument.Instance.ActivityManager.BossBattleActivity.GetStateRelativeTimeSpan().GetACTEndCountDown();
            Btn_BattleImage.Recovery();
            // Btn_BattleText.color = Color.white;
        }

        BossRawImage.gameObject.SetActive(fight != null);
        if (fight != null)
        {
            var enemys = fight.GetFightMakeEnemyForUI(GameDocument.Instance.BossBattleManager.FightMakeID);
            foreach (var item in enemys)
            {
                if (item.isBoss)
                {
                    BossRawImage.ShowUIModel(item.petCfgId,item.petEvolutionLvl);

                    var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(item.petCfgId);
                    if (config != null)
                    {
                        int j = 0;
                        petName.text = GameDocument.Instance.StrLib[config.petname].SetNameByQuality(config.startrarity);
                        typeIcon.SetNotCornerPetType(config.pettype);
                        for (int i = 0; i < config.skill.Count; i++)
                        {
                            PetSkillConfig skillItem = GameDocument.Instance.PetViewManager.PetSkillByIdFindId(config.skill[i]);
                            if (skillItem.showonui == 1)
                            {
                                if (PetSkillIconItemList.Count <= j)
                                {
                                    Debug.LogError($"宠物 id=>>{config.petid}多配置了多余{PetSkillIconItemList.Count}个技能");
                                    continue;
                                }
                                PetSkillIconItemList[j].SetInfo(config, i, item.petLevel,item.petEvolutionLvl);
                                j++;
                            }
                        }
                        for (int i = config.skill.Count; i < PetSkillIconItemList.Count; i++)
                        {
                            PetSkillIconItemList[i].gameObject.SetActive(false);
                        }
                    }
                    break;
                }
            }
        }
        RewardShower.SetReward(reward);
    }

    public void OnUpdate()
    {
        if (GameDocument.Instance.ActivityManager.BossBattleActivity.State == ETHotfix.GameManager.Activity.EnumActivityState.Activiting)
            remainTimeValue.text = GameDocument.Instance.ActivityManager.BossBattleActivity.GetStateRelativeTimeSpan().GetACTEndCountDown();
    }
}
