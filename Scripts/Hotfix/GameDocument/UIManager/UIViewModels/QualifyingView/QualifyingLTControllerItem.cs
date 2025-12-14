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
    public class QualifyingLTControllerItem : UIControllerBase, ILoopListItem<int>
    {

        [UIFieldInit("Grid")]
        public ETHotfix.UIControlPool Grid_UIControlPool;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.HorizontalLayoutGroup Grid_HorizontalLayoutGroup;
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text_Text;
        [UIFieldInit("Text")]
        public UnityEngine.UI.LayoutElement Text_LayoutElement;
        [UIFieldInit("Item")]
        public MaskItem Item;

        private int mStageId;
        protected override void OnAwake()
        {
            GameDocument.Instance.MatchArenaLTManager.StageInfoUpData += Updata;
            Item.OnEnterViewPort += MaskItem_OnEnterViewPort;
            Item.OnExitViewPort += MaskItem_OnExitViewPort;
        }

        protected override void OnDispose()
        {
            GameDocument.Instance.MatchArenaLTManager.StageInfoUpData -= Updata;
        }

        private void MaskItem_OnEnterViewPort()
        {
            Grid_UIControlPool.gameObject.SetActive(true);
        }

        private void MaskItem_OnExitViewPort()
        {
            Grid_UIControlPool.gameObject.SetActive(false);

        }

        private void Updata(int StageId)
        {
            if (StageId == 0 || StageId == mStageId)
            {
                SetData(mStageId);
            }
        }

        public void SetData(int iStageId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<MatchArenaDanConfig>()["id"][iStageId];
            Text_Text.text = conf != null ? GameDocument.Instance.StrLib[conf.danname] : string.Empty;
            mStageId = iStageId;
            List<MatchArenaLTOneInfo> matchArenaLTOneInfos;
            GameDocument.Instance.MatchArenaLTManager.StageDataDic.TryGetValue(iStageId, out matchArenaLTOneInfos);
            Grid_UIControlPool.UpdateList<MatchArenaLTOneInfo, QualifyingLTControllerInfoItem>(matchArenaLTOneInfos);
        }
    }
}
