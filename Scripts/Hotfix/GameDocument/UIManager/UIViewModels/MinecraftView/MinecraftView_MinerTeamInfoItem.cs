using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System;

namespace ETHotfix
{
    public class MinecraftView_MinerTeamInfoItem : UIControllerBase, IUIUpdator
    {
        private static readonly string TIME_FORMAT = "{0:00}:{1:00}";

        [UIFieldInit("Icon")]
        public Image Icon;
        [UIFieldInit("MineIconNode")]
        public Image MineIconNode;
        [UIFieldInit("MiningTimeBar")]
        public GameObject MiningTimeBarNode;
        [UIFieldInit("TimeValue")]
        public Text MiningTimeTxt;
        [UIFieldInit("Progress")]
        public Image MiningTimeProgress;
        [UIFieldInit("StateIcon")]
        public Image StateIcon;
        [UIFieldInit("PreFightStateNode")]
        public GameObject SelectFightNode;
        [UIFieldInit("FightingTxt")]
        public Text FightingTxt;
        [UIFieldInit("Button")]
        public Button ClickButton;
        [UIFieldInit("IdleNode")]
        public GameObject IdleNode;
        [UIFieldInit("NullNode")]
        public GameObject NullNode;
        [UIFieldInit("TeamName")]
        public Text TeamName;
        [UIFieldInit("EffectNode")]
        public Transform EffectNode;

        public MineTeam DataContext { get; private set; }

        protected override void OnAwake()
        {
            ClickButton.onClick.Add(OnClickItem);
        }

        private async void OnClickItem()
        {
            if (DataContext != null)
            {
                if (DataContext.State == MineTeam.TeamState.SelectFight)
                {
                    var attackTip = GameDocument.Instance.MinecraftManager.GetAttackTipByMine(DataContext.StandMine);
                    if (attackTip != null)
                        GameDocument.Instance.MinecraftManager.HandleAttackTip(attackTip, true);
                }
                else if (DataContext.State == MineTeam.TeamState.Harvest)
                {
                    var getEffect = CreateUIEffect(UIEffectloader.ui_kuangqu_icon_02, EffectNode);
                    GameDocument.Instance.MinecraftManager.ClaimReward(DataContext);
                    await 2f;
                    ReleaseUIEffect(getEffect);
                }
                else if (DataContext.State == MineTeam.TeamState.Idle || DataContext.State == MineTeam.TeamState.NoneConfig)
                {
                    GameDocument.Instance.PrepareWarManager.UsedMineTeamIndex = DataContext.TeamIdx;
                    GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(Proto.BattleSubTypeEnum.BsteMineFight, Proto.TeamTypeEnum.TteMine);
                }
                else if (DataContext.State == MineTeam.TeamState.Minning || DataContext.State == MineTeam.TeamState.UnderAttack)
                {
                    if (DataContext.StandMine != null)
                    {
                        await GameDocument.Instance.UIManager.GetUIViewModel<MinecraftView>().SetViewportTarget(DataContext.StandMine, true);
                        GameDocument.Instance.UIManager.ShowUI<MineOccupyView>().SetupData(DataContext.StandMine);
                    }
                }
            }
        }

        public void Setup(MineTeam mineTeam)
        {
            DataContext = mineTeam;
            TeamName.text = DataContext.TeamName;

            UpdateUI();
        }

        public void OnUpdate()
        {
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (DataContext == null) return;

            SetIcon();
            SetProductingUI();
            SetStateIcon();
            SetSelectFightingUI();
        }

        private void SetSelectFightingUI()
        {
            SelectFightNode.SetActive(DataContext.State == MineTeam.TeamState.SelectFight);
            if (SelectFightNode.activeSelf)
                UpdateSelectFightTime();
        }

        private int m_cacheSelectFightTime;
        private void UpdateSelectFightTime()
        {
            var tipInfo = GameDocument.Instance.MinecraftManager.GetAttackTipByMine(DataContext.StandMine);
            if (tipInfo != null)
            {
                FightingTxt.gameObject.SetActive(true);
                if (m_cacheSelectFightTime != (int)tipInfo.RemainHandleTime)
                {
                    m_cacheSelectFightTime = (int)tipInfo.RemainHandleTime;
                    FightingTxt.text = string.Format(GameDocument.Instance.StrLib[2114], m_cacheSelectFightTime);
                }
            }
            else
            {
                FightingTxt.gameObject.SetActive(false);
            }
        }

        private UIEffectObject harvestStateEffect;
        private async void SetStateIcon()
        {
            if (DataContext.State == MineTeam.TeamState.Harvest && harvestStateEffect == null)
            {
                harvestStateEffect = CreateUIEffect(UIEffectloader.kuangqu_kuangdui, EffectNode);
            }
            else if (DataContext.State != MineTeam.TeamState.Harvest && harvestStateEffect != null)
            {
                ReleaseUIEffect(harvestStateEffect);
                harvestStateEffect = null;
            }

            switch (DataContext.State)
            {
                case MineTeam.TeamState.Harvest:
                    StateIcon.gameObject.SetActive(true);
                    StateIcon.SetSprite(UISpriteLoader.MinecraftView._kqzd_icon_kelingjiang);
                    break;
                case MineTeam.TeamState.UnderAttack:
                    StateIcon.gameObject.SetActive(true);
                    StateIcon.SetSprite(UISpriteLoader.MinecraftView._kqzd_icon_zhandouzhong);
                    break;
                case MineTeam.TeamState.SelectFight:
                case MineTeam.TeamState.Minning:
                case MineTeam.TeamState.Idle:
                case MineTeam.TeamState.NoneConfig:
                    StateIcon.gameObject.SetActive(false);
                    break;
            }
        }

        private void SetIcon()
        {
            IdleNode.SetActive(false);
            NullNode.SetActive(false);
            MineIconNode.gameObject.SetActive(false);

            if (DataContext.State == MineTeam.TeamState.Harvest)
            {
                MineIconNode.gameObject.SetActive(true);
                MineIconNode.SetSprite(DataContext.RewardMineQualityBordIcon);
                Icon.SetSprite(DataContext.RewardMineIcon);
            }
            else if (DataContext.State == MineTeam.TeamState.Idle)
            {
                IdleNode.SetActive(true);
            }
            else if (DataContext.State == MineTeam.TeamState.NoneConfig)
            {
                NullNode.SetActive(true);
            }
            else
            {
                MineIconNode.gameObject.SetActive(true);
                MineIconNode.SetSprite(MineObject.GetMineQualityBorder(DataContext.StandMine.Quality));
                Icon.SetMineIcon(DataContext.StandMine);
            }
        }

        private void SetProductingUI()
        {
            UpdateMiningUITime();
        }

        private int lastStateTimeCache = -1;

        private void UpdateMiningUITime()
        {
            if (DataContext != null &&
                (DataContext.State == MineTeam.TeamState.Minning ||
                DataContext.State == MineTeam.TeamState.SelectFight ||
                DataContext.State == MineTeam.TeamState.UnderAttack)
                )
            {
                MiningTimeBarNode.SetActive(true);
                int second = (int)DataContext.StandMine.RemainMineTime;
                if (lastStateTimeCache != second)
                {
                    var ts = new TimeSpan(0, 0, second);
                    MiningTimeTxt.text = string.Format(TIME_FORMAT, (int)ts.TotalMinutes, ts.Seconds);
                    MiningTimeProgress.fillAmount = DataContext.StandMine.RemainMineTime / DataContext.StandMine.ExploitTotalTime;
                }
            }
            else
            {
                MiningTimeBarNode.SetActive(false);
            }
        }
    }
}
