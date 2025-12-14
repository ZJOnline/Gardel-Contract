using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class PointInstanceView_StageItem : UIControllerBase, ILoopListItem<PointInstancePlan.StageInfo>
    {
        [UIFieldInit("value")]
        public Text ScoreBonus;
        [UIFieldInit("costValue")]
        public Text TicketCost;
        [UIFieldInit("Button")]
        public Button FightButton;
        [UIFieldInit("LevelTxt")]
        public Text StageLevel;
        [UIFieldInit("icon")]
        public Image TicketIcon;
        [UIFieldInit("comRedPoint")]
        public RedPoint RedPoint;
        [UIFieldInit("LockGo")]
        public CanvasGroup LockGo;
        [UIFieldInit("Cost")]
        public GameObject CostNode;
        [UIFieldInit("SweeppointBtn")]
        public UnityEngine.UI.Image SweeppointBtn_Image;
        [UIFieldInit("SweeppointBtn")]
        public ButtonEx SweeppointBtn_ButtonEx;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("UnlockEffect")]
        public GameObject UnlockEffect;


        public PointInstancePlan.StageInfo DataContext { get; private set; }

        protected override void OnAwake()
        {
            SweeppointBtn_ButtonEx.onClick.Add(() =>
            {
                if (DataContext != null && DataContext.TicketCost != null)
                    if (ResUtil.TryUseResNotShowTip((int)DataContext.TicketCost.Type, DataContext.TicketCost.Id, DataContext.TicketCost.Num))
                    {
                        GameDocument.Instance.PoinInstanceManager.CsSweeppointcopy(DataContext.CfgId);
                    }
            });
            FightButton.onClick.Add(OnClickFightButton);
            GameDocument.Instance.BagManager.OnBagUpdate += UpdateUIState;
            GameDocument.Instance.PoinInstanceManager.OnStageUnlocked += PoinInstanceManager_OnStageUnlocked; ;

        }


        protected override void OnDispose()
        {
            GameDocument.Instance.BagManager.OnBagUpdate -= UpdateUIState;
            GameDocument.Instance.PoinInstanceManager.OnStageUnlocked -= PoinInstanceManager_OnStageUnlocked;
        }

        private void OnClickFightButton()
        {
            if (DataContext != null && DataContext.TicketCost != null)
                if (ResUtil.TryUseResNotShowTip((int)DataContext.TicketCost.Type, DataContext.TicketCost.Id, DataContext.TicketCost.Num))
                {
                    GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BstePointCopy, DataContext.FightMakeId, DataContext.CfgId.ToString());
                }
        }

        public void SetData(PointInstancePlan.StageInfo data)
        {
            UnlockEffect.gameObject.SetActiveEx(false);
            DataContext = data;
            RedPoint.SetPoint(RedTreeNodeName.POINTINSTANCESTAGE_LEAF, DataContext.CfgId.ToString());
            UpdateUI();
        }

        private void UpdateUI()
        {
            //ScoreBonus.text = DataContext.PointBonus.ToString();
            CommItem_CommItem.SetData(DataContext.PointBonus[0]);
            TicketCost.text = DataContext.TicketCost.Num.ToString();
            TicketIcon.SetSprite(DataContext.TicketCost.Icon);
            string difficultStr = GameDocument.Instance.StrLib[DataContext.FitDifficult];
            StageLevel.text = difficultStr;
            LockGo.gameObject.SetActive(DataContext.IsLocked);
            FightButton.gameObject.SetActive(!DataContext.IsLocked);
            SweeppointBtn_ButtonEx.gameObject.SetActive(!DataContext.IsSweep);
            if (!DataContext.IsSweep == true)
            {
                FightButton.gameObject.SetActive(false);
            }
            CostNode.SetActive(!DataContext.IsLocked);
            UpdateUIState();
        }

        public async void PlayUnlockAnimation()
        {
            UnlockEffect.gameObject.SetActiveEx(false);
            LockGo.gameObject.SetActive(true);
            FightButton.gameObject.SetActive(false);
            CostNode.SetActive(false);
            await 1f;
            if (gameObject == null) return;

            UnlockEffect.gameObject.SetActiveEx(true);
            LockGo.gameObject.SetActive(false);
            FightButton.gameObject.SetActive(true);
            CostNode.SetActive(true);
            AudioManager.PlaySound(18);
            await 1f;
            if (gameObject == null) return;
            {
                UnlockEffect.gameObject.SetActiveEx(false);
            }
        }


        private void PoinInstanceManager_OnStageUnlocked(int obj)
        {
            LockGo.gameObject.SetActive(DataContext.IsLocked);
            FightButton.gameObject.SetActive(!DataContext.IsLocked);
            CostNode.SetActive(!DataContext.IsLocked);
            UpdateUIState();
        }

        private void UpdateUIState()
        {
            if (DataContext == null) return;
            bool isCostEnough = DataContext.TicketCost.IsCostEnough();
            FightButton.interactable = !DataContext.IsLocked;
            TicketCost.color = isCostEnough ? Color.green : Color.red;
        }
    }
}
