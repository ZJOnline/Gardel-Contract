using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("BondageInfoView", EnumUIType.Window)]
    public partial class BondageInfoView : UIViewModelBase
    {
        protected override void OnShow()
        {
            Btn_Close.onClick.Add(() => { Hide(); });  
        }
        protected override void OnClickMask()
        {
            Hide();
        }

        public void SetData(IDictionary<PetType, int> bondData)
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
        }
    }
}
