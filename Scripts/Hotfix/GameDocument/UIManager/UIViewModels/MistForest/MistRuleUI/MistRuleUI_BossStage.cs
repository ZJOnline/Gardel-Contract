using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_BossStage : UIControllerBase
    {
        [UIFieldInit("BossInfoOne")]
        public UnityEngine.GameObject BossInfoOne;
        [UIFieldInit("progressSlider_2")]
        public UnityEngine.UI.Slider progressSlider_2;
        [UIFieldInit("BossName")]
        public UnityEngine.UI.Text BossName;
        [UIFieldInit("BossInfoTwo")]
        public UnityEngine.GameObject BossInfoTwo;
        [UIFieldInit("Info")]
        public UnityEngine.UI.Text Info;
        [UIFieldInit("Harm")]
        public GameClass.UI.LocalizationText Harm;
        [UIFieldInit("Rank")]
        public GameClass.UI.LocalizationText Rank;
        [UIFieldInit("IconGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup IconGrid_HorizontalLayoutGroup;
        [UIFieldInit("IconGrid")]
        public UnityEngine.UI.ContentSizeFitter IconGrid_ContentSizeFitter;
        [UIFieldInit("IconGrid")]
        public ETHotfix.UIControlPool IconGrid_UIControlPool;
        [UIFieldInit("AvatarIcon")]
        public CImage AvatarIcon_Image;
        [UIFieldInit("AvatarIcon")]
        public CircleImageSetter AvatarIcon_CircleImageSetter;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistActivityBossStageChange, BossStageChange);
            EventManager.Regist(EventId.OnMistActivityBossRemainHpChange, BossRemainHpChange);
            EventManager.Regist(HotfixEventId.MistBossState, BossEnterLeave);
            EventManager.Regist(HotfixEventId.MistBossRankChanged, UpdataRankUI);
            EventManager.Regist(EventId.OnMistActivityBossRemoved, BossStageChange);
            BossStageChange();
            UpdataRankUI();
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistBossState, BossEnterLeave);
            EventManager.UnRegist(EventId.OnMistActivityBossStageChange, BossStageChange);
            EventManager.UnRegist(EventId.OnMistActivityBossRemainHpChange, BossRemainHpChange);
            EventManager.UnRegist(HotfixEventId.MistBossRankChanged, UpdataRankUI);
            EventManager.UnRegist(EventId.OnMistActivityBossRemoved, BossStageChange);
        }

        private void BossEnterLeave(object arg0, object arg1)
        {
            int State = (int)arg1;
            if (State == 2 || State == 3)
            {
               // BossInfoOne.gameObject.SetActive(false);
               // BossInfoTwo.gameObject.SetActive(false);
            }
            else if (State == 1)
            {
                BossStageChange();
            }
        }
        private void UpdataRankUI()
        {
            var selfdata = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SelfBossRankData;
            Harm.text = selfdata.Score.ToString();
            Rank.text = selfdata.Rank != -1 ? selfdata.Rank.ToString() : GameDocument.Instance.StrLib[1068]; 
        }
        private void BossStageChange()
        {
            BossInfoOne.gameObject.SetActive(false);
            BossInfoTwo.gameObject.SetActive(false);
            if (MistBattleEnvironment.Instance.ActivityBossUnit != null)
            {
                var unitType = MistBattleEnvironment.Instance.ActivityBossUnit.UnitType;
                var stage = MistBattleEnvironment.Instance.ActivityBossUnit.Stage;
                var config = MistBattleEnvironment.GetUnitImageConfig(unitType, 0);
                if (config != null)
                {
                    BossName.text = GameDocument.Instance.StrLib[config.name];
                }
                BossRemainHpChange();
                var configdesc = GameDocument.Instance.ExcelLoader.GetExcelData<MistActivityBossType>()["unittype"][(int)unitType];
                Info.text = configdesc != null ? GameDocument.Instance.StrLib[configdesc.stagetip] : string.Empty;
                if (configdesc!=null)
                {
                    AvatarIcon_Image.SetSprite(configdesc.iconres);
                    AvatarIcon_CircleImageSetter.RefreshCircleShader();
                    IconGrid_UIControlPool.UpdateList<string, MistRuleUI_BossStageItem>(configdesc.stagedesc);
                }
                BossInfoOne.gameObject.SetActive(stage >= 0);
                BossInfoTwo.gameObject.SetActive(false);
               
            }

        }

        private void BossRemainHpChange()
        {
            var bossUnit = MistBattleEnvironment.Instance.ActivityBossUnit;
            progressSlider_2.value = bossUnit.LifeState == ETModel.Proto.LifeStateEnum.LseDead ? 0 : bossUnit.RemainHpRate;
        }
    }
}
