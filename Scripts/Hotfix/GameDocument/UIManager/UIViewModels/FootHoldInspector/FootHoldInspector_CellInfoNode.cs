using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;
using System.Text;

namespace ETHotfix
{
    public class FootHoldInspector_CellInfoNode : UIControllerBase
    {
        [UIFieldInit("CellDescrib")]
        public Text CellDescrib;
        [UIFieldInit("GroupText")]
        public Text GroupText;
        [UIFieldInit("OwnerText")]
        public Text OwnerText;
        [UIFieldInit("ScoreText")]
        public Text ScoreText;
        [UIFieldInit("BossItem")]
        public CommPetItem BossItem;
        [UIFieldInit("BossName")]
        public Text BossName;
        [UIFieldInit("BossHpBar")]
        public Slider BossHpBar;
        [UIFieldInit("proValue")]
        public Text proValue;

        public void SetData(LogicCell_FootHold footHold)
        {
            _updateCellDescrib(footHold);
            _updateCommInfo(footHold);
            _updateBossInfo(footHold);
        }

        private void _updateBossInfo(LogicCell_FootHold footHold)
        {
            if (footHold is LogicCell_BossFootHold bossCell && bossCell.OccupierPlayerId == 0) //未占领的BOSS格子显示BOSS信息
            {
                var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(bossCell.FightMakeId);
                foreach (var enemyPet in enemys)
                {
                    if (enemyPet.isBoss)
                    {
                        BossItem.gameObject.transform.parent.gameObject.SetActiveEx(true);
                        BossName.gameObject.SetActiveEx(true);
                        BossHpBar.transform.parent.gameObject.SetActiveEx(true);
                        BossItem.SetPet(enemyPet);
                        BossName.text = GameDocument.Instance.StrLib[enemyPet.name];
                        BossHpBar.maxValue = 1000;
                        footHold.GetFormPetHp(enemyPet.petIndex, out int hpPer);
                        BossHpBar.value = hpPer;
                        proValue.text = hpPer.KiloPerToPercentFormatString();
                        break;
                    }
                }
            }
            else
            {
                BossItem.gameObject.transform.parent.gameObject.SetActiveEx(false);
                BossHpBar.transform.parent.gameObject.SetActiveEx(false);
                BossName.gameObject.SetActiveEx(false);
            }
        }

        private void _updateCommInfo(LogicCell_FootHold footHold)
        {
            string groupName = string.Empty;
            string playerName = string.Empty;

            var playerId = footHold.OccupierPlayerId;
            if (playerId == 0)
            {
                groupName = GameDocument.Instance.StrLib[3933];
                playerName = GameDocument.Instance.StrLib[2293];
            }
            else
            {
                var groupId = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetPlayerGroup(playerId);
                groupName = GameDocument.Instance.StrLib[GameDocument.Instance.TheWarManager.GetGroupName(groupId)];
                playerName = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetPlayerInfo(playerId).PlayerName;
            }

            GroupText.text = string.Format(GameDocument.Instance.StrLib[3930], groupName);
            OwnerText.text = string.Format(GameDocument.Instance.StrLib[3931], playerName);
            ScoreText.text = string.Format(GameDocument.Instance.StrLib[3932], footHold.TheWarScore);
        }

        private void _updateCellDescrib(LogicCell_FootHold footHold)
        {
            StringBuilder cellDescribBuilder = new StringBuilder();
            StrLib s = GameDocument.Instance.StrLib;
            cellDescribBuilder.Append(s[footHold.TileDesLocal]);//添加格子描述

            //if (footHold.CanStationTroop) //如果可驻扎，添加驻扎加成描述
            //{
            //    var dpFactor = footHold.GetStationTroopsPlusFactor(SupportIncomingTypeEnum.DoorPoint);
            //    var hwFactor = footHold.GetStationTroopsPlusFactor(SupportIncomingTypeEnum.HolyWater);
            //    var wgFactor = footHold.GetStationTroopsPlusFactor(SupportIncomingTypeEnum.WarGold);

            //    if (dpFactor != 0 || hwFactor != 0 || wgFactor != 0)
            //    {
            //        cellDescribBuilder.AppendLine();
            //        //添加品质要求描述
            //        cellDescribBuilder.AppendFormat(s[3927], CommonTools.GetPetQualitName(footHold.StationTroopsQualityMinLimit));
            //        //添加产量描述,开门资源
            //        if (dpFactor != 0)
            //            cellDescribBuilder.AppendFormat(s[3928], s[3476], $"+{ dpFactor / 10}%");
            //        if (hwFactor != 0)
            //            cellDescribBuilder.AppendFormat(s[3928], s[3929], $"+{ hwFactor / 10}%");
            //        if (wgFactor != 0)
            //            cellDescribBuilder.AppendFormat(s[3928], s[3474], $"+{ wgFactor / 10}%");
            //    }
            //}

            CellDescrib.text = cellDescribBuilder.ToString();

        }
    }
}
