using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_TatgetMissonBtn : UIControllerBase
    {
        [UIFieldInit("root")]
        public CImage root_Image;
        [UIFieldInit("root")]
        public ButtonEx root_ButtonEx;


        protected override void OnAwake()
        {
            root_ButtonEx.onClick.Add(()=> 
            {
                // GameDocument.Instance.UIManager.ShowUI<MistTargetMisson>();
                GameDocument.Instance.UIManager.ShowUI<MistScoreReward>();
            });
        }

        protected override void OnShow()
        {
        }
    }
}
