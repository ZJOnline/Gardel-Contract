using System.Collections.Generic;
using Excel;
using GameClass;
using GPCommon;
using SuperScrollView;

namespace ETHotfix
{
    [UIViewModel("ContestArenaSceneLevelUpView", EnumUIType.Window)]
    public partial class ContestArenaSceneLevelUpView : UIViewModelBase
    {
        private LoopListViewHelper.LoopListOption pageListOption;

        private int currentPageIndex;
        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(Hide);
            LeftBtn_ButtonEx.onClick.AddListener(OnClickLeft);
            RightBtn_ButtonEx.onClick.AddListener(OnClickRight);
        }

        protected override void OnShow()
        {
            List<CrossArenaScene> cfgs = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaScene>().ToList();
            cfgs.RemoveAt(0);
            LoopListViewInitParam initParam = LoopListViewInitParam.CopyDefaultInitParam();
            initParam.mSnapVecThreshold = 99999;

            pageListOption =
                PageLoopListScrollView_LoopListView.UpdateList<CrossArenaScene, ContestArenaSceneLevelUpViewPage>(this,
                    cfgs, null, true, initParam);
            pageListOption.OnPageChanged = OnPageChange;
            pageListOption.SetPageMode();

            currentPageIndex = GameDocument.Instance.ContestArenaManager.SceneLevel - 1;
            OnPageChange(currentPageIndex);
            PageLoopListScrollView_LoopListView.SetSnapTargetItemIndex(currentPageIndex);
        }

        private void OnClickRight()
        {
            pageListOption.RollToNextPage();
        }

        private void OnClickLeft()
        {
            pageListOption.RollToLastPage();
        }
        
        private void OnPageChange(int pageIndex)
        {
            currentPageIndex = pageIndex;
            LeftBtn_ButtonEx.gameObject.SetActiveEx(pageIndex != 0);
            RightBtn_ButtonEx.gameObject.SetActiveEx(
                pageIndex != PageLoopListScrollView_LoopListView.ItemTotalCount - 1);
        }        
    }
}