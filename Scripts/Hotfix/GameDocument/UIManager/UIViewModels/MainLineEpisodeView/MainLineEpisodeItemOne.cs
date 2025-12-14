using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MainLineEpisodeItemOne : UIControllerBase
    {
        [UIFieldInit("Item")]
        public ButtonEx Item_ButtonEx;
        [UIFieldInit("Item")]
        public SimpleRaycast Item_SimpleRaycast;
        [UIFieldInit("Res")]
        public CImage Res;
        [UIFieldInit("New")]
        public CImage New;
        [UIFieldInit("FinishNode")]
        public UnityEngine.GameObject FinishNode;
        [UIFieldInit("LockGo")]
        public UnityEngine.GameObject LockGo;
        [UIFieldInit("Select")]
        public CImage Select;
        [UIFieldInit("chapterName")]
        public GameClass.UI.LocalizationText chapterName;
        [UIFieldInit("LockTip")]
        public GameClass.UI.LocalizationTextEx LockTip_LocalizationText;
        [UIFieldInit("LockTip")]
        public UnityEngine.UI.ContentSizeFitter LockTip_ContentSizeFitter;

        public Action<MainLineEpisodeItemOne> Clickaction;

        public EpisodeInfo episodeInfo;
        protected override void OnAwake()
        {
            Item_ButtonEx.onClick.Add(() =>
            {
                Clickaction?.Invoke(this);
            });
        }

        protected override void OnShow()
        {
            statusChang();
        }


        private void statusChang()
        {
            if (episodeInfo != null)
            {
                New.gameObject.SetActive(episodeInfo.isNew);
                FinishNode.gameObject.SetActive(episodeInfo.isFinish);
            }
        }

        public void SetData(EpisodeInfo info)
        {
            episodeInfo = info;
            Res.SetSprite(info.MainLineEpisodeConfig.res);
            statusChang();
            LockGo.gameObject.SetActive(info.isLock);
            if (info.isLock)
            {
                var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(info.NeedPassMainLineNodeId);
                if (nodeConfig != null)
                {
                    LockTip_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[69], GameDocument.Instance.StrLib[nodeConfig.showname]);
                }
            }

            Select.gameObject.SetActive(false);

        }
        public void SetSelect(bool isSelect)
        {
            Select.gameObject.SetActive(isSelect);
        }
    }
}
