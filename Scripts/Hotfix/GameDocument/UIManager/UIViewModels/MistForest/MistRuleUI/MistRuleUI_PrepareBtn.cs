using UnityEngine.UI;
using ETModel;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_PrepareBtn : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("Button")]
        public Button PrepareBtn;

        protected override void OnAwake()
        {
            PrepareBtn.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(Proto.BattleSubTypeEnum.BsteMistForest, Proto.TeamTypeEnum.TteMistForest);
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(ETModel.EventId.OnMistUnitSafeRegionStateChanged, OnUnitSafeRegionChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnMistUnitSafeRegionStateChanged, OnUnitSafeRegionChanged);
        }

        private void OnUnitSafeRegionChanged(object unitId_obj)
        {
            if (unitId_obj is long unitid)
            {
                var mistEnv = GameDocument.Instance.MistBattleManager.MistEnv;
                if (mistEnv != null && mistEnv.LocalPlayer != null && mistEnv.LocalPlayer.UnitId == unitid)
                    Refresh();
            }
        }

        public void Refresh()
        {
            if (PrepareBtn.gameObject != null)
            {
                if (GameDocument.Instance.MistBattleManager.MistEnv != null)
                {
                    var localPlayer = GameDocument.Instance.MistBattleManager.MistEnv.LocalPlayer;
                    if (localPlayer != null)
                    {
                        PrepareBtn.gameObject.SetActiveEx(localPlayer.IsInSafeRegion && !MistBattleEnvironment.Instance.ConnectVirtualServer);
                    }
                }
            }
        }
    }
}
