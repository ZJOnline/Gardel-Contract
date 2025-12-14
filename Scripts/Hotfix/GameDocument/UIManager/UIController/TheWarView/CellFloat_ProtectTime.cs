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
    public class CellFloat_ProtectTime : UIControllerBase, ICellFloatController
    {
        public FloatTypeEnum FloatType => FloatTypeEnum.Protected;

        [UIFieldInit("root")]
        public GameObject root;
        [UIFieldInit("remainTime")]
        public RemainTimeCounter timeCounter;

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

        protected override void OnAwake()
        {
            timeCounter.OnTimeCounterOver += TimeCounter_OnTimeCounterOver;
        }

        private void TimeCounter_OnTimeCounterOver()
        {
            if (root != null)
                root.SetActiveEx(false);
        }

        public void LinkCell(UnityEngine.Vector2Int cellPos)
        {
            m_linkPos = cellPos;
            if (LinkCellObj == null) return;

            root.SetActiveEx(true);
            timeCounter.StartCount(LinkCellObj.ProtectedEndTime - CommonTools.ServerTime);
        }

        public void ReleaseCell()
        {
            root.SetActiveEx(false);
            timeCounter.Terminative();
        }

        public void UpdatePosition(Vector3 position)
        {
            gameObject.transform.localPosition = position;
        }
    }
}
