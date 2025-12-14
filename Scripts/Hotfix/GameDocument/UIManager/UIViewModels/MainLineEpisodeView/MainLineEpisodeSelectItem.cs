using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MainLineEpisodeSelectItem : UIControllerBase
    {
        [UIFieldInit("Title")]
        public GameClass.UI.LocalizationText Title;
        [UIFieldInit("Desc")]
        public GameClass.UI.LocalizationTextEx Desc;
        [UIFieldInit("Btn_Go")]
        public CImage Btn_Go_Image;
        [UIFieldInit("Btn_Go")]
        public ButtonEx Btn_Go_ButtonEx;
        [UIFieldInit("GridReward")]
        public UnityEngine.UI.HorizontalLayoutGroup GridReward_HorizontalLayoutGroup;
        [UIFieldInit("GridReward")]
        public UnityEngine.UI.ContentSizeFitter GridReward_ContentSizeFitter;
        [UIFieldInit("GridReward")]
        public ETHotfix.UIControlPool GridReward_UIControlPool;
        [UIFieldInit("Btn_PlotReview")]
        public CImage Btn_PlotReview_Image;
        [UIFieldInit("Btn_PlotReview")]
        public ButtonEx Btn_PlotReview_ButtonEx;



        public Action<EpisodeInfo> ClickGoAction;

        private EpisodeInfo episodeInfo;
        protected override void OnAwake()
        {
            Btn_Go_ButtonEx.onClick.Add(() =>
            {
                ClickGoAction?.Invoke(episodeInfo);
            });
            Btn_PlotReview_ButtonEx.onClick.Add(() =>
            {
                if (episodeInfo != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<MainLineEpisodePlotReView>().SetData(episodeInfo);
                }
            });
        }

        public void SetData(EpisodeInfo info)
        {
            episodeInfo = info;
            Title.text = GameDocument.Instance.StrLib[info.MainLineEpisodeConfig.name];
            Desc.text = GameDocument.Instance.StrLib[info.MainLineEpisodeConfig.desc];
            Desc.rectTransform.anchoredPosition = Vector2.zero;
            Btn_Go_ButtonEx.gameObject.SetActive(info.isLock == false &&
                info.isFinish == false);
            Btn_PlotReview_ButtonEx.gameObject.SetActive(info.isFinish);
            List<List<int>> a = new List<List<int>>();
            var nodelist = episodeInfo.MainLineEpisodeConfig.episondenodeid;
            for (int i = 0; i < nodelist.Count; i++)
            {
               var NodeConfig= GameDocument.Instance.MainLineEpisodeManager.GetConfigByEpisodeNodeConfigId(nodelist[i]);
                if (NodeConfig!=null)
                {
                    ResUtil.AddRess(a, NodeConfig.showreward);
                }
            }
            GridReward_UIControlPool.UpdateList<List<int>, CommItem>(a);
        }
    }
}
