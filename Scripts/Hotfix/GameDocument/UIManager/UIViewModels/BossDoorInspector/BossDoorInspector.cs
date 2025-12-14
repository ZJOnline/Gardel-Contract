using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("BossDoorInspector", EnumUIType.Window)]
    public partial class BossDoorInspector : UIViewModelBase
    {
        public LogicCell_FootHold DataContext { get; private set; }

        protected override void OnAwake()
        {
            Btn_OK_ButtonEx.onClick.Add(Hide);
            Btn_Close.onClick.Add(Hide);
            BossInfo_ButtonEx.onClick.Add(OnClickBossInfoTxt);
        }

        private void OnClickBossInfoTxt()
        {
            TheWarMapController.Instance.CameraJumpToTile(DataContext.SourceBossCell.Position);
            Hide();
        }

        public void SetData(LogicCell_FootHold fh)
        {
            DataContext = fh;
            Title_LocalizationText.text = fh.GetCellNameWithLevel();
            var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(fh.SourceBossCell.FightMakeId);
            foreach (var enemy in enemys)
            {
                if (enemy.isBoss)
                {
                    BossIcon.SetPet(enemy);
                    break;
                }
            }


            BossInfo_LocalizationText.text = $"{GameDocument.Instance.StrLib[fh.SourceBossCell.TileNameLocal]}(<color=#00ff00>{fh.SourceBossCell.Position}</color>)";
            CellName_Text.text = GameDocument.Instance.StrLib[fh.SourceBossCell.TileNameLocal];
        }
    }
}
