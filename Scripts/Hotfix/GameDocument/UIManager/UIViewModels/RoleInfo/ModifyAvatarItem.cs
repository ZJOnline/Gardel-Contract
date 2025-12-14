using ETHotfix.GameManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;

namespace ETHotfix
{
    public class ModifyAvatarItem : UIControllerBase, ILoopListItem<AvatarController.AvatarData>
    {
        [UIFieldInit("Avatar")]
        public AvatarController avatar;
        [UIFieldInit("Select")]
        public Image Select;
        [UIFieldInit("NoBorderTip")]
        public GameObject NoBorderTip;
        [UIFieldInit("LockedFlag")]
        public GameObject LockedFlag;
        [UIFieldInit("TimeNode")]
        public UnityEngine.UI.Image TimeNode_Image;
        [UIFieldInit("TimeNode")]
        public UnityEngine.UI.HorizontalLayoutGroup TimeNode_HorizontalLayoutGroup;
        [UIFieldInit("TimeNode")]
        public UnityEngine.UI.ContentSizeFitter TimeNode_ContentSizeFitter;
        [UIFieldInit("ExpireNode")]
        public UnityEngine.UI.Image ExpireNode;
        [UIFieldInit("RemainTimeCounter")]
        public UnityEngine.UI.Text RemainTimeCounter_Text;
        [UIFieldInit("RemainTimeCounter")]
        public ETHotfix.RemainTimeCounter RemainTimeCounter_RemainTimeCounter;


        public Action<ModifyAvatarItem> action;
        public int AvatarId;
        public int BorderId;
        protected override void OnAwake()
        {
            avatar.OnClick += () =>
            {
                if (LockedFlag != null && LockedFlag.activeSelf)
                {
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HeadBorder>()["id"][BorderId];
                    if (conf != null)
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[conf.unlockadditiontip]);
                    }
                }
                else
                {
                    action?.Invoke(this);
                }
            };
        }

        public void SetData(AvatarController.AvatarData data)
        {
            BorderId = data.BorderId;
            AvatarId = data.AvatarId;
            var player = GameDocument.Instance.PlayerManager;
            avatar.SetData(BorderId, AvatarId, data.RankIndex);
            TimeNode_Image.gameObject.SetActive(false);
            ExpireNode.gameObject.SetActive(false);
            NoBorderTip?.SetActive(BorderId == 0 && AvatarId == 0);
            if (LockedFlag != null)
            {
                if (BorderId == 0)
                {
                    LockedFlag.SetActive(false);
                }
                else
                {
                    var Owned = GameDocument.Instance.PlayerManager.IsSelfOwnedBorder(BorderId);
                    LockedFlag.SetActive(Owned == null);
                    if (Owned != null)
                    {
                        var timeSpan = CommonTools.TimestampToDateTime(Owned.ExpireTime) - CommonTools.ServerTime;
                        TimeNode_Image.gameObject.SetActive(timeSpan.TotalSeconds > 0);
                        if (timeSpan.TotalSeconds > 0)
                        {

                            RemainTimeCounter_RemainTimeCounter.StartCount(timeSpan);
                        }
                        else
                        {
                            var config = GameDocument.Instance.PlayerManager.FindheadBorderConfig(BorderId);
                            ExpireNode.gameObject.SetActive(config != null && config.expiretime != -1);
                        }
                    }
                    else
                    {
                        var config = GameDocument.Instance.PlayerManager.FindheadBorderConfig(BorderId);
                        ExpireNode.gameObject.SetActive(config != null && config.expiretime != -1);
                    }
                }
            }

            avatar.gameObject.SetActive(data.validData);
        }
    }
}

