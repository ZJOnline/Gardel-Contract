using ETHotfix.Proto;
using ETModel;
using GameClass;
using GameClass.UI;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("FestivalBossView", EnumUIType.Window)]
    public partial class FestivalBossView : UIViewModelBase
    {
        List<UIEffectObject> uiEffects = new List<UIEffectObject>();
        FestivalBossManager manager;
        int lastPetId;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            bossToggle_CommToggle.ChoesAction = OnToggle;
            rankToggle_CommToggle.ChoesAction = OnToggle;
            manager = GameDocument.Instance.FestivalBossManager;
            bossToggle_Toggle.isOn = true;
            rankToggle_Toggle.isOn = false;
            shopToggle_Toggle.isOn = false;
            bossWindow.gameObject.SetActive(true);
            rankWindow.gameObject.SetActive(false);
            shopWindow.gameObject.SetActive(false);
            btn_Share_ButtonEx.onClick.Add(OnShare);

            ChallengeBossBtn_ButtonEx.onClick.Add(OnChallenge);
        }
        protected override void OnClickMask()
        {

        }
        private void OnChallenge()
        {
            if (!GameDocument.Instance.PrepareWarManager.HasPetInTeam(TeamNumEnum.TneFestivalBoss1))//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9420], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {//是否使用主线编队

                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    view.SetEnterType(BattleSubTypeEnum.BsteFestivalBoss, TeamTypeEnum.TteFestivalBoss);
                    view.UseMainLineBestTeam();
                });
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BsteFestivalBoss, manager.Info.FightMakeId, manager.ID.ToString());
            }
        }
        private void OnShare()
        {
            string Url = manager.Info.ShareLink;
#if Firebase
                Facebook.Unity.FB.ShareLink(new System.Uri(Url));
#else
            Application.OpenURL(Url);
#endif
            manager.ReqCsShareactivity();
        }

        private void OnToggle(object arg1, bool arg2)
        {

        }

        protected override void OnShow()
        {
            activityTime.text = string.Format(GameDocument.Instance.StrLib[5003015], manager.Activity.GetActivityTimeDescribe().timeRange);
            ActivityDetailBtnControl_ActivityDetailBtnControl.SetDetail(manager.Activity);
            SetBossInfo();
            RefreshView();
            manager.UpdateViewAction += RefreshView;
        }
        protected override void OnHide()
        {
            manager.UpdateViewAction -= RefreshView;
        }

        private void ReleaseAllEffect()
        {
            foreach (var item in uiEffects)
            {
                ReleaseUIEffect(item);
            }
            uiEffects.Clear();
        }

        private void SetBossInfo()
        {
            int FightMakeId = manager.Info.FightMakeId;
            var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(FightMakeId);
            foreach (var it in enemys)
            {
                if (it.isBoss)
                {
                    bossname_LocalizationText.text = GameDocument.Instance.StrLib[it.name];
                    bossTypeIcon_Image.SetNotCornerPetType(it.petType);
                    bossTypeIcon_FloatTipInvoker.InovkePetTypeTipCfg(it.petType);
                    bossIcon.ShowUIModel(it.petCfgId);
                    break;
                }
            }
            if (!string.IsNullOrEmpty(manager.Activity.Icon))
            {
                string[] split = manager.Activity.Icon.Split('.');
                if (split.Length > 0)
                    bossTitle_LocalizationImage.SetSprite(split[0]);
            }
            HotfixExcel.Hotfix_FestivalBossCfg cfg = manager.GetFestivalBossCfg(manager.Info.PetCfgId);
            if (lastPetId != manager.Info.PetCfgId)
            {
                ReleaseAllEffect();
                lastPetId = manager.Info.PetCfgId;
                if (cfg != null)
                {
                    for (int i = 0; i < effects.Count; i++)
                    {
                        if (cfg.effects.Count > i)
                        {
                            UIEffectObject effect = CreateUIEffect(cfg.effects[i], effects[i].transform);
                            uiEffects.Add(effect);
                        }
                    }
                }
            }
        }

        void RefreshView()
        {
            int challengeTimes = manager.Info.DailyChallengeTimes - manager.AlreadyChallengeTimes;
            battleCount.text = string.Format(GameDocument.Instance.StrLib[5003005], challengeTimes);
            ChallengeBossBtn_ButtonEx.interactable = challengeTimes > 0;
        }
    }
}
