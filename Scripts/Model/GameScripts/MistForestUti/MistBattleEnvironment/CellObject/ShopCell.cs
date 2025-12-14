using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{

    public class ShopCell : ExtendCell
    {
        public override string PrefabName => "ShopCell";

        protected override int Extend => 2;

        public List<List<int>> CellItems { get; private set; }
        public int NameId { get; private set; }

        public ShopCell(List<int> cellConfig) : base(cellConfig)
        {
            CellItems = new List<List<int>>();
            if (cellConfig.Count >= 5)
            {
                var conf = MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistShop>()["id"][cellConfig[4]];
                if (conf != null)
                {
                    CellItems.AddRange(conf.goodslist);
                }
            }

            if (cellConfig.Count >= 6)
            {
                NameId = cellConfig[5];
            }
        }

        public override void OnEnter(MistUnit unit)
        {
            if (unit is PlayerUnit player && MistBattleEnvironment.Instance.LocalPlayerId == player.PlayerId)
            {
                EventManager.Dispatch(EventId.OnMistShowDynamicBtn, true, MistDynamicBtnType.Cell, EnumGridType.EgtShop, this);
            }
        }

        public override void OnExist(MistUnit unit)
        {
            if (unit is PlayerUnit player && MistBattleEnvironment.Instance.LocalPlayerId == player.PlayerId)
            {
                EventManager.Dispatch(EventId.OnMistShowDynamicBtn, false, MistDynamicBtnType.Cell, EnumGridType.EgtShop, this);
            }
        }
    }
}
