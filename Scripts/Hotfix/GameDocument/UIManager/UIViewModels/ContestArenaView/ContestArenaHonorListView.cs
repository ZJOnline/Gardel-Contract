using System.Collections.Generic;
using Excel;
using GameClass;
using GPCommon;
using SuperScrollView;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("ContestArenaHonorListView", EnumUIType.Window)]
    public partial class ContestArenaHonorListView : UIViewModelBase
    {
        private LoopListViewHelper.LoopListOption pageListOption;

        protected override void OnAwake()
        {
            LeftBtn_ButtonEx.onClick.AddListener(OnClickLeft);
            RightBtn_ButtonEx.onClick.AddListener(OnClickRight);            
        }
        
        protected override void OnShow()
        {
            List<CrossArenaLvCfg> cfgs = GameDocument.Instance.ExcelLoader.GetExcelData<CrossArenaLvCfg>().ToList();
            LoopListViewInitParam initParam = LoopListViewInitParam.CopyDefaultInitParam();
            initParam.mSnapVecThreshold = 99999;
            pageListOption =
                PageScrollView_LoopListView.UpdateList<CrossArenaLvCfg, ContestArenaHonorListViewPage>(this,
                    cfgs, null, true, initParam);
            pageListOption.OnPageChanged = OnPageChanged;
            pageListOption.SetPageMode();
            int lv = GameDocument.Instance.ContestArenaManager.LvGrade;
            var index = cfgs.FindIndexEx(s => s.lv == lv);
            OnPageChanged(index);
            PageScrollView_LoopListView.MovePanelToItemIndex(index,0);
        }
        
        private void OnClickRight()
        {
            pageListOption.RollToNextPage();
        }

        private void OnClickLeft()
        {
            pageListOption.RollToLastPage();
        }
        
        private void OnPageChanged(int pageIndex)
        {
            LeftBtn_ButtonEx.gameObject.SetActiveEx(pageIndex != 0);
            RightBtn_ButtonEx.gameObject.SetActiveEx(pageIndex != PageScrollView_LoopListView.ItemTotalCount-1);
        }        
    }
}