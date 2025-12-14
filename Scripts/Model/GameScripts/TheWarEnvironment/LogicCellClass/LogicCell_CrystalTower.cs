using ETHotfix;
using ETModel;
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
    /// 水晶塔
    /// </summary>
    public class LogicCell_CrystalTower : TheWarLogicCell
    {
        /// <summary> 当前资源装载量 </summary>
        public int CurrentLoadValue => GetProperty(TheWarCellPropertyEnum.TwcpCrTowerLoadValue).ToInt();
        /// <summary> 最大资源装载量 </summary>
        public int MaxLoadValue => GetProperty(TheWarCellPropertyEnum.TwcpCrTowerLoadMaxValue).ToInt();
        /// <summary> 开门资源:远征币 兑换比例(1:N) </summary>
        public float ExchangeWarGoldFactor => GetProperty(TheWarCellPropertyEnum.TwcpCrTowerWgexchangeFactor).ToFloat();
        /// <summary> 开门资源:圣水 兑换比例(1:N) </summary>
        public float ExchangeHolyWaterFactor => GetProperty(TheWarCellPropertyEnum.TwcpHolyWaterExchangeFactor).ToFloat();
        /// <summary> 水晶塔对应传送门位置 </summary>
        public Vector2Int LinkedPortalPos => GetProperty(TheWarCellPropertyEnum.TwcpCrTowerHostPortalPos).ToVector2Int();
        /// <summary> 水晶塔对应传送门对象 </summary>
        public LogicCell_Portal HostPortal => m_env.GetLogicCell(LinkedPortalPos) as LogicCell_Portal;

        public LogicCell_CrystalTower(TheWarCell cellInfo, TheWarEnvironment env, WarTile tileAsset)
            : base(cellInfo, env, tileAsset)
        {
        }

        protected override void GetSubOptions(ref OperationEnum op)
        {
            op |= OperationEnum.Devote;
            op &= ~OperationEnum.Inspect;
        }


    }
}
