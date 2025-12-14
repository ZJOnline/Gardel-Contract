using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using Excel;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ActivatedEffectView", EnumUIType.Window)]
    public partial class ActivatedEffectView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
        }

        public void SetData(IDictionary<PetType, int> bondData, List<PetTeamResonance> ResonanceDic)
        {
            int index = 0;
            foreach (int i in Enum.GetValues(typeof(PetType)))
            {
                PetType petType = (PetType)i;
                if ((PetType)i != PetType.All)
                {
                    if (bondData.ContainsKey(petType))
                    {
                        if (index < BondControllerInfoItem.Count)
                        {
                            BondControllerInfoItem[index].SetData(petType, bondData[petType]);
                            index++;
                        }
                    }
                    else
                    {
                        if (index < BondControllerInfoItem.Count)
                        {
                            BondControllerInfoItem[index].SetData(petType, 0);
                            index++;
                        }

                    }
                }
            }
            if (ResonanceDic!=null)
            {
                LoopListScrollView_LoopListView.UpdateList<PetTeamResonance, ActivatedResonanceItem>(this, ResonanceDic);
            }
        }

    }

}
