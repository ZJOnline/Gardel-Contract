using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class ExchangeItem_PetFragment : ExchangeItem, IExchangeFilter_ID
    {
        public override RewardTypeEnum ItemType => RewardTypeEnum.RtePetFragment;
        public override long ItemCount => FragmentObj.petDebrisProto.Number;

        public PetDebrisInfo FragmentObj { get; private set; }

        private int m_id;
        public int ID
        {
            get { return FragmentObj != null ? FragmentObj.petDebrisConfig.id : m_id; }
            set { m_id = value; }
        }

        public ExchangeItem_PetFragment(PetDebrisInfo fragmentObj)
        {
            FragmentObj = fragmentObj;
            FragmentObj.OnPetFragmentCountChanged += FragmentObj_OnPetFragmentCountChanged;
        }

        public override void Dispose()
        {
            FragmentObj.OnPetFragmentCountChanged -= FragmentObj_OnPetFragmentCountChanged;
            FragmentObj = null;
        }

        private void FragmentObj_OnPetFragmentCountChanged()
        {
            RaiseItemCountChange();
        }
    }
}
