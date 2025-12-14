using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GPCommon;

namespace ETHotfix
{

    public class FriendRecommendNode : UIControllerBase
    {
        [UIFieldInit("ScrollView")]
        public SuperScrollView.LoopListView ScrollView_LoopListView;

        [UIFieldInit("AllYes")]
        public Button allYes;

        [UIFieldInit("change")]
        public Button allNo;

        [UIFieldInit("souBtn")]
        public Button souBtn;

        [UIFieldInit("souInputField")]
        public InputField souInputField;

        [UIFieldInit("changeTime")]
        public UnityEngine.UI.Text changeTime_Text;
        [UIFieldInit("changeTime")]
        public ETHotfix.RemainTimeCounter changeTime_RemainTimeCounter;
        [UIFieldInit("allYesTime")]
        public UnityEngine.UI.Text allYesTime_Text;
        [UIFieldInit("allYesTime")]
        public ETHotfix.RemainTimeCounter allYesTime_RemainTimeCounter;
        [UIFieldInit("changeText")]
        public GameClass.UI.LocalizationText changeText;
        [UIFieldInit("OneText")]
        public GameClass.UI.LocalizationText OneText;



        private FriendManager friendManager;
        private List<string> addFriendIdList;
        protected override void OnAwake()
        {
            allYes.onClick.Add(() =>
            {
                friendManager.OneKeyRecommendList(() =>
              {
                  GameDocument.Instance.FriendManager.OneKeyAddTime = CommonTools.ServerTime.AddMinutes(1);
                  ShowBtnTime();

              });
            });
            allNo.onClick.Add(() =>
            {
                friendManager.GetRecommendFriend(true, () =>
            {
                GameDocument.Instance.FriendManager.ChangeBatchTime = CommonTools.ServerTime.AddMinutes(1);
                ShowBtnTime();
            });
            });
            souBtn.onClick.Add(() =>
            {
                var str = souInputField.text;
                if (str.Length > 0)
                {
                    friendManager.FindFriendByStr(str);
                }
            });

            souInputField.onValueChanged.Add((s) =>
            {
                if (s.Equals(string.Empty))
                {
                    friendManager.GetRecommendFriend(true);
                }
            });
            addFriendIdList = new List<string>();
        }

        protected override void OnShow()
        {
            addFriendIdList.Clear();
            friendManager = GameDocument.Instance.FriendManager;
            friendManager.OnFriendRecommendUpdate += FriendManager_OnFriendRecommendUpdate;
            friendManager.GetRecommendFriend();
            FriendManager_OnFriendRecommendUpdate();
            ShowBtnTime();
        }

        GPCommon.Timer timer;
        GPCommon.Timer timer2;
        private void ShowBtnTime()
        {
            var timespan = GameDocument.Instance.FriendManager.ChangeBatchTime - CommonTools.ServerTime;
            Debug.Log($"{GameDocument.Instance.FriendManager.ChangeBatchTime }    {timespan}");
            var addtimespan = GameDocument.Instance.FriendManager.OneKeyAddTime - CommonTools.ServerTime;
            Debug.Log($"{GameDocument.Instance.FriendManager.OneKeyAddTime }    {addtimespan}");

            changeTime_RemainTimeCounter.gameObject.SetActive(timespan.TotalSeconds > 0 && timespan.TotalMinutes <= 1);
            changeText.gameObject.SetActive(timespan.TotalMinutes > 1 || timespan.TotalSeconds < 0);
            if (timespan.TotalMinutes > 1 || timespan.TotalSeconds < 0)
            {
                allNo.interactable = true;
            }
            else
            {
                if (timespan.TotalSeconds > 0)
                {
                    timer.TryKill();
                    allNo.interactable = false;
                    timer = GPCommon.Timer.DelayAction((float)timespan.TotalSeconds, () =>
                    {
                        allNo.interactable = true;
                        changeText.gameObject.SetActive(true);
                        changeTime_RemainTimeCounter.gameObject.SetActive(false);
                    });
                    changeTime_RemainTimeCounter.StartCount(timespan);
                }
            }

            allYesTime_RemainTimeCounter.gameObject.SetActive(addtimespan.TotalSeconds > 0 && addtimespan.TotalMinutes <= 1);
            OneText.gameObject.SetActive(addtimespan.TotalMinutes > 1 || addtimespan.TotalSeconds < 0);
            if (addtimespan.TotalMinutes > 1 || addtimespan.TotalSeconds < 0)
            {
                allYes.interactable = true;
            }
            else
            {
                if (addtimespan.TotalSeconds > 0)
                {
                    timer2.TryKill();
                    allYes.interactable = false;
                    timer2 = GPCommon.Timer.DelayAction((float)addtimespan.TotalSeconds, () =>
                    {
                        allYes.interactable = true;
                        OneText.gameObject.SetActive(true);
                        allYesTime_RemainTimeCounter.gameObject.SetActive(false);
                    });
                    allYesTime_RemainTimeCounter.StartCount(addtimespan);
                }
            }
        }


        private void FriendManager_OnFriendRecommendUpdate()
        {

            ScrollView_LoopListView.UpdateList<FriendBaseInfo, FriendApplyItem>(this, friendManager.FriendRecommend, (item) =>
             {
                 item.addAction = OnClickItemAdd;
                 item.ClickRoleAction = OnClickRoleItem;
             });
        }

        private void OnClickItemAdd(FriendBaseInfo info)
        {
            if (info != null)
            {
                var idxList = new List<string>();
                idxList.Add(info.PlayerIdx);
                friendManager.ApplyAddFriend(idxList, () =>
                 {
                     info.SendAddFriend = true;
                 });
            }

        }

        private void OnClickRoleItem(FriendBaseInfo info)
        {
            if (info != null)
            {
                GameDocument.Instance.PlayerManager.QueryPlayerInfo(info.PlayerIdx, (baseInfo) =>
                 {
                     var view = GameDocument.Instance.UIManager.ShowUI<OtherInfo>();
                     view.SetInfo(baseInfo);
                 });

            }

        }
        protected override void OnHide()
        {
            friendManager.OnFriendRecommendUpdate -= FriendManager_OnFriendRecommendUpdate;
            timer.TryKill();
            timer2.TryKill();
        }
    }

}
