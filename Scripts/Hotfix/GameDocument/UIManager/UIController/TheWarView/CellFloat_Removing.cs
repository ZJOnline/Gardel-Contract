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
    public class CellFloat_Removing : UIControllerBase, ICellFloatController
    {
        public FloatTypeEnum FloatType => FloatTypeEnum.RemovingOcc;

        [UIFieldInit("root")]
        public GameObject root;
        [UIFieldInit("remainTime")]
        public RemainTimeCounter timeCounter;
        [UIFieldInit("clickBtn")]
        public Button ClickBtn;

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
            ClickBtn.onClick.Add(OnClickCancelRemove);
        }

        private async void OnClickCancelRemove()
        {
            if (LinkCellObj == null) return;

            if (!LinkCellObj.IsSelfCell) return;

            ClickBtn.interactable = false;
            await LinkCellObj.CancelGiveOcc();
            ClickBtn.interactable = true;
        }

        public void LinkCell(UnityEngine.Vector2Int cellPos)
        {
            m_linkPos = cellPos;
            if (LinkCellObj == null) return;

            root.SetActiveEx(true);
            timeCounter.StartCount(LinkCellObj.RemainRemoveTime - CommonTools.ServerTime);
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
