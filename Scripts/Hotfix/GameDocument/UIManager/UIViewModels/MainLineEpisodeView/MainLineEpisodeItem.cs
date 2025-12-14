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
    public class MainLineEpisodeItem : UIControllerBase, ILoopListItem<List<EpisodeInfo>>
    {

        [UIFieldInit("Item")]
        public List<ETHotfix.MainLineEpisodeItemOne> Item_MainLineEpisodeItemOne;
        [UIFieldInit("Right")]
        public ETHotfix.MainLineEpisodeSelectItem Right;


        public Action<EpisodeInfo> ClickGoAction;
        public void SetData(List<EpisodeInfo> data)
        {
            for (int i = 0; i < Item_MainLineEpisodeItemOne.Count; i++)
            {
                Item_MainLineEpisodeItemOne[i].gameObject.SetActive(i < data.Count);
                if (i < data.Count)
                {
                    Item_MainLineEpisodeItemOne[i].SetData(data[i]);
                }
            }
            Item_MainLineEpisodeItemOne[0].Item_ButtonEx.onClick.Invoke();
        }

        public void OnSelect(int iEpisodeId)
        {
            for (int i = 0; i < Item_MainLineEpisodeItemOne.Count; i++)
            {
                if (Item_MainLineEpisodeItemOne[i].episodeInfo != null &&
                    Item_MainLineEpisodeItemOne[i].episodeInfo.EpisodeId == iEpisodeId)
                {
                    Item_MainLineEpisodeItemOne[0].Item_ButtonEx.onClick.Invoke();
                }
            }
        }

        private MainLineEpisodeItemOne mainLineEpisodeItemOne;
        protected override void OnAwake()
        {
            for (int i = 0; i < Item_MainLineEpisodeItemOne.Count; i++)
            {
                Item_MainLineEpisodeItemOne[i].Clickaction = (info) =>
                {
                    if (mainLineEpisodeItemOne != null)
                    {
                        mainLineEpisodeItemOne.SetSelect(false);
                    }
                    info.SetSelect(true);
                    mainLineEpisodeItemOne = info;
                    Right.SetData(info.episodeInfo);
                };
            }
            Right.ClickGoAction = ClickGo;
        }

        public void ClickGo(EpisodeInfo info)
        {
            ClickGoAction?.Invoke(info);
        }

    }
}
