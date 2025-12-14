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
    public class CellFloat_CanCollection : UIControllerBase, ICellFloatController
    {
        public FloatTypeEnum FloatType => FloatTypeEnum.CanCollection;

        [UIFieldInit("root")]
        public GameObject root;
        [UIFieldInit("clickBtn")]
        public Button ClickBtn;
        [UIFieldInit("icon")]
        public Image Icon;
        [UIFieldInit("canCollectionFlag")]
        public GameObject canCollectionFlag;

        private UnityEngine.Vector2Int m_linkPos;
        private LogicCell_FootHold LinkCellObj
        {
            get
            {
                var env = GameDocument.Instance.TheWarManager.Environment;
                if (env != null)
                    return env.GetLogicCell(m_linkPos) as LogicCell_FootHold;
                else
                    return null;
            }
        }

        private GPCommon.Timer updateClaimIconUITimer;

        protected override void OnAwake()
        {
            ClickBtn.onClick.Add(OnClickClaimAFKReward);
        }

        private async void OnClickClaimAFKReward()
        {
            ClickBtn.interactable = false;
            await GameDocument.Instance.TheWarManager.Environment.SelfExtraInfo.BeginClaimAFKReward();
            GameDocument.Instance.TheWarManager.LastCollectTime = CommonTools.ServerTime.DateTimeToTimestamp();
            ClickBtn.interactable = true;
        }

        public void LinkCell(UnityEngine.Vector2Int cellPos)
        {
            m_linkPos = cellPos;
            root.SetActiveEx(true);
            UpdateUI();
            EventManager.UnRegist(ETModel.EventId.LastClaimAFKRewardTimeChanged, UpdateUI);
            EventManager.Regist(ETModel.EventId.LastClaimAFKRewardTimeChanged, UpdateUI);

            if (updateClaimIconUITimer == null)
            {
                updateClaimIconUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateUI);
            }
            updateClaimIconUITimer.Restart();
        }

        private void UpdateUI()
        {
            if (LinkCellObj == null) return;

            if (LinkCellObj.CanClaimAFKReward)
            {
                canCollectionFlag.SetActiveEx(true);
                //Icon.SetSprite(UISpriteLoader.TheWarView._yz_icon_huobi);
            }
            else
                canCollectionFlag.SetActiveEx(false);
        }

        public void ReleaseCell()
        {
            root.SetActiveEx(false);
            EventManager.UnRegist(ETModel.EventId.LastClaimAFKRewardTimeChanged, UpdateUI);

            if (updateClaimIconUITimer != null)
            {
                updateClaimIconUITimer.Reset();
            }
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.LastClaimAFKRewardTimeChanged, UpdateUI);

            if (updateClaimIconUITimer != null)
            {
                updateClaimIconUITimer.TryKill();
                updateClaimIconUITimer = null;
            }
        }

        public void UpdatePosition(Vector3 position)
        {
            gameObject.transform.localPosition = position;
        }
    }
}
