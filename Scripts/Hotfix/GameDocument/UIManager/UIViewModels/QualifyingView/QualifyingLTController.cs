using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    public class QualifyingLTController : UIControllerBase
    {
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;

        protected override void OnAwake()
        {
        }

        protected async override void OnShow()
        {
            GameDocument.Instance.MatchArenaLTManager.SendMatchArenaLTOpr(1);
               var info = await GameDocument.Instance.MatchArenaLTManager.ReqMatchArenaLTPanel();
            LoopListScrollView_LoopListView.UpdateList<int, QualifyingLTControllerItem>(this, info.Keys.ToList());
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MatchArenaLTManager.SendMatchArenaLTOpr(0);
        }
    }
}
