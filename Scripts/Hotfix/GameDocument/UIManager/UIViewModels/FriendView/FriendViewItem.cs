using ETHotfix.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class FriendViewItem : UIControllerBase, ILoopListItem<FriendInfo>
    {
        [UIFieldInit("Vip")]
        public Text VipText;

        [UIFieldInit("name")]
        public Text NameText;

        [UIFieldInit("BattlePower")]
        public Text BattlePower;

        [UIFieldInit("Reddot")]
        public GameObject Reddot;

        [UIFieldInit("lv")]
        public Text lv;

        [UIFieldInit("status")]
        public Text status;

        [UIFieldInit("statusImg")]
        public Image statusImg;

        [UIFieldInit("Avatar")]
        public AvatarController Avatar;

        [UIFieldInit("PointBtn")]
        public ButtonEx PointBtn;

        [UIFieldInit("PointImg")]
        public Image PointImg;

        [UIFieldInit("PointStatus")]
        public Image PointStatus;

        [UIFieldInit("FriendItem")]
        public Button FriendItem;

        [UIFieldInit("Select")]
        public Image SelectImage;

        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;

        [UIFieldInit("TitleIdentifyControl")]
        public ETHotfix.TitleIdentifyControl TitleIdentifyControl;
        [UIFieldInit("LvImage")]
        public UnityEngine.UI.Image LvImage_Image;
        [UIFieldInit("LvImage")]
        public UnityEngine.UI.LayoutElement LvImage_LayoutElement;



        public FriendInfo CurInfo;

        public Action<FriendViewItem> ClickAction;

        public Action<FriendViewItem> ClickHeadAction;

        public Action<string, int> ClickyouAction;
        private int PointtipId;
        protected override void OnAwake()
        {
            FriendItem.onClick.Add(() =>
            {
                ClickAction?.Invoke(this);
            });

            Avatar.OnClick += () =>
            {
                ClickHeadAction?.Invoke(this);
            };

            PointBtn.onClick.Add(() =>
            {
                ClickyouAction?.Invoke(CurInfo.BaseInfo.PlayerIdx, PointtipId);
            });
        }

        public void SetData(FriendInfo info)
        {
            if (info != null)
            {
                PointtipId = 0;
                comRedPoint.SetPoint(RedTreeNodeName.FRIENDMESSAGE_LEAF, info.BaseInfo.PlayerIdx);
                CurInfo = info;
                NameText.text = info.BaseInfo.PlayerName;
                TitleIdentifyControl.SetTitle(info.BaseInfo.TitleId);
                BattlePower.text = info.BaseInfo.FightingCapacity.ToKMString();
                lv.text = $"{info.BaseInfo.PlayerLv}";
                VipText.text = $"{info.BaseInfo.VIPLv}";
                //status.text = info.BaseInfo.OnlineStatus ? GameDocument.Instance.StrLib[812] : GameDocument.Instance.StrLib[813];
                statusImg.gameObject.SetActive(!info.BaseInfo.OnlineStatus);
                Avatar.SetData(info.BaseInfo.AvatarBorder, info.BaseInfo.AvatarId, info.BaseInfo.AvatarBorderRank);
                Avatar.ResumeGray();
                Avatar.BorderImage.color = new Color(1, 1, 1, 1);
                LvImage_Image.canvasRenderer.SetAlpha(1);
                lv.canvasRenderer.SetAlpha(1);
                if (!info.BaseInfo.OnlineStatus)
                {
                    Avatar.SetGray();
                    Avatar.BorderImage.color = new Color(0, 0, 0, 0.5f);
                    LvImage_Image.canvasRenderer.SetAlpha(0.5f);
                    lv.canvasRenderer.SetAlpha(0.5f);
                }
                //Reddot.gameObject.SetActive(info.isReadMessage == false);
                if (info.RecvPoint == false &&
                    info.SendPoint == false)
                {
                    PointStatus.gameObject.SetActive(false);
                    PointBtn.interactable = false;
                    PointImg.SetUIGray();
                }
                else
                {
                    PointStatus.gameObject.SetActive(true);
                    if (info.RecvPoint && info.SendPoint)
                    {
                        PointStatus.SetSprite(UISpriteLoader.FriendView._hylb_icon_huizeng);
                        PointtipId = 73;
                    }
                    else if (info.RecvPoint)
                    {
                        PointStatus.SetSprite(UISpriteLoader.FriendView._hylb_icon_kezengsong);
                        PointtipId = 72;
                    }
                    else
                    {
                        PointStatus.SetSprite(UISpriteLoader.FriendView._hylb_icon_kelingqu);
                        PointtipId = 71;
                    }
                    PointBtn.interactable = true;
                    PointImg.Recovery();
                }
            }
        }
        public void Select(FriendInfo item)
        {
            var shouldSelect = CurInfo == item;
            SelectImage.gameObject.SetActive(shouldSelect);
            if (shouldSelect)
            {
                ClickAction?.Invoke(this);
            }
        }
    }
}

