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
    public class CellFloat_NamePlate : UIControllerBase, ICellFloatController
    {
        public FloatTypeEnum FloatType => FloatTypeEnum.NamePlate;

        [UIFieldInit("root")]
        public GameObject root;
        [UIFieldInit("PlayerNameTxt")]
        public Text PlayerName;
        [UIFieldInit("CampIcon")]
        public Image CampIcon;
        [UIFieldInit("NewTitleMark")]
        public ETHotfix.NewTitleMark NewTitleMark_NewTitleMark;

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

        public void LinkCell(UnityEngine.Vector2Int cellPos)
        {
            m_linkPos = cellPos;
            if (LinkCellObj == null) return;

            root.SetActiveEx(true);

            var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(cellPos) as LogicCell_FootHold;
            if (cell is LogicCell_FootHold fh)
            {
                var playerInfo = GameDocument.Instance.TheWarManager.Environment.PlayerInfoManager.GetPlayerInfo(fh.OccupierPlayerId);
                if (playerInfo != null)
                {
                    PlayerName.text = playerInfo.PlayerName;
                    NewTitleMark_NewTitleMark.SetInfo(playerInfo.NewTitle);
                    var iconStr = GameDocument.Instance.TheWarManager.GetGroupIcon(playerInfo.PlayerGroupId);
                    CampIcon.SetSprite(iconStr);
                }
            }
        }

        public void ReleaseCell()
        {
            root.SetActiveEx(false);
        }

        public void UpdatePosition(Vector3 position)
        {
            gameObject.transform.localPosition = position;
        }
    }
}
