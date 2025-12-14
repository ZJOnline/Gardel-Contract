using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETModel
{
    /// <summary>
    /// boss 据点
    /// </summary>
    public class LogicCell_BossFootHold : LogicCell_FootHold
    {
        public LogicCell_BossFootHold(TheWarCell cellInfo, TheWarEnvironment env, WarTile tileAsset) : base(cellInfo, env, tileAsset)
        {
        }
    }
}
