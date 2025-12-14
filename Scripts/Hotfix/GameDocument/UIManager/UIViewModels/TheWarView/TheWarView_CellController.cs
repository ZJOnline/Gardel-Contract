using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;
using ETModel.Proto;
using UnityEditor.Experimental.UIElements.GraphView;
using System.Text;

namespace ETHotfix
{
    public class TheWarView_CellController : UIControllerBase
    {
        [UIFieldInit("root")]
        public Transform root;
        [UIFieldInit("btn_Transfor")]
        public ButtonEx btn_Transfor;
        [UIFieldInit("btn_Attack")]
        public ButtonEx btn_Attack;
        [UIFieldInit("btn_Devote")]
        public ButtonEx btn_Devote;
        [UIFieldInit("btn_Mark")]
        public ButtonEx btn_Mark;
        [UIFieldInit("btn_Remove")]
        public ButtonEx btn_Remove;
        [UIFieldInit("btn_Check")]
        public ButtonEx btn_Check;
        [UIFieldInit("btn_Unmark")]
        public ButtonEx btn_CancelMark;
        [UIFieldInit("btn_Station")]
        public ButtonEx btn_Station;
        [UIFieldInit("cellLevel")]
        public Text cellLevel;

        public RectTransform rect;

        public Vector2Int? SelectPosition { get; private set; }
        public TheWarLogicCell DataContext
        {
            get
            {
                if (GameDocument.Instance.TheWarManager.Environment != null && SelectPosition.HasValue)
                {
                    return GameDocument.Instance.TheWarManager.Environment.GetLogicCell(SelectPosition.Value);
                }

                return null;
            }
        }

        protected override void OnAwake()
        {
            root.gameObject.SetActive(false);
            rect = gameObject.transform as RectTransform;

            btn_Mark.onClick.Add(OnClickMark);
            btn_Remove.onClick.Add(OnclickRemove);
            btn_Check.onClick.Add(OnClickInspect);
            btn_Devote.onClick.Add(OnClickDevote);
            btn_Attack.onClick.Add(OnClickAttack);
            btn_Transfor.onClick.Add(OnClickTransfor);
            btn_CancelMark.onClick.Add(OnClickUnMark);
            btn_Station.onClick.Add(OnClickStation);
        }


        public void UnFocus()
        {
            SelectPosition = null;
            root.gameObject.SetActive(false);
            TheWarMapController.Instance.CellSelectEffect.gameObject.SetActiveEx(false);
        }
        private void OnClickStation()
        {
            if (DataContext is LogicCell_FootHold fh)
            {
                if (fh.PlayerSpawn) TipsView.ShowTipsView(GameDocument.Instance.StrLib[3923]);
                else if (!fh.CanStationTroop) TipsView.ShowTipsView(GameDocument.Instance.StrLib[3924]);
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<TheWarGarrisonView>().SetData(fh.Position);
                }
            }

            UnFocus();
        }

        private void OnClickTransfor()
        {
            if (DataContext is LogicCell_Portal portal)
            {
                if (!portal.Enable) TipsView.ShowTipsView(GameDocument.Instance.StrLib[3916]);
                else if (!portal.CheckBeTouchWithSelfPlayer()) TipsView.ShowTipsView(GameDocument.Instance.StrLib[3917]);
                else portal.Transfer();
            }

            UnFocus();
        }

        private void OnClickUnMark()
        {
            GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.RemoveMarkPos(DataContext.Position);
            UnFocus();
        }

        private void OnClickAttack()
        {
            BeginCellAttack(DataContext);

            UnFocus();
        }

        public static async void BeginCellAttack(TheWarLogicCell cell)
        {
            if (cell is LogicCell_FootHold fh)
            {
                if (!fh.CheckBeTouchWithSelfPlayer())
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3919]);
                    GameDocument.Instance.UIManager.ShowUI<NewbeeIntroImage>().SetImage(UISpriteLoader.NewbeeTheWar._xsyd_yuanzheng1);
                }
                else if (fh.IsBattling)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3920]);
                }
                else if (fh.PlayerSpawn)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[3968]);
                }
                else
                {
                    await fh.QueryGridBattleData();
                    if (fh.FightMakeId == 0) return;

                    GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>()
                        .SetData(BattleSubTypeEnum.BsteTheWar, fh.FightMakeId,
                        fh.Position.x.ToString(), fh.Position.y.ToString(), (fh.OccupierPlayerId == 0 ? fh.CostStamia_PVE : fh.CostStamia_PVP).ToString());
                }
            }
        }

        private void OnClickDevote()
        {
            if (DataContext is LogicCell_CrystalTower cryTower)
            {
                GameDocument.Instance.UIManager.ShowUI<CrystalTowerDevote>().SetData(cryTower);
            }

            UnFocus();
        }

        private async void OnClickInspect()
        {
            if (DataContext is LogicCell_FootHold fh)
            {
                if (fh.SourceBossCell != null && fh.IsBlock)
                {
                    GameDocument.Instance.UIManager.ShowUI<BossDoorInspector>().SetData(fh);
                    return;
                }
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<FootHoldInspector>().SetData(fh);
                }

            }
            else if (DataContext is LogicCell_Portal portal)
                GameDocument.Instance.UIManager.ShowUI<PortalInspector>().SetData(portal);

            UnFocus();
        }

        private void OnclickRemove()
        {
            if (DataContext is LogicCell_FootHold footHold)
            {
                if (footHold.PlayerSpawn) TipsView.ShowTipsView(GameDocument.Instance.StrLib[3918]);
                else if (footHold is LogicCell_BossFootHold) TipsView.ShowTipsView(GameDocument.Instance.StrLib[3918]);
                else footHold.GiveOcc();
            }

            UnFocus();
        }

        private void OnClickMark()
        {
            if (DataContext != null)
            {
                DataContext.MarkCell();
                btn_Mark.gameObject.SetActiveEx(false);

                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3922]);
            }

            UnFocus();
        }

        public void SetData(TheWarLogicCell cell)
        {
            root.gameObject.SetActive(false);
            TheWarMapController.Instance.CellSelectEffect.gameObject.SetActiveEx(false);

            if (cell != null)
                SelectPosition = cell.Position;
            else
                SelectPosition = null;

            if (cell == null) return;
            if (TheWarMapController.Instance == null) return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"<color=#82f2a3>[{cell.TileAssetName}]</color>{cell.Position}");
            foreach (var prop in cell.TilePropertyDict)
            {
                sb.AppendLine($"<color=#ff00ff>{prop.Key}</color> -> {prop.Value.RawValue}");
            }
            Debug.Log(sb);

            var opFlag = cell.GetOptionsFlag();
            if (opFlag == TheWarLogicCell.OperationEnum.Null) return;

            root.gameObject.SetActive(true);
            TheWarMapController.Instance.CellSelectEffect.gameObject.SetActiveEx(true);
            TheWarMapController.Instance.CellSelectEffect.SetSelectCell(DataContext, CellSelectEffect.TemplateTypeEnum.EdgeItem);


            btn_Mark.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Mark));
            btn_Remove.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.GiveOcc));
            btn_Check.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Inspect));
            btn_Devote.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Devote));
            btn_Attack.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Attack));
            btn_Transfor.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Transfer));
            btn_CancelMark.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.UnMark));
            btn_Station.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Station));
            cellLevel.text = CommonTools.GetLvlString(cell.CellLevel);
            UpdatePos();
        }

        public void UpdatePos()
        {
            if (DataContext == null) return;

            var worldPos = TheWarMapController.Instance.GetCellWorldPosition((UnityEngine.Vector3Int)DataContext.Position);
            var localPos = TheWarWorld2UI(worldPos);
            root.localPosition = localPos;
        }

        public Vector2 TheWarWorld2UI(Vector3 worldPos)
        {
            if (TheWarMapController.Instance == null) return default;

            var world2ScreenPos = TheWarMapController.Instance.GameCamera.WorldToScreenPoint(worldPos);
            Vector2 uiPos = new Vector2();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, world2ScreenPos, GameDocument.Instance.UIManager.UICamera, out uiPos);
            return uiPos;
        }
    }
}
