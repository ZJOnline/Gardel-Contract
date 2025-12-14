using ETModel;
using Excel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("WishWellView", EnumUIType.Page)]
    public partial class WishWellView : UIViewModelBase
    {
        private readonly static string WISHWELL_PREFAB = "WishWellScene";
        private readonly static string WISHWELLSCENE_AB = $"{WISHWELL_PREFAB}{ProjectStringConfig.SUFFIX_UITEMPLATE}";

        public WishWellScene Scene { get; private set; }

        private List<WishData> m_wishList;
        private List<long> m_barNodeTime = new List<long>();
        private GPCommon.Timer updateUITimer;
        private List<WishWellView_WishItem> m_runtimeItems = new List<WishWellView_WishItem>();

        protected override void OnAwake()
        {
            WishItemTemplate_ButtonEx.gameObject.SetActiveEx(false);
            Btn_Close_ButtonEx.onClick.Add(Hide);

            Mask.Alpha = 0f;

            GameDocument.Instance.ResourcesManager.LoadBundle(WISHWELLSCENE_AB);
            var go = GameDocument.Instance.ResourcesManager.GetAsset(WISHWELLSCENE_AB, WISHWELL_PREFAB) as GameObject;
            go = GameObject.Instantiate(go);
            GameObject.DontDestroyOnLoad(go);
            Scene = go.GetComponent<WishWellScene>();
            Scene.HidePet();

            InitWishsBarItem();
        }

        public WishWellView_WishItem GetWishBarItemByWishData(WishData wishData)
        {
            foreach (var wishItem in m_runtimeItems)
            {
                if (wishItem.DataContext == wishData)
                    return wishItem;
            }

            return null;
        }

        protected override void OnDispose()
        {
            Scene.Dispose();
            GameObject.Destroy(Scene.gameObject);
            GameDocument.Instance.ResourcesManager.UnloadBundle(WISHWELLSCENE_AB);
        }

        void SwitchToPetSelectMode(WishData wish)
        {
            ItemSelectNode.gameObject.SetActiveEx(false);

            PetSelectNode.gameObject.SetActiveEx(true);
            PetSelectNode.SetData(wish, Scene);
        }

        void SwitchToItemSelectNode(WishData wish)
        {
            PetSelectNode.gameObject.SetActiveEx(false);

            ItemSelectNode.gameObject.SetActiveEx(true);
            ItemSelectNode.SetData(wish, Scene);
        }

        public void SelectWishItem(WishData wishData, bool setPos = false)
        {
            if (wishData.IsPetWish) SwitchToPetSelectMode(wishData);
            else SwitchToItemSelectNode(wishData);

            //foreach (var wishItem in m_runtimeItems)
            //{
            //    wishItem.selFlag.gameObject.SetActiveEx(wishItem.DataContext == wishData);
            //}
            WishWellView_WishItem wishItem;
            int pos = 0;
            for (int i = 0; i < m_runtimeItems.Count; i++)
            {
                wishItem = m_runtimeItems[i];
                wishItem.selFlag.gameObject.SetActiveEx(wishItem.DataContext == wishData);
                if(wishItem.DataContext == wishData)
                {
                    pos = m_runtimeItems.Count -1 - i;     //界面上是从下往上处理，和数据是反的
                }
            }
            if (setPos)
            {
                RectTransform rect = Content_ContentSizeFitter.gameObject.transform as RectTransform;
                rect.anchoredPosition = new Vector2(0, -175 * pos);
            }
        }

        private void InitWishsBarItem()
        {
            m_wishList = GameDocument.Instance.ActivityManager.WishWellActivity.GetAllWishItem().ToList();
            //var step = DayProgress.maxValue / m_wishList.Count;
            //DayProgress.maxValue = 1f;
            //m_barNodeTime.Add(GameDocument.Instance.ActivityManager.WishWellActivity.MinOpenTime - (long)new TimeSpan(1, 0, 0, 0).TotalMilliseconds);
            //for (int i = 0; i < m_wishList.Count; i++)
            //{
            //    var wishData = m_wishList[i];
            //    m_barNodeTime.Add(wishData.OpenWishTime.DateTimeToTimestamp());
            //    var go = GameObject.Instantiate(WishItemTemplate_ButtonEx.gameObject, WishItemTemplate_ButtonEx.transform.parent);
            //    go.gameObject.SetActive(true);
            //    var wishItem = AddMissingController<WishWellView_WishItem>(go);
            //    wishItem.SetData(wishData);
            //    m_runtimeItems.Add(wishItem);

            //    //计算UI在进度条上的位置
            //    var factor = step * (i + 1);
            //    wishItem.gameObject.transform.position = DayProgress.fillRect.position;
            //    var yOffset = (DayProgress.fillRect.parent as RectTransform).rect.height * factor;
            //    var temp = wishItem.gameObject.transform.localPosition;
            //    temp.y += yOffset;
            //    wishItem.gameObject.transform.localPosition = temp;

            //    //默认选中可以许愿的数据
            //    if (wishData.ActivityWish)
            //        SelectWishItem(wishData);
            //}

            m_wishList.Reverse();
            Content_UIControlPool.UpdateList<WishData, WishWellView_WishItem>(m_wishList, (item) =>
            {
                m_runtimeItems.Add(item);
            });

            UpdateTimeProgress();
        }

        public void UpdateWishItemUI()
        {
            foreach (var item in m_runtimeItems)
                item.UpdateUI();
        }

        private void UpdateTimeProgress()
        {
            var currentTime = CommonTools.ServerTime.DateTimeToTimestamp();
            float factor = 1;
            for (int i = 0; i < m_barNodeTime.Count; i++)
            {
                var nodeTime = m_barNodeTime[i];
                if (currentTime <= nodeTime)
                {
                    if (i == 0)
                        factor = 0;
                    else
                    {
                        var frontNodeTime = m_barNodeTime[i - 1];
                        var step = 1f / m_wishList.Count;
                        var temp = (i - 1) + (currentTime - frontNodeTime) / (float)(nodeTime - frontNodeTime);
                        factor = step * temp;
                    }
                    break;
                }
            }

            DayProgress.value = factor;

            remainTxt_Text.text =
                GameDocument.Instance.ActivityManager.WishWellActivity.GetStateRelativeTimeSpan().ToAutoDayOrHMS();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ActivityManager.action_UpdateView += OnUpdateUI;
            //updateUITimer.TryKill();
            //updateUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateTimeProgress);

            //Scene.gameObject.SetActiveEx(true);

            //var targetWish = GameDocument.Instance.ActivityManager.WishWellActivity.GetTargetWish();
            //if (targetWish == null)
            //    targetWish = GameDocument.Instance.ActivityManager.WishWellActivity.GetWishDataByDay(7);
            //SelectWishItem(targetWish);
            OnUpdateUI();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ActivityManager.action_UpdateView -= OnUpdateUI;
            updateUITimer.TryKill();
            updateUITimer = null;

            Scene.gameObject.SetActiveEx(false);
        }

        private void OnUpdateUI()
        {
            updateUITimer.TryKill();
            updateUITimer = GPCommon.Timer.EndlessRepeat(1, UpdateTimeProgress);

            Scene.gameObject.SetActiveEx(true);

            var targetWish = GameDocument.Instance.ActivityManager.WishWellActivity.GetTargetWish();
            if (targetWish == null)
            {
                var list = GameDocument.Instance.ExcelLoader.GetExcelData<WishWellConfig>().ToList();
                targetWish = GameDocument.Instance.ActivityManager.WishWellActivity.GetWishDataByDay(list[list.Count - 1].claimday);
            }
            SelectWishItem(targetWish, true);
        }
    }
}
