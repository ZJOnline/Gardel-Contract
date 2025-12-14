using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ETHotfix
{
    [UIViewModel("OfferRewardView", EnumUIType.Window)]
    public partial class OfferRewardView : UIViewModelBase
    {
        enum ToggleType
        {
            OFFERREWARD,
            RELEASETASK,
            RELEASE,
            NONE
        }
        OfferRewardManager manager => GameDocument.Instance.OfferRewardManager;

        ToggleType tType = ToggleType.NONE;
        List<OfferRewardData> list;

        protected override void OnAwake()
        {
            BackBtn.onClick.Add(() =>
            {
                manager.NeedCall = false;
                Hide();
            });
            ToggleReward.onValueChanged.Add(OnToggleChange);
            ToggleReleaseTask.onValueChanged.Add(OnToggleChange);
            ToggleReleased.onValueChanged.Add(OnToggleChange);
            //ButtonRelease_ButtonEx.onClick.Add(() =>
            //{
            //    //打开发布界面
            //    GameDocument.Instance.UIManager.ShowUI<OfferRewardReleaseView>();
            //});
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>() {
                new Dropdown.OptionData( GameDocument.Instance.StrLib[1810005]),
                new Dropdown.OptionData( string.Format(GameDocument.Instance.StrLib[1810006], 5.ToIntLanguage())),
                new Dropdown.OptionData( string.Format(GameDocument.Instance.StrLib[1810006], 4.ToIntLanguage())),
                new Dropdown.OptionData( string.Format(GameDocument.Instance.StrLib[1810006], 3.ToIntLanguage())),
                new Dropdown.OptionData( string.Format(GameDocument.Instance.StrLib[1810006], 2.ToIntLanguage())),
                new Dropdown.OptionData( string.Format(GameDocument.Instance.StrLib[1810006], 1.ToIntLanguage()))
            };
            Dropdown_Dropdown.options = options;
            Dropdown_Dropdown.onValueChanged.Add(OnDropChange);
        }

        protected override void OnShow()
        {
            manager.action_UpdateTask += OnUpdateTask;
            //consumeBar_ConsumeBar.SetRewardView(manager.GetAcceptConsume());
            Dropdown_Dropdown.value = manager.SelectStarIn;
            if (ToggleReward.isOn)
            {
                OnToggleChange(true);
            }
            else
            {
                ToggleReward.isOn = true;
            }
        }

        private void OnToggleChange(bool select)
        {
            if (!select) return;
            ToggleReward.graphic.gameObject.SetActive(ToggleReward.isOn);
            ToggleReleaseTask.graphic.gameObject.SetActive(ToggleReleaseTask.isOn);
            ToggleReleased.graphic.gameObject.SetActive(ToggleReleased.isOn);
            if (ToggleReward.isOn)
            {
                ChangeUI(ToggleType.OFFERREWARD);
            }
            else if (ToggleReleaseTask.isOn)
            {
                ChangeUI(ToggleType.RELEASETASK);
            }
            else
            {
                ChangeUI(ToggleType.RELEASE);
            }
        }

        private void OnDropChange(int index)
        {
            manager.ChangeStar(index);
        }

        private void ChangeUI(ToggleType type)
        {
            tType = type;
            ScrollRelease_LoopListView.gameObject.SetActive(type == ToggleType.OFFERREWARD);
            Dropdown_Dropdown.gameObject.SetActive(type == ToggleType.OFFERREWARD);
            ScrollReleaseTask_LoopListView.gameObject.SetActive(type == ToggleType.RELEASETASK);
            ScrollReleased_LoopListView.gameObject.SetActive(type == ToggleType.RELEASE);
            ShowScrollView();
        }

        private void ShowScrollView(bool repos = true)
        {
            if (tType == ToggleType.RELEASE)
            {
                list = manager.selfTasks;
                NoItem.gameObject.SetActive(list?.Count == 0);
                TextNoItem.text = GameDocument.Instance.StrLib[1810007];
                ScrollReleased_LoopListView.UpdateListLoadMore<OfferRewardData, ORItemReleased>(this, list, "LoadMoreItem", async (action) =>
                {
                    float startT = Time.time;
                    _ = await manager.Send_CS_OfferRewardRefresh(list[list.Count - 1].Id, 1);
                    if (Time.time - startT < 1f)
                    {
                        await Awaiters.Seconds(1 - (Time.time - startT));
                    }
                    list = manager.selfTasks;
                    action?.Invoke(list);
                }, RectTransform.Axis.Horizontal, repos);
            }
            else if (tType == ToggleType.RELEASETASK)
            {
                NoItem.gameObject.SetActive(false);
                var list = manager.GetReleaseConsume();
                ScrollReleaseTask_LoopListView.UpdateList<RewardView, ORItemReleaseTask>(this, list);
            }
            else
            {
                Dropdown_Dropdown.value = manager.SelectStarIn;
                list = manager.otherTasks;
                NoItem.gameObject.SetActive(list?.Count == 0);
                TextNoItem.text = GameDocument.Instance.StrLib[1810008];
                ScrollRelease_LoopListView.UpdateListLoadMore<OfferRewardData, ORItemRelease>(this, list, "LoadMoreItem", async (action) =>
                {
                    float startT = Time.time;
                    _ = await manager.Send_CS_OfferRewardRefresh(list[list.Count - 1].Id, 0);
                    if (Time.time - startT < 1f)
                    {
                        await Awaiters.Seconds(1 - (Time.time - startT));
                    }
                    list = manager.otherTasks;
                    action?.Invoke(list);
                }, RectTransform.Axis.Horizontal, repos);
            }
        }

        private void OnUpdateTask(bool self)
        {
            if ((self && tType == ToggleType.RELEASE) || (!self && tType == ToggleType.OFFERREWARD) || tType == ToggleType.RELEASETASK)
            {
                ShowScrollView(false);
            }
            //if(SelfRelease == self)
            //{
            //    ShowScrollView(false);
            //}
        }

        protected override void OnHide()
        {
            manager.action_UpdateTask -= OnUpdateTask;
        }
    }
}
