using ETHotfix.GameManager;
using ETModel;
using Excel;
using GameClass;
using GameCore.Utils;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("MistEliteMonsterView", EnumUIType.Window)]
    public partial class MistEliteMonsterView : UIViewModelBase
    {
        private MistUnit _unit;
        private GameObject _monsterGo;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            Timer_EndlessRepeat(1, OnUpdateTime);
        }

        protected override void OnHide()
        {
            _unit = null;
            ReleaseMonsterGo();
        }

        public void SetData(MistUnit unit)
        {
            _unit = unit;
            Name.text = unit.ColorName;
            TxtLeftTimes.text = GameDocument.Instance.StrLib[6630] + GameDocument.Instance.MistBattleManager.EliteMonsterRewardTimes;

            MistEliteMonsterConfig config = GameDocument.Instance.ExcelLoader.GetExcelData<MistEliteMonsterConfig>()["id"][unit.ConfigId];
            Desc.text = GameDocument.Instance.StrLib[config.desc];
            CreateMonsterGo();
            OnUpdateTime();

            var rewardList = new List<RewardView>();
            foreach (var list in config.radnombattlereward)
            {
                int rewardId = list[1];
                int count = list[2];
                var carryConfig = GameDocument.Instance.ExcelLoader.GetExcelData<MistLootPackCarryConfig>()["id"][rewardId];
                RewardView reward = new RewardView((Proto.RewardTypeEnum)carryConfig.rewardtype, carryConfig.rewardid, count);
                rewardList.Add(reward);
            }
            RewardNode_UIControlPool.UpdateList<RewardView, CommItem>(rewardList);
        }

        private void OnUpdateTime()
        {
            if (_unit == null)
                return;

            if (_unit.LifeState == ETModel.Proto.LifeStateEnum.LseSurvival)
            {
                int remainSec = (int)(0.001f * (_unit.DeadTimeStamp - CommonTools.CurrentTimestamp));
                TxtCountdown.text = GameDocument.Instance.StrLib[6628] + TimeUtils.ToAutoHourMinuteSecondString(TimeSpan.FromSeconds(remainSec));
            }
            else
            {
                int alreadyDeadSec = (int)(0.001f * (CommonTools.CurrentTimestamp - _unit.DeadTimeStamp));
                int rebornSec = _unit.RebornTime;
                int remainSec = rebornSec - alreadyDeadSec;
                TxtCountdown.text = GameDocument.Instance.StrLib[6629] + TimeUtils.ToAutoHourMinuteSecondString(TimeSpan.FromSeconds(remainSec));
            }
        }

        private void CreateMonsterGo()
        {
            ReleaseMonsterGo();
            _monsterGo = GameDocument.Instance.MistBattleManager.MistSpineGetter(_unit.UnitImageConfig.spinename);
            GameObjectUtil.AttachChild(MonsterTf, _monsterGo);
        }

        private void ReleaseMonsterGo()
        {
            if (_monsterGo != null)
            {
                GameDocument.Instance.MistBattleManager.ReleaseSpine(_monsterGo);
                _monsterGo = null;
            }
        }
    }
}