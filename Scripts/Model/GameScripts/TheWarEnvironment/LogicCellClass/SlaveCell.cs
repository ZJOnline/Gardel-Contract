using ETHotfix;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    /// <summary>
    /// 占位格子，子格子
    /// </summary>
    public class LogicCell_SlaveCell : TheWarLogicCell
    {
        public TheWarLogicCell MasterCell => m_env.GetLogicCell(m_masterCellPos);

        public Vector2Int m_masterCellPos => GetProperty(TheWarCellPropertyEnum.TwcpMasterCellPos).ToVector2Int();

        public LogicCell_SlaveCell(TheWarCell cellInfo, TheWarEnvironment env, WarTile tileAsset)
            : base(cellInfo, env, tileAsset)
        {
        }

        protected override void GetSubOptions(ref OperationEnum op)
        {
            return;
        }

        public void ConnectMaster()
        {
            var master = MasterCell;
            if (master == null) return;

            master.RegistSlaveCell(this);
        }
    }
}
