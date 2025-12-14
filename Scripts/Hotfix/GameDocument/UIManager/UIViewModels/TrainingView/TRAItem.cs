using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class TRAItem : UIControllerBase
    {
        [UIFieldInit("TextFloor")]
        public GameClass.UI.LocalizationTextEx TextFloor;
        [UIFieldInit("ImageState")]
        public GameClass.UI.LocalizationImage ImageState;
        [UIFieldInit("ButtonLook")]
        public CImage ButtonLook_Image;
        [UIFieldInit("ButtonLook")]
        public ButtonEx ButtonLook_ButtonEx;
        [UIFieldInit("TextState")]
        public GameClass.UI.LocalizationTextEx TextState;
        [UIFieldInit("TextTime")]
        public GameClass.UI.LocalizationTextEx TextTime;
        [UIFieldInit("ScrollViewReward")]
        public UnityEngine.UI.ScrollRect ScrollViewReward_ScrollRect;
        [UIFieldInit("ScrollViewReward")]
        public UnityEngine.UI.Image ScrollViewReward_Image;
        [UIFieldInit("ScrollViewReward")]
        public SuperScrollView.LoopListView ScrollViewReward_LoopListView;
        [UIFieldInit("ButtonRank")]
        public CImage ButtonRank_Image;
        [UIFieldInit("ButtonRank")]
        public ButtonEx ButtonRank_ButtonEx;

        TrainingReportData data;

        protected override void OnAwake()
        {
            //TRAItem_ButtonEx.onClick.Add(OnClickItem);
            ButtonLook_ButtonEx.onClick.Add(OnClickLook);
            ButtonRank_ButtonEx.onClick.Add(OnClickRank);
        }

        protected override void OnShow()
        {

        }

        public void SetData(TrainingReportData _data)
        {
            data = _data;
            //if (data.Pass)
            //{
            //    TextFloor.text = string.Format(GameDocument.Instance.StrLib[2044], data.Map.mapid);
            //}
            //else
            //{
            //    TextFloor.text = string.Format("第{0}层(第<color=#00FF00>{1}关</color>开启)", data.Map.mapid, data.Map.unlock);
            //}
            TextFloor.text = string.Format(GameDocument.Instance.StrLib[2044], data.Map.mapid);
            if(data.Map.unlock > GameDocument.Instance.MainLineManager.MainLineProgress.AlreadyPassed)
            {
                //未开启
                TextState.text = string.Format(GameDocument.Instance.StrLib[16006]/*"(<color=#00FF00>{0}关</color>开启)"*/, data.Map.unlock);
                ImageState.SetSprite(UISpriteLoader.TrainingView._xly_weikaiqi);
            }
            else if (data.Pass)
            {
                //已通过
                TextState.text = GameDocument.Instance.StrLib[16007]/*"(已开启)"*/;
                ImageState.SetSprite(UISpriteLoader.TrainingView._xly_pass);
            }
            else
            {
                //未通过
                TextState.text = GameDocument.Instance.StrLib[16007]/*"(已开启)"*/;
                ImageState.SetSprite(UISpriteLoader.TrainingView._xly_weitongguan);
            }
            TimeSpan ts = new TimeSpan(0, data.Map.opentime, 0);
            TextTime.text = ts.ToAutoHourMinSecString();
            var list = GameDocument.Instance.TrainingManager.GetAllRewards(data.Map.mapid);
            ScrollViewReward_LoopListView.UpdateList<RewardView, CommItem>(this, list);
            ButtonLook_ButtonEx.gameObject.SetActive(data.Pass);
            ButtonRank_ButtonEx.gameObject.SetActive(!data.Pass);
        }

        //private void OnClickItem()
        //{
        //    //if (GameDocument.Instance.TrainingManager.ChangeOpen(data))
        //    //{
        //    //    GameDocument.Instance.TrainingManager.action_UpdateReprotAll?.Invoke();
        //    //}
        //}

        private void OnClickLook()
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingReportView>().Init(data.Report);
        }

        private void OnClickRank()
        {
            Debug.Log("查看排行数据");
            GameDocument.Instance.UIManager.ShowUI<TrainingRankView>().SetData(data.Map.mapid);
        }
    }
}
