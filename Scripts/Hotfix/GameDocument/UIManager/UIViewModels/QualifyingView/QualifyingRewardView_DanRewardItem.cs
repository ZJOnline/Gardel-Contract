using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    public class QualifyingRewardView_DanRewardItem : UIControllerBase
    {
        [UIFieldInit("Current")]
        public CImage Current;
        [UIFieldInit("DanText")]
        public UnityEngine.UI.Text DanText_Text;
        [UIFieldInit("DanText")]
        public UnityEngine.UI.Outline DanText_Outline;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.GridLayoutGroup RewardGrid_GridLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("DanImage")]
        public CImage DanImage;

        QualifyingManager mgr;
        private MatchArenaDanConfig data;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.QualifyingManager;
        }

        protected override void OnShow()
        {
        }
        
        public void SetData(MatchArenaDanConfig data)
        {
            this.data = data;
            Current.gameObject.SetActiveEx(mgr.MatchArenaInfo.Dan == data.id);
            
            var danCfg = LogicConfigManager.Instance.MatchArenaDanConfig_id[data.id];
            DanText_Text.text =  GameDocument.Instance.StrLib[danCfg.danname];
            DanImage.SetSprite(UISpriteLoader.QualifyingView._common_huizhang_1.Replace("_1", "_" + danCfg.id));

            List<RewardView> rewards = new List<RewardView>();
            foreach (var rewardCfg in data.danrewards)
            {
                RewardView rw = new RewardView(rewardCfg);
                rewards.Add(rw);
            }
            
            RewardGrid_UIControlPool.UpdateList<RewardView,CommItem>(rewards);
            // data.danrewards
        }
    }
}
