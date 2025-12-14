using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    [UIViewModel("FootHoldInspector", EnumUIType.Window)]
    public partial class FootHoldInspector : UIViewModelBase
    {
        public LogicCell_FootHold DataContext { get; private set; }

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_OK_ButtonEx.onClick.Add(Hide);
            Btn_Attack_ButtonEx.onClick.Add(OnClickAttack);
        }

        private void OnClickAttack()
        {
            Hide();
            TheWarView_CellController.BeginCellAttack(DataContext);
        }

        public async void SetData(LogicCell_FootHold footHold)
        {
            DataContext = footHold;

            root.gameObject.SetActiveEx(false);

            var stationPet = await footHold.QueryGridBattleData();

            root.gameObject.SetActiveEx(true);

            TitleText_LocalizationText.text = footHold.GetCellNameWithLevel();

            //设置格子信息
            CellInfoNode_FootHoldInspector_CellInfoNode.SetData(footHold);
            //设置产出信息
            ProduInFoNode_FootHoldInspector_ProduNode.SetData(footHold);
            //设置阵容信息
            FormInfoNode_FootHoldInspector_FormNode.SetData(footHold, stationPet);

            var opFlag = DataContext.GetOptionsFlag();
            Btn_Attack_ButtonEx.gameObject.SetActiveEx(opFlag.IsFlaged(TheWarLogicCell.OperationEnum.Attack));
        }
    }
}
