using ETModel.Proto;
using Excel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass
{
    public class ItemUnit : MistUnit
    {
        private MistItem m_config;
        public override string ColorName
        {
            get
            {
                if (m_config == null || m_config.itemname == 0)
                    return string.Empty;
                string name = MistBattleEnvironment.LocalStringGetter(m_config.itemname);
                string colorStr = MistBattleEnvironment.GetQualityColorStr(m_config.quality);
                return name.Colored(colorStr);
            }
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher is PlayerUnit player && player.IsLocalPlayer)
            {
                if (player.ItemBag.IsFull)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.ItemBagIsFull);
                    return false;
                }
                else
                    return true;
            }

            return false;
        }

        public int ItemId
        {
            get { return GetPropertyValueInt(MistUnitPropTypeEnum.MuptItemType); }
        }

        public ItemUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);

            m_config = MistBattleEnvironment.ExcelGetter.GetExcelData<MistItem>()["itemid"][(int)ItemId];
        }

        public override void Dismiss()
        {
            base.Dismiss();

            m_config = null;
        }
    }
}
