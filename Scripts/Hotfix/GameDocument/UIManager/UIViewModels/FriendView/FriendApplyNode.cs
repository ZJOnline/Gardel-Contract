using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class FriendApplyNode : UIControllerBase
    {
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;

        [UIFieldInit("allYes")]
        public Button allYes;

        [UIFieldInit("allNo")]
        public Button allNo;

        [UIFieldInit("ApplicationEmpty")]
        public GameObject ApplicationEmpty;

        [UIFieldInit("ApplicationBg")]
        public GameObject ApplicationBg;

        private FriendManager friendManager;
        protected override void OnAwake()
        {
            allNo.onClick.Add(() => { friendManager.OneKeyRespondAddFriend(false); });
            allYes.onClick.Add(() => { friendManager.OneKeyRespondAddFriend(true); });
        }

        protected override void OnShow()
        {
            friendManager = GameDocument.Instance.FriendManager;
            friendManager.OnFriendApplyUpdate += FriendManager_OnFriendApplyUpdate;
            FriendManager_OnFriendApplyUpdate();
        }

        private void FriendManager_OnFriendApplyUpdate()
        {
            ApplicationBg.gameObject.SetActive(friendManager.Friendsapply.Count > 0);
            ApplicationEmpty.gameObject.SetActive(friendManager.Friendsapply.Count == 0);
            ScrollView_LoopListView.UpdateList<FriendBaseInfo, FriendApplyItem>(this, friendManager.Friendsapply, (item) =>
              {
                  item.action = applyItemOnClick;
                  item.ClickRoleAction = OnClickRoleItem;
              });
        }
        private void OnClickRoleItem(FriendBaseInfo info)
        {
            if (info != null)
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(info.PlayerIdx, (baseInfo) =>
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                    view.SetInfo(baseInfo,true);
                });
            }

        }
        private void applyItemOnClick(FriendBaseInfo info, bool agree)
        {
            if (info != null)
            {
                var list = new List<string>();
                list.Add(info.PlayerIdx);
                friendManager.RespondAddFriend(agree, list);
            }
        }

        protected override void OnHide()
        {
            friendManager.OnFriendApplyUpdate -= FriendManager_OnFriendApplyUpdate;
        }
    }
}
