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
    public class FriendApplyItem : UIControllerBase, ILoopListItem<FriendBaseInfo>
    {
        [UIFieldInit("Vip")]
        public Text VipText;

        [UIFieldInit("Name")]
        public Text NameText;

        [UIFieldInit("BattlePower")]
        public Text BattlePower;

        [UIFieldInit("lv")]
        public Text lv;

        [UIFieldInit("Avatar")]
        public AvatarController Avatar;


        [UIFieldInit("icon")]
        public Button iconbtn;

        [UIFieldInit("yesBtn")]
        public Button yesBtn;

        [UIFieldInit("noBtn")]
        public Button noBtn;

        [UIFieldInit("addBtn")]
        public Button addBtn;

        [UIFieldInit("Tips")]
        public GameObject Tips;

        [UIFieldInit("statusImg")]
        public GameObject statusImg;
        [UIFieldInit("LvImage")]
        public UnityEngine.UI.Image LvImage_Image;
        [UIFieldInit("LvImage")]
        public UnityEngine.UI.LayoutElement LvImage_LayoutElement;
        [UIFieldInit("RoleNewTitleItem")]
        public ETHotfix.RoleNewTitleItem RoleNewTitleItem_RoleNewTitleItem;


        public FriendBaseInfo CurInfo;

        public Action<FriendBaseInfo, bool> action;

        public Action<FriendBaseInfo> addAction;
        public Action<FriendBaseInfo> ClickRoleAction;
        protected override void OnAwake()
        {
            yesBtn?.onClick.Add(() => action?.Invoke(CurInfo, true));
            noBtn?.onClick.Add(() => action?.Invoke(CurInfo, false));
            addBtn?.onClick.Add(() => addAction?.Invoke(CurInfo));
            iconbtn?.onClick.Add(() => ClickRoleAction?.Invoke(CurInfo));
            Avatar.OnClick += () => ClickRoleAction?.Invoke(CurInfo);
        }

        public void SetData(FriendBaseInfo data)
        {
            if (data != null)
            {
                CurInfo = data;
                NameText.text = data.PlayerName;
                //status.text = data.OnlineStatus ? GameDocument.Instance.StrLib[812] : GameDocument.Instance.StrLib[813];
                statusImg.gameObject.SetActive(data.OnlineStatus == false);
                BattlePower.text = data.FightingCapacity.ToKMString();
                lv.text = CommonTools.GetLvlString(data.PlayerLv);
                VipText.text = $"VIP{data.VIPLv}";
                Avatar.SetData(data.AvatarBorder, data.AvatarId, data.AvatarBorderRank);
                Avatar.ResumeGray();
                Avatar.BorderImage.color = new Color(1, 1, 1, 1);
                LvImage_Image.canvasRenderer.SetAlpha(1);
                lv.canvasRenderer.SetAlpha(1);
                RoleNewTitleItem_RoleNewTitleItem.SetTitleId(data.NewTitleId);
                if (data.OnlineStatus == false)
                {
                    Avatar.SetGray();
                    Avatar.BorderImage.color = new Color(0, 0, 0, 0.5f);
                    LvImage_Image.canvasRenderer.SetAlpha(0.5f);
                    lv.canvasRenderer.SetAlpha(0.5f);
                }

                if (addBtn != null)
                {
                    var Friendinfo = GameDocument.Instance.FriendManager.FindFriendByIdx(data.PlayerIdx);
                    if (Tips != null)
                    {
                        Tips.SetActive(Friendinfo != null);
                    }

                    addBtn.enabled = !data.SendAddFriend && Friendinfo == null;
                    if (addBtn.enabled == false)
                    {
                        addBtn.GetComponent<Image>().SetUIGray();
                    }
                    else
                    {
                        addBtn.GetComponent<Image>().Recovery();
                    }

                    addBtn.gameObject.transform.parent.gameObject.SetActive(Friendinfo == null);

                }
            }
        }
    }
}

