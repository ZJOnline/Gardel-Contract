using System.Collections.Generic;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using GameClass.UI;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class ContestArenaSceneLevelUpViewPage : UIControllerBase, ILoopListItem<CrossArenaScene>
    {
        [UIFieldInit("Btn_Challenge")]
        public CImage Btn_Challenge_Image;
        [UIFieldInit("Btn_Challenge")]
        public ButtonEx Btn_Challenge_ButtonEx;
        [UIFieldInit("Rewards")]
        public UnityEngine.UI.HorizontalLayoutGroup Rewards_HorizontalLayoutGroup;
        [UIFieldInit("Rewards")]
        public ETHotfix.UIControlPool Rewards_UIControlPool;
        [UIFieldInit("BossRawImage")]
        public UnityEngine.UI.RawImage BossRawImage;
        [UIFieldInit("SceneImage")]
        public CImage SceneImage;
        [UIFieldInit("SceneLevelText")]
        public UnityEngine.UI.Text SceneLevelText_Text;
        [UIFieldInit("SceneLevelText")]
        public Coffee.UIExtensions.UIShadow SceneLevelText_UIShadow;
        [UIFieldInit("RecommendPowerText")]
        public UnityEngine.UI.Text RecommendPowerText;
        [UIFieldInit("bgNode")]
        public UnityEngine.GameObject bgNode;
        [UIFieldInit("BtnText")]
        public Text btnText;
        [UIFieldInit("TipsContent")]
        public LocalizationText tipsText;


        private ContestArenaManager mgr;
        UIEffectObject bgPrefab;
        private Color arenaNameColor = new Color(1f, 0.7568f, 0.4980f, 1f);
        protected override void OnAwake()
        {
            Btn_Challenge_ButtonEx.onClick.AddListener(OnClickChallenge);
            mgr = GameDocument.Instance.ContestArenaManager;
        }

        private void OnClickChallenge()
        {
            ReadyFight();
        }

        public void SetData(CrossArenaScene data)
        {
            var petData = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(data.boss);
            if (petData == null)
            {
                return;
            }
            BossRawImage.ShowUIModel(petData.petCfgId);
            BossRawImage.SetUIModelAnimation(AnimationName.Idle);

            List<RewardView> rewards = GameDocument.Instance.FightConfigManager.GetWinRewards(data.boss);
            Rewards_UIControlPool.UpdateList<RewardView, CommItem>(rewards);

            SceneLevelText_Text.text = GameDocument.Instance.StrLib[data.name];

            RecommendPowerText.text = FightPowerUtils.GetFightMakeSumFight(data.boss).ToKMString();

            Btn_Challenge_ButtonEx.interactable = data.id == mgr.CrossArenaInfo.MaxSceneId + 1;

            if (data.id <= mgr.CrossArenaInfo.MaxSceneId)
            {
                btnText.text = GameDocument.Instance.StrLib[1800053];
            }
            else
            {
                btnText.text = GameDocument.Instance.StrLib[608];
            }

            SceneImage.SetSprite(data.resimg);
            if (bgPrefab != null && bgPrefab.gameObject.name == data.bgres)
            {
                return;
            }
            if (bgPrefab != null)
                DisposeChildController(bgPrefab);
            bgPrefab = CreateUIEffect(data.bgres, bgNode.transform);

            var crossArenaLvCfg = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaLvCfg>()["lv"][data.honorlv];
            if (crossArenaLvCfg != null)
            {
                string arenaName = GameDocument.Instance.StrLib[crossArenaLvCfg.name];
                arenaName = arenaName.SetColor(this.arenaNameColor);
                tipsText.text = string.Format(GameDocument.Instance.StrLib[6612], arenaName);
            }
        }

        private void ReadyFight()
        {
            if (!GameDocument.Instance.PrepareWarManager.HasPetInTeam(TeamNumEnum.TneMatchArenaLeiTai1))//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9420], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {

                    var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                    view.SetEnterType(BattleSubTypeEnum.BsteMatchArenaLeitai, TeamTypeEnum.TteMatchArenaLeiTai);
                    // view.UseMainLineBestTeam();
                });
            }
            else
            {
                GameDocument.Instance.FightManager.TosFightEnter(BattleSubTypeEnum.BsteCrossArenaLeiTaiBoss, false);
                mgr.LastMaxSceneId = mgr.CrossArenaInfo.MaxSceneId;
            }
        }
    }
}