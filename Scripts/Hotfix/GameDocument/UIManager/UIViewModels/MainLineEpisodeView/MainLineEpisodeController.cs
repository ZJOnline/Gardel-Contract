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
    public class MainLineEpisodeController : UIControllerBase
    {
        [UIFieldInit("Item")]
        public List<ETHotfix.MainLineEpisodeItemOne> Item_MainLineEpisodeItemOne;
        [UIFieldInit("Item")]
        public List<ButtonEx> Item_ButtonEx;
        [UIFieldInit("Item")]
        public List<SimpleRaycast> Item_SimpleRaycast;
        [UIFieldInit("Right")]
        public ETHotfix.MainLineEpisodeSelectItem Right;

        public Action<EpisodeInfo> ClickGoAction;
        public void SetData(List<EpisodeInfo> data,int selectId)
        {
            bool find = false;
            for (int i = 0; i < Item_MainLineEpisodeItemOne.Count; i++)
            {
                Item_MainLineEpisodeItemOne[i].gameObject.SetActive(i < data.Count);
                if (i < data.Count)
                {
                    Item_MainLineEpisodeItemOne[i].SetData(data[i]);
                    if (data[i].EpisodeId== selectId)
                    {
                        Item_MainLineEpisodeItemOne[i].Item_ButtonEx.onClick.Invoke();
                        find = true;
                    }
                }
            }
            if (find==false)
            {
                Item_MainLineEpisodeItemOne[0].Item_ButtonEx.onClick.Invoke();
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
