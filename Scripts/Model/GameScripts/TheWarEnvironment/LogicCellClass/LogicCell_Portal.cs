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
    /// 传送门
    /// </summary>
    public class LogicCell_Portal : TheWarLogicCell
    {
        public bool Enable => GetProperty(TheWarCellPropertyEnum.TwcpPortalEnable).ToBool();
        public Vector2Int PortalTarget => GetProperty(TheWarCellPropertyEnum.TwcpPortalTarget).ToVector2Int();
        public List<LogicCell_CrystalTower> LinkedCrystalTower { get; private set; } = new List<LogicCell_CrystalTower>();

        public LogicCell_Portal(TheWarCell cellInfo, TheWarEnvironment env, WarTile tileAsset)
            : base(cellInfo, env, tileAsset)
        {
        }

        protected override void GetSubOptions(ref OperationEnum op)
        {
            op |= OperationEnum.Transfer;
        }

        public void Transfer()
        {
            if (TheWarMapController.Instance == null) return;

            TheWarMapController.Instance.CameraJumpToTile(PortalTarget);
        }
    }
}
