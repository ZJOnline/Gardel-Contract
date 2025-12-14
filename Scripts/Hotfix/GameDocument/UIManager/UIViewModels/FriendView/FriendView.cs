using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using UnityEngine.UI;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("FriendView", EnumUIType.Window)]
    public partial class FriendView : UIViewModelBase
    {
        private FriendManager friendManager;
        private FriendViewItem _preSelectFriendViewItem;
        private FriendInfo _selectedFriend;
        private FriendInfo SelectedFriend
        {
            set
            {
                _selectedFriend = value;
                SelectFriend(_selectedFriend);
            }
            get { return _selectedFriend; }
        }

        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());
            ListToggle_Toggle.onValueChanged.Add(isOn =>
            {
                if (isOn)
                {
                    OnToggleValueChanged(ListToggle_Toggle);
                }
            });
            AppToggle_Toggle.onValueChanged.Add(isOn =>
            {
                if (isOn)
                {
                    OnToggleValueChanged(AppToggle_Toggle);
                }
            });
            RecommToggle_Toggle.onValueChanged.Add(isOn =>
            {
                if (isOn)
                {
                    OnToggleValueChanged(RecommToggle_Toggle);
                }
            });
            Receiveadd_ButtonEx.onClick.Add(() => { friendManager.ClaimAndSendPoint(); });
        }

        private void OnToggleValueChanged(Toggle toggle)
        {
            if (toggle == ListToggle_Toggle)
            {
                Empty_NoItemTip.gameObject.SetActive(friendManager.Friends.Count == 0);
                FriendList.SetActive(friendManager.Friends.Count > 0);
            }
            else
            {
                Empty_NoItemTip.gameObject.SetActive(false);
                FriendList.SetActive(false);
            }
            Application.gameObject.SetActive(toggle == AppToggle_Toggle);
            Recommend.gameObject.SetActive(toggle == RecommToggle_Toggle);
            ListToggleLabel.gameObject.SetActive(toggle != ListToggle_Toggle);
            AppToggleLabel.gameObject.SetActive(toggle != AppToggle_Toggle);
            RecommToggleLabel.gameObject.SetActive(toggle != RecommToggle_Toggle);
        }

        protected override void OnShow()
        {
            friendManager = GameDocument.Instance.FriendManager;
            friendManager.GetFriendPointDailyCount();
            friendManager.OnFriendUpdate += FriendManager_OnFriendUpdate;
            friendManager.OnFriendStateUpdate += FriendManager_OnFriendStateUpdate;
            friendManager.OnFriendPointUpdate += FriendManager_OnFriendPointUpdate;
            GameDocument.Instance.ChatManager.OnFriendMessageUpdate += ChatManager_OnFriendMessageUpdate;

            FriendManager_OnFriendUpdate(false);
            OnToggleValueChanged(ListToggle_Toggle);
            ListToggle_Toggle.isOn = true;
        }

        private void FriendManager_OnFriendPointUpdate()
        {
            PointUpdate();
        }

        private void FriendManager_OnFriendStateUpdate()
        {
            ScrollView_LoopListView.RefreshAllShownItem();

        }

        private void ChatManager_OnFriendMessageUpdate(string idx)
        {
            FriendManager_OnFriendUpdate(false);
        }

        protected override void OnHide()
        {
            friendManager.OnFriendUpdate -= FriendManager_OnFriendUpdate;
            friendManager.OnFriendStateUpdate -= FriendManager_OnFriendStateUpdate;
            friendManager.OnFriendPointUpdate -= FriendManager_OnFriendPointUpdate;
            GameDocument.Instance.ChatManager.OnFriendMessageUpdate -= ChatManager_OnFriendMessageUpdate;
          
        }
        private void FriendManager_OnFriendUpdate(bool delete)
        {
            Receiveadd_ButtonEx.interactable = false;
            NoSelectItemTip.gameObject.SetActive(false);
            foreach (var item in GameDocument.Instance.FriendManager.Friends)
            {
                if (item.RecvPoint ||
                    item.SendPoint)
                {
                    Receiveadd_ButtonEx.interactable = true;
                    break;
                }
            }
            OnToggleValueChanged(ListToggle_Toggle);
            ListToggle_Toggle.isOn = true;
            Empty_NoItemTip.gameObject.SetActive(friendManager.Friends.Count == 0);
            FriendList.gameObject.SetActive(friendManager.Friends.Count > 0);
            
            var flag = friendManager.Friends.Count >= GameDocument.Instance.PlayerManager.VipAddition.friendlimit;
            FriendNum_Text.text = $"({ friendManager.Friends.Count.ColorByLack(flag)}/{GameDocument.Instance.PlayerManager.VipAddition.friendlimit})";
            var friends = friendManager.Friends.OrderByDescending(s => (s.isReadMessage == false ? 1000 : 0) + (s.BaseInfo.OnlineStatus ? 100 : 0) + (1 - 1 / (s.BaseInfo.Time * 1.0)) * 10 + (1 - 1 / (s.LastOnlineTime * 1.0))).ToList();
            if (SelectedFriend == null)
            {
                SelectedFriend = null;
                if (friendManager.Friends.Count != 0)
                {
                    NoSelectItemTip.gameObject.SetActive(true);
                }
            }
            else
            {
                var friend = friendManager.FindFriendByIdx(SelectedFriend.BaseInfo.PlayerIdx);
                if (friend == null)
                {
                    SelectedFriend = null;// SelectedFriend = friendManager.Friends.Count > 0 ? friendManager.Friends[0] : null;
                    if (friendManager.Friends.Count != 0)
                    {
                        NoSelectItemTip.gameObject.SetActive(true);
                    }
                }
                else
                {
                    SelectedFriend = friend;
                }
            }

            //if (friends.Count>0&& friends[0].isReadMessage==false)
            //{
            //    SelectedFriend = friends[0];
            //}
            bool resetPos = delete ? false : true;
            ScrollView_LoopListView.UpdateList<FriendInfo, FriendViewItem>(this, friends, (item) =>
             {
                 item.ClickAction = ItemClickAction;
                 item.ClickHeadAction = ItemClickHeadAction;
                 item.ClickyouAction = ItemClickAction;
                 item.Select(_selectedFriend);
             }, resetPos);

            PointUpdate();
        }
        private void ItemClickAction(string item, int pointId)
        {
            GameDocument.Instance.FriendManager.FriendShipPoint(item, () => { if (pointId != 0) TipsView.ShowTipsView(GameDocument.Instance.StrLib[pointId]); });

        }

        private void PointUpdate()
        {
            var flag = friendManager.PointNum >= GameDocument.Instance.PlayerManager.VipAddition.frienditemgainlimit;
            PointNum.text = $"({ friendManager.PointNum.ColorByLack(flag)}/{GameDocument.Instance.PlayerManager.VipAddition.frienditemgainlimit})";
        }

        private void ItemClickAction(FriendViewItem item)
        {
            if (SelectedFriend == null)
            {
                SelectedFriend = item.CurInfo;
                item.Select(SelectedFriend);
            }
            if (_preSelectFriendViewItem != null && SelectedFriend != item.CurInfo)
            {
                SelectedFriend = item.CurInfo;
                _preSelectFriendViewItem.Select(SelectedFriend);
                item.Select(SelectedFriend);
            }
            _preSelectFriendViewItem = item;

        }
        private void ItemClickHeadAction(FriendViewItem item)
        {
            GameDocument.Instance.PlayerManager.QueryPlayerInfo(item.CurInfo.BaseInfo.PlayerIdx, (baseInfo) =>
            {
                var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                view.SetInfo(baseInfo);
            });
        }

        private void SelectFriend(FriendInfo friend)
        {
            ChatGo.gameObject.SetActive(friend != null);
            NoSelectItemTip.gameObject.SetActive(false);
            if (friend != null)
            {
                ChatGo.SetFrinedInfo(friend);
            }
        }
    }


}
