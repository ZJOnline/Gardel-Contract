using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ResonanceView", EnumUIType.Window)]
    public partial class ResonanceView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        public void SetData(List<PetTeamResonance> ResonanceDic)
        {
            NoItemTip.gameObject.SetActive(ResonanceDic.Count==0);
            Node.gameObject.SetActive(ResonanceDic.Count > 0);
            if (ResonanceDic != null)
            {
                LoopListScrollView_LoopListView.UpdateList<PetTeamResonance, ActivatedResonanceItem>(this, ResonanceDic);
            }
        }
    }
}
