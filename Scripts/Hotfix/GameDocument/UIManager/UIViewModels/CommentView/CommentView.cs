using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using ETHotfix.GameManager;
using System;
using System.Linq;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("CommentView", EnumUIType.Window)]
    public partial class CommentView : UIViewModelBase
    {
        public List<CommentClientData> CommentList;
        private IntIntKey Curkey;
        public bool hot;

        private bool isHideInput;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            Btn_Send_ButtonEx.onClick.Add(() =>
            {
                var tips = TargetManager.GetLockTip(TargetView.Comment);
                if (string.Empty.Equals(tips))
                {
                    GameDocument.Instance.CommentManager.AddComment(hot ? SortTypeEnum.SteLikeCount : SortTypeEnum.SteTime, Curkey.key1, Curkey.key2, InputField_InputField.text, () =>
                    {
                        if (GameDocument.Instance.CommentManager.SelfCommnetsCount.ContainsKey(Curkey))
                        {
                            InputField_InputField.interactable = false;
                            InputField_InputField.text = GameDocument.Instance.CommentManager.SelfCommnetsCount[Curkey];
                            Btn_Send_ButtonEx.interactable = false;
                        }
                    });
                }
                else
                {
                    TipsView.ShowTipsView(tips);
                }
            });
            HotToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(HotToggle_Toggle);
                }

            });
            TimeToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    onValueChanged(TimeToggle_Toggle);
                }
            });

            InputField_InputField.onValueChanged.Add((input) =>
            {
                input = input.Replace(" ", "");    //去掉空格
                var count = input.GetStringWeight();
                if (count >= 100)
                {
                    InputField_InputField.characterLimit = input.Length;
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[87]);
                }
                else
                {  //在字节数小于限制时重现设置输入上限
                    InputField_InputField.characterLimit = 100;
                }
                InputField_InputField.text = input;
            });
        }
        protected override void OnShow()
        {
            GameDocument.Instance.CommentManager.OnCommentUpdate += CommentManager_OnCommentUpdate;

        }

        private void CommentManager_OnCommentUpdate(CommentTypeEnum typeEnum, bool addComment)
        {
            if (GameDocument.Instance.CommentManager.HotCommnets.ContainsKey(Curkey))
            {
                var list = GameDocument.Instance.CommentManager.HotCommnets[Curkey];
                if (hot == false && GameDocument.Instance.CommentManager.TimeCommnets.ContainsKey(Curkey))
                {
                    list = GameDocument.Instance.CommentManager.TimeCommnets[Curkey];
                }
                if (list != null)
                {
                    ScrollView_LoopListView.UpdateList<CommentClientData, CommentViewItem>(this, list, (item) =>
                    {
                        item.onValueChanged = likeIt;
                        item.ClickRoleAction = ItemClickHeadAction;
                        item.ReportAction = ReportClick;
                    }, false);
                    if (hot == false && addComment)
                    {
                        ScrollView_LoopListView.MovePanelToItemIndex(0, 0);
                    }
                    commentNum_Text.text = GameDocument.Instance.CommentManager.CommnetsCount[Curkey].ToString();
                    //Btn_Send_ButtonEx.interactable = true;
                    if (GameDocument.Instance.CommentManager.SelfCommnetsCount.ContainsKey(Curkey))
                    {
                        InputField_InputField.interactable = false;
                        InputField_InputField.text = GameDocument.Instance.CommentManager.SelfCommnetsCount[Curkey];
                        Btn_Send_ButtonEx.interactable = false;
                    }
                    else
                    {
                        var tips = TargetManager.GetLockTip(TargetView.Comment);
                        if (!string.Empty.Equals(tips))
                        {
                            InputField_InputField.interactable = false;
                            var unLock = CommonTools.GetUnlockTip(EnumFunction.Comment);
                            Placeholder.text = string.Format(GameDocument.Instance.StrLib[1080], unLock);
                            Btn_Send_ButtonEx.interactable = false;
                        }
                        else
                        {
                            InputField_InputField.interactable = true;
                            InputField_InputField.text = string.Empty;
                            Btn_Send_ButtonEx.interactable = true;
                            Placeholder.text = GameDocument.Instance.StrLib[87];
                        }
                    }
                }
            }
            InputNode.gameObject.SetActive(isHideInput == false);
        }

        private void ReportClick(CommentViewItem item)
        {
            GameDocument.Instance.UIManager.ShowUI<ReportView>().SetData(Curkey.key1, Curkey.key2, item.curData);
        }
        private void ItemClickHeadAction(CommentViewItem item)
        {
            if (item.curData.PlayerInfo.PlayerId.Equals(GameDocument.Instance.PlayerManager.PlayerId))
            {
                GameDocument.Instance.UIManager.ShowUI<RoleInfo>();
            }
            else
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(item.curData.PlayerInfo.PlayerId, (baseInfo) =>
                {
                    var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                    view.SetInfo(baseInfo);
                });
            }

        }
        private void likeIt(long commentId, Action action)
        {
            GameDocument.Instance.CommentManager.LikeComment(hot ? SortTypeEnum.SteLikeCount : SortTypeEnum.SteTime, Curkey.key1, Curkey.key2, commentId, action);
        }


        protected override void OnHide()
        {
            GameDocument.Instance.CommentManager.OnCommentUpdate -= CommentManager_OnCommentUpdate;
            GameDocument.Instance.CommentManager.CommentCount(Curkey.key1, Curkey.key2);
        }

        public void SetData(CommentTypeEnum commentType, int linkId, bool isHideInput = false)
        {
            this.isHideInput = isHideInput;
            Curkey = new IntIntKey() { key1 = commentType, key2 = linkId };
            HotToggle_Toggle.isOn = true;
            GameDocument.Instance.CommentManager.ClaimHotComment(commentType, linkId, false, null, SortTypeEnum.SteLikeCount);
            onValueChanged(HotToggle_Toggle);

            // CommentManager_OnCommentUpdate(commentType,false);
        }

        //public void SetData(List<CommentClientData> clientDatas)
        //{
        //    if (clientDatas != null)
        //    {
        //        CommentList = clientDatas;
        //    }
        //    else
        //    {
        //        CommentList = new List<CommentClientData>();
        //        for (int i = 0; i < 18; i++)
        //        {
        //            var s = "aaaaaa";
        //            for (int j = 0; j < i; j++)
        //            {
        //                s += "啊啊啊啊啊啊";
        //            }
        //            CommentList.Add(new CommentClientData() { AwesomeNum = i, CommentStr = s, AvatarRes = $"head_10{i:00}", isAwesome = false, Name = GameDocument.Instance.PlayerManager.RandomName(), time = DateTime.Now.Second + i });
        //        }
        //    }
        //    ScrollView_LoopListView.UpdateList<CommentClientData, CommentViewItem>(this, CommentList);
        //    commentNum_Text.text = CommentList.Count.ToString();

        //}
        void onValueChanged(Toggle toggle)
        {
            if (toggle == HotToggle_Toggle)
            {
                hot = true;
                CommentManager_OnCommentUpdate(Curkey.key1, false);
            }
            else
            {
                hot = false;
                if (!GameDocument.Instance.CommentManager.TimeCommnets.ContainsKey(Curkey) ||
                    GameDocument.Instance.CommentManager.reqTimeCommnetsTime.ContainsKey(Curkey) &&
                    (DateTime.Now - GameDocument.Instance.CommentManager.reqTimeCommnetsTime[Curkey]).TotalMinutes > CommentManager.ReqInterval)
                {

                    GameDocument.Instance.CommentManager.ClaimHotComment(Curkey.key1, Curkey.key2, false, null, SortTypeEnum.SteTime);
                }
                else
                {
                    CommentManager_OnCommentUpdate(Curkey.key1, false);
                }
            }
        }

        public void LoadMore(Action action)
        {
            SortTypeEnum sortType = SortTypeEnum.SteLikeCount;
            if (hot == false)
            {
                sortType = SortTypeEnum.SteTime;
            }
            GameDocument.Instance.CommentManager.ClaimHotComment(Curkey.key1, Curkey.key2, true, () =>
               {
                   action?.Invoke();
               }, sortType);
        }

        public bool isEnd()
        {
            if (hot == false)
            {
                var list = GameDocument.Instance.CommentManager.TimeCommnets[Curkey];
                return !(list.Count == GameDocument.Instance.CommentManager.CommnetsCount[Curkey]);
            }
            else
            {
                var list = GameDocument.Instance.CommentManager.HotCommnets[Curkey];
                return !(list.Count == GameDocument.Instance.CommentManager.CommnetsCount[Curkey]);
            }
        }
    }
}
