using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;

namespace ETHotfix
{
    [UIViewModel("WiKiView", EnumUIType.Window)]
    public partial class WiKiView : UIViewModelBase
    {
        List<PetBattleWikiCfg> petBattleWikiCfgs;

        List<PetPowerWikiCfg>  petPowerWikiCfgs;
        protected override void OnAwake()
        {
           petBattleWikiCfgs= GameDocument.Instance.PlayerManager.PetBattleWikiCfg.ToList();
            petPowerWikiCfgs = GameDocument.Instance.PlayerManager.PetPowerWikiCfg.ToList();
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
         
            BattleScrollView_LoopListView.UpdateList<PetBattleWikiCfg, WikiViewBattleItem>(this, petBattleWikiCfgs);

            PowerScrollView_LoopListView.UpdateList<PetPowerWikiCfg,WikiViewPowerItem>(this, petPowerWikiCfgs);

        }
    }
}
