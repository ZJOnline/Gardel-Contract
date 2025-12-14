using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class GrassCell : CellObject
    {
        public int GrassId { get; }
        public GrassCell(List<int> cellConfig) : base(cellConfig)
        {
            if (cellConfig.Count >= 5)
            {
                GrassId = cellConfig[4];
            }
        }
    }
}
