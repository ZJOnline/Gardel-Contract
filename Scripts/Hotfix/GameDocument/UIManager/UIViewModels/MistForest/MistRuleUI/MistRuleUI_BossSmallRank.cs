using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_BossSmallRank : UIControllerBase
    {
        [UIFieldInit("RankGoBtn")]
        public CImage RankGoBtn_Image;
        [UIFieldInit("RankGoBtn")]
        public ButtonEx RankGoBtn_ButtonEx;
        [UIFieldInit("RankItem")]
        public List<ETHotfix.EnemyIntrusionViewRankItem> RankItem;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }
    }
}
