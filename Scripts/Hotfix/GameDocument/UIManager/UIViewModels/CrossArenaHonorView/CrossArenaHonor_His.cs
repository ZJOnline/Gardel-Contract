/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/20 15:02:00
* 文件名：CrossArenaHonor_His
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using SuperScrollView;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 荣耀陈列室
    /// </summary>
    public class CrossArenaHonor_His : UIControllerBase, IUILateUpdator
    {
        [UIFieldInit("Title")]
        public TextEx Title_TextEx;
        [UIFieldInit("Title")]
        public UnityEngine.UI.Outline Title_Outline;
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;
        [UIFieldInit("Desc")]
        public GameClass.UI.LinkImageText Desc_LinkImageText;
        [UIFieldInit("Desc")]
        public UnityEngine.UI.ContentSizeFitter Desc_ContentSizeFitter;
        [UIFieldInit("GetAward")]
        public CImage GetAward;


        CrossArenaHonorManager manager;
        //HashSet<CAHonor_HisItem> hisItemHash = new HashSet<CAHonor_HisItem>();
        int choesId;
        const string colorFormat = "#ffc17f";
        List<Excel.CrossArenaHonor> cfgList;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaHonorManager;
            LoopListScrollView_LoopListView.mOnSnapNearestChanged += OnOnSnapNearestChanged;
        }

        private void OnOnSnapNearestChanged(LoopListView arg1, LoopListViewItem arg2)
        {
            int curNearestItemIndex = LoopListScrollView_LoopListView.CurSnapNearestItemIndex;
            var number = cfgList.Count;
            int val = LoopListViewHelper.GetLoopIndex(curNearestItemIndex, number);
            if (number > 0)
                OnChoesItem(cfgList[val]);
        }

        protected override void OnShow()
        {
            manager.ReqCS_CrossArenaHonorHis(OnGetData);
        }

        private void OnGetData()
        {
            cfgList = manager.GetCfgListByBigType(CrossArenaHonorManager.HisType);
            if (cfgList.Count == 0)
            {
                Debug.LogError("CrossArenaHonor.xlsx 未找到bigtype 为4的数据");
                return;
            }
            LoopListScrollView_LoopListView.LoopUpdateList<Excel.CrossArenaHonor, CAHonor_HisItem>(this, cfgList
            //    ,   (s) =>
            //{
            //    hisItemHash.Add(s);
            //}
            );
            int index = -1;
            if (choesId > 0)
            {
                index = cfgList.FindIndex((s) => s.id == choesId);
            }
            else
            {
                index = cfgList.FindIndex((s) => manager.CrossArenaHonorHis.ContainsKey(s.id));
            }
            index = Mathf.Max(0, index);
            if (index >= 0)//默认选中一个已解锁的
            {
                var findCfg = cfgList[index];
                int val = LoopListViewHelper.GetLoopIndex(index - 1, cfgList.Count);//由于循环列表move的是第一个，而选中的是二个所以要加1
                LoopListScrollView_LoopListView.MovePanelToItemIndex(val, 0);
                //foreach (var item in hisItemHash)
                //{
                //    if (item.Cfg.id == findCfg.id)
                //    {
                //        item.SetPitchState(true);
                //        break;
                //    }
                //}
            }
        }
        private void OnChoesItem(Excel.CrossArenaHonor item)
        {
            var m_cfg = manager.GetCrossArenaHonorHisCfg(item.id);
            choesId = item.id;
            Title_TextEx.text = GameDocument.Instance.StrLib[m_cfg.title];
            var itemCfg = manager.GetCrossArenaHonorCfg(item.id);
            if (manager.CrossArenaHonorHis.ContainsKey(item.id))
            {
                GetAward.gameObject.SetActive(true);
                var time = manager.CrossArenaHonorHis[item.id];
                DateTime dateTime = CommonTools.TimestampToServerZoneDateTime(time);
                Desc_LinkImageText.text = string.Format(GameDocument.Instance.StrLib[itemCfg.desc],
                    GameDocument.Instance.PlayerManager.PlayerName.SetColorByForamt(colorFormat), dateTime.ToYYMMDDHHMMSSString());
            }
            else
            {
                GetAward.gameObject.SetActive(false);
            }

        }

        protected override void OnHide()
        {
        }

        public void OnLateUpdate()
        {
            LoopListScrollView_LoopListView.UpdateAllShownItemSnapData();
            int count = LoopListScrollView_LoopListView.ShownItemCount;
            for (int i = 0; i < count; ++i)
            {
                var item = LoopListScrollView_LoopListView.GetShownItemByIndex(i);
                var itemScript = item.gameObject.GetController<CAHonor_HisItem>(this);
                //float scale = 1 - Mathf.Abs(item.DistanceWithViewPortSnapCenter) / 700f;
                //scale = Mathf.Clamp(scale, 0.4f, 1);
                itemScript.DistanceCenter(item.DistanceWithViewPortSnapCenter);
            }
        }
    }
}