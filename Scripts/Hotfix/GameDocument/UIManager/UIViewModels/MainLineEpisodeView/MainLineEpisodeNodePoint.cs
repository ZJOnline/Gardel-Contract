using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System;

namespace ETHotfix
{
    public class MainLineEpisodeNodePoint : UIControllerBase
    {
        [UIFieldInit("PassedFlag")]
        public UnityEngine.GameObject PassedFlag;
        [UIFieldInit("Icon")]
        public CImage Icon;
        [UIFieldInit("Name")]
        public TextEx Name;
        [UIFieldInit("Button")]
        public SimpleRaycast Button_SimpleRaycast;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("LockGo")]
        public UnityEngine.GameObject LockGo;
        [UIFieldInit("Name2")]
        public TextEx Name2;




        public Action<MainLineEpisodeNodeConfig> ClickAction;

        private MainLineEpisodeNodeConfig mainLineEpisodeNodeConfig;
        private EpisodeInfo episodeInfo;
        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(()=> 
            {
                ClickAction?.Invoke(mainLineEpisodeNodeConfig);
            });
        }
        public void SetData(EpisodeInfo info, MainLineEpisodeNodeConfig nodeConfig)
        {
            episodeInfo = info;
            mainLineEpisodeNodeConfig = nodeConfig;
            Init();
        }

        private void Init()
        {
            Button_ButtonEx.gameObject.SetActive(mainLineEpisodeNodeConfig.id == episodeInfo.CurEpisodeNodeId);
            Name.text = GameDocument.Instance.StrLib[mainLineEpisodeNodeConfig.showname];
            Name2.text = $"{episodeInfo.EpisodeId}-{episodeInfo.MainLineEpisodeConfig.episondenodeid.IndexOf(mainLineEpisodeNodeConfig.id)+1}";
            Icon.SetSprite(mainLineEpisodeNodeConfig.showimage, true);
            PassedFlag.gameObject.SetActive(mainLineEpisodeNodeConfig.id < episodeInfo.CurEpisodeNodeId || episodeInfo.isFinish);
            LockGo.gameObject.SetActive(mainLineEpisodeNodeConfig.id > episodeInfo.CurEpisodeNodeId);

        }

        public void Refresh(EpisodeInfo info)
        {
            episodeInfo = info;
            Init();
        }
    }
}
