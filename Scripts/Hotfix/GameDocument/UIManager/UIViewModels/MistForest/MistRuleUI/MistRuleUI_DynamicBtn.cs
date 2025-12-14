using ETHotfix.UI;
using ETModel;
using ETModel.Proto;
using Excel;
using GameClass;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class MistRuleUI_DynamicBtn : UIControllerBase, IUIUpdator, IHeedCallUI
    {
        [UIFieldInit("Btn")]
        public ButtonEx Btn_ButtonEx;
        [UIFieldInit("Btn")]
        public CImage Btn_Image;
        [UIFieldInit("Txt")]
        public UnityEngine.UI.Text Txt;
        [UIFieldInit("ClickRegion")]
        public SimpleRaycast ClickRegion_SimpleRaycast;
        [UIFieldInit("ClickRegion")]
        public ButtonEx ClickRegion_ButtonEx;
        [UIFieldInit("BtnImg")]
        public CImage BtnImg;


        private RectTransform _btnTrans;
        private Transform _clickRegionTrans;

        private MistDynamicBtnData _btnData;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.MistRuleUIDynamicBtn };

        public IPointerClickHandler InterableUI => Btn_ButtonEx;

        protected override void OnAwake()
        {
            base.OnAwake();
            Btn_ButtonEx.onClick.Add(OnClickBtn);
            ClickRegion_ButtonEx.onClick.Add(OnClickBtn);

            _btnTrans = Btn_ButtonEx.GetComponent<RectTransform>();
            _clickRegionTrans = ClickRegion_ButtonEx.transform;
        }

        protected override void OnDispose()
        {
            _btnData = default;
            base.OnDispose();
        }

        protected override void OnShow()
        {
            EventManager.Regist(ETModel.EventId.OnMistDynamicBtnChange, RefreshBtn);
            RefreshBtn();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnMistDynamicBtnChange, RefreshBtn);
        }

        public void OnUpdate()
        {
            if (!ClickRegion_ButtonEx.gameObject.activeInHierarchy)
                return;
            if (_btnData.data is ShopCell shopCell)
            {
                var worldCamera = MistBattleEnvironment.MistCamera;
                var uiCamera = MistBattleEnvironment.UICamera;
                var position = shopCell.UnityPosition + Vector2.one / 2f;
                Vector2 world2ScreenPos = worldCamera.WorldToScreenPoint(position);
                Vector2 uiPos = new Vector2();
                RectTransformUtility.ScreenPointToLocalPointInRectangle(_btnTrans, world2ScreenPos, uiCamera, out uiPos);
                _clickRegionTrans.localPosition = uiPos;
            }
        }

        private void RefreshBtn()
        {
            bool isShow = MistBattleEnvironment.Instance.DynamicBtnSystem.IsShowBtn;
            if (isShow)
            {
                Btn_ButtonEx.gameObject.SetActive(true);
                _btnData = MistBattleEnvironment.Instance.DynamicBtnSystem.CurBtnData;
                MistDynamicBtn config = MistDynamicBtnSystem.GetConfig(_btnData.type, _btnData.subType);
                Txt.text = MistBattleEnvironment.LocalStringGetter(config.btnword);
                MistBattleEnvironment.SetSprite(BtnImg, config.btnimg, true);
                ClickRegion_ButtonEx.gameObject.SetActive(_btnData.data is ShopCell);
                if (_btnData.data is NewbieTaskNpcUnit)
                {
                    EventManager.Dispatch(EventId.ShowMistNewbieNpcDynamicBtn);
                }
            }
            else
            {
                Btn_ButtonEx.gameObject.SetActive(false);
            }
        }

        private void OnClickBtn()
        {
            switch (_btnData.type)
            {
                case MistDynamicBtnType.Cell:
                    ClickCell();
                    break;
                case MistDynamicBtnType.Unit:
                    ClickUnit();
                    break;
                case MistDynamicBtnType.ClientUnit:
                    ClickClientUnit();
                    break;
            }
        }

        private void ClickCell()
        {
            EnumGridType gridType = (EnumGridType)_btnData.subType;
            switch (gridType)
            {
                case EnumGridType.EgtShop:
                    GameDocument.Instance.UIManager.ShowUI<MistItemShopView>().SetShopContent((ShopCell)_btnData.data);
                    break;
            }
        }

        private void ClickUnit()
        {
            MistUnitTypeEnum unitType = (MistUnitTypeEnum)_btnData.subType;
            MistUnit unit = (MistUnit)_btnData.data;
            switch (unitType)
            {
                case MistUnitTypeEnum.MutOasis:
                    ClickOasis(unit as OasisUnit);
                    break;
                case MistUnitTypeEnum.MutNpc:
                    NPCUnit npcUnit = unit as NPCUnit;
                    EventManager.Dispatch(EventId.ClickNPC, unit.UnitId, npcUnit.TaskCfgId);
                    break;
                case MistUnitTypeEnum.MutSealColumn:
                    GameDocument.Instance.UIManager.ShowUI<MistSealView>().SetData(unit as SealColumnUnit);
                    break;
                case MistUnitTypeEnum.MutBusinessMan:
                    ClickBusiness(unit);
                    break;
                case MistUnitTypeEnum.MutMazeDoor:
                    var mazeDoorUnit = unit as MazeDoorUnit;
                    EventManager.Dispatch(EventId.ClickMistMazeDoor, mazeDoorUnit.UnitId, mazeDoorUnit.OpenRewardId);
                    break;
                case MistUnitTypeEnum.MutFateDoor:
                    ClickFateDoor(unit);
                    break;
            }
        }

        private void ClickClientUnit()
        {
            MistClientUnitTypeEnum clientUnitType = (MistClientUnitTypeEnum)_btnData.subType;
            switch (clientUnitType)
            {
                case MistClientUnitTypeEnum.McutNewbieTaskNpc:
                    ClickMistNbTaskNpc();
                    break;
                case MistClientUnitTypeEnum.McutAlchemyStage:
                    GameDocument.Instance.UIManager.ShowUI<MistPointGoldStoneView>();
                    break;
            }
        }

        private void ClickOasis(OasisUnit oasisUnit)
        {
            var serverTime = CommonTools.CurrentTimestamp;
            var recoverTime = oasisUnit.RecoverTimestamp;
            if (recoverTime > serverTime)
            {
                int recoverCountDown = Mathf.CeilToInt(0.001f * (recoverTime - (float)serverTime) / 60);
                TipsView.ShowTipsView(6502, recoverCountDown);
            }
            else
            {
                MistBattleEnvironment.Instance.EventInvoker.ClickOasis(oasisUnit.UnitId);
            }
        }

        private void ClickMistNbTaskNpc()
        {
            if (GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CanAcceptOrCommitNewbieTask())
            {
                GameDocument.Instance.UIManager.ShowUI<MistNBTaskView>();
            }
            else
            {
                GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.RequestFinishCurMistDialog();
            }
        }

        private void ClickBusiness(MistUnit unit)
        {
            if (unit is BusinessManUnit businessManUnit)
            {
                if (businessManUnit.RemainTimes > 0)
                {
                    if (businessManUnit.CardDigit > 0)
                    {
                        EventManager.Dispatch(EventId.ShowBusinessManChooseView, unit.UnitId, businessManUnit.CardDigit);
                    }
                    else
                    {
                        if (businessManUnit.RemainTimes == businessManUnit.MaxTimes)
                        {
                            EventManager.Dispatch(EventId.ShowBusinessManStartMsgBox, unit.UnitId);
                        }
                        else
                        {
                            EventManager.Dispatch(EventId.ShowBusinessManWinView, unit.UnitId);
                        }
                    }
                }
                else
                {
                    TipsView.ShowTipsView(6278);
                }
            }
        }

        private void ClickFateDoor(MistUnit unit)
        {
            FateDoorUnit door = unit as FateDoorUnit;
            if (door.DoorState == FateDoorUnit.FateDoorState.Close_CantOpen)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[6439], MessageBox.MessageBoxStyleFlag.BTN_OK);
            }
            else
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[6430], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL,
                (flag) =>
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        MistBattleEnvironment.Instance.EventInvoker.OpenFateDoor(unit.UnitId);
                    }
                });
            }
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            return heedCallType == EnumHeedCallTypeFlag.MistRuleUIDynamicBtn;
        }
    }
}