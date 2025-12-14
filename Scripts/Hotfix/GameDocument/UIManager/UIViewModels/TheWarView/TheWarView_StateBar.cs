using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarView_StateBar : UIControllerBase
    {
        [UIFieldInit("BossPlus_HolyWater")]
        public Text BossPlus_HolyWater;
        [UIFieldInit("BossPlus_WarGold")]
        public Text BossPlus_WarGold;
        [UIFieldInit("BossPlus_DoorPoint")]
        public Text BossPlus_DoorPoint;
        [UIFieldInit("GroupScoreTemplate")]
        public GameObject GroupScoreTemplate;
        [UIFieldInit("DoorPointBar")]
        public GameObject DoorPointBar;

        private Dictionary<int, Text> m_runtimegroupScoreItems = new Dictionary<int, Text>();

        protected override void OnAwake()
        {
            GroupScoreTemplate.SetActiveEx(false);
        }

        protected override void OnShow()
        {
            _updateUI();

            EventManager.Regist(ETModel.EventId.OnTheWarCampInfoChanged, _updateUI);
            EventManager.Regist(ETModel.EventId.OnRegionCellChanged, _updateUI);
        }

        private void _updateUI()
        {
            if (GameDocument.Instance.TheWarManager.Environment == null) return;

            _updateBossHolyWaterPlus();
            _updateBossWarGoldPlus();
            _updateBossDoorPointPlus();
            _updateDoorPointBar();

            _updateGroupScoreItems();
        }

        private void _updateDoorPointBar()
        {
            DoorPointBar.gameObject.SetActiveEx(GameDocument.Instance.TheWarManager.Environment.MapConfig.showdoorpointbar);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnTheWarCampInfoChanged, _updateUI);
            EventManager.UnRegist(ETModel.EventId.OnRegionCellChanged, _updateUI);
        }

        private void _updateGroupScoreItems()
        {
            var groups = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetAllGroup();
            foreach (var groupId in groups)
            {
                var groupName = GameDocument.Instance.StrLib[GameDocument.Instance.TheWarManager.GetGroupName(groupId)];
                var selfGroupTag =
                    GameDocument.Instance.TheWarManager.Environment.SelfInfo.PlayerGroupId == groupId ?
                    GameDocument.Instance.StrLib[3915] : string.Empty;

                var campScore = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetCampScore(groupId);

                if (!m_runtimegroupScoreItems.TryGetValue(groupId, out Text groupScoreText))
                {
                    var go = GameObject.Instantiate(GroupScoreTemplate, GroupScoreTemplate.transform.parent);
                    go.SetActiveEx(true);
                    groupScoreText = go.GetComponent<Text>();
                    m_runtimegroupScoreItems[groupId] = groupScoreText;
                    go.transform.SetAsFirstSibling();
                }

                groupScoreText.text = string.Format(GameDocument.Instance.StrLib[3914],
                    groupName, selfGroupTag, campScore
                    );
            }

        }

        private void _updateBossHolyWaterPlus()
        {
            bool isShow = GameDocument.Instance.TheWarManager.Environment.MapConfig.showholywaterbossplusui;
            if (!isShow)
            {
                BossPlus_HolyWater.gameObject.SetActiveEx(false);
                return;
            }

            var factor = GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.GetBossEfficacyPlusFactor(SupportIncomingTypeEnum.HolyWater);
            var factorStr = CommonTools.KiloPerToPercentFormatString((int)factor);
            BossPlus_HolyWater.text = string.Format(GameDocument.Instance.StrLib[3912], factorStr);
        }

        private void _updateBossDoorPointPlus()
        {
            bool isShow = GameDocument.Instance.TheWarManager.Environment.MapConfig.shodoorpointbossplusui;
            if (!isShow)
            {
                BossPlus_DoorPoint.gameObject.SetActiveEx(false);
                return;
            }

            var factor = GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.GetBossEfficacyPlusFactor(SupportIncomingTypeEnum.DoorPoint);
            var factorStr = CommonTools.KiloPerToPercentFormatString((int)factor);
            BossPlus_DoorPoint.text = string.Format(GameDocument.Instance.StrLib[3984], factorStr);
        }

        private void _updateBossWarGoldPlus()
        {
            bool isShow = GameDocument.Instance.TheWarManager.Environment.MapConfig.showwargoldbossplusui;
            if (!isShow)
            {
                BossPlus_WarGold.gameObject.SetActiveEx(false);
                return;
            }

            var factor = GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.GetBossEfficacyPlusFactor(SupportIncomingTypeEnum.WarGold);
            var factorStr = CommonTools.KiloPerToPercentFormatString((int)factor);
            BossPlus_WarGold.text = string.Format(GameDocument.Instance.StrLib[3913], factorStr);
        }
    }
}
