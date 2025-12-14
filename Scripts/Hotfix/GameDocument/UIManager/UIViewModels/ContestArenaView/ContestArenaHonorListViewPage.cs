using System.Collections.Generic;
using ETHotfix.GameManager;
using Excel;

namespace ETHotfix
{
    public class ContestArenaHonorListViewPage : UIControllerBase, ILoopListItem<CrossArenaLvCfg>
    {
        [UIFieldInit("ContestArenaHonorInfo")]
        public ETHotfix.ContestArenaHonorInfo ContestArenaHonorInfo;
        [UIFieldInit("NotTip")]
        public GameClass.UI.LocalizationText NotTip;
        [UIFieldInit("ProgressValue")]
        public UnityEngine.UI.Text ProgressValue;
        [UIFieldInit("toggles")]
        public UnityEngine.UI.HorizontalLayoutGroup toggles_HorizontalLayoutGroup;
        [UIFieldInit("toggles")]
        public UnityEngine.UI.ToggleGroup toggles_ToggleGroup;
        [UIFieldInit("toggles")]
        public ETHotfix.UIControlPool toggles_UIControlPool;
        [UIFieldInit("PrivilegeItem")]
        public ETHotfix.ContestArenaHonorListViewItem PrivilegeItem_ContestArenaHonorListViewItem;
        [UIFieldInit("PrivilegeItem")]
        public UnityEngine.UI.HorizontalLayoutGroup PrivilegeItem_HorizontalLayoutGroup;
        [UIFieldInit("PrivilegeItem")]
        public UnityEngine.UI.LayoutElement PrivilegeItem_LayoutElement;
        [UIFieldInit("PrivilegeItem")]
        public UnityEngine.UI.ContentSizeFitter PrivilegeItem_ContentSizeFitter;




        List<CommToggleData> toggleDatas = new List<CommToggleData>();
        public void SetData(CrossArenaLvCfg data)
        {
            var lvGrade = GameDocument.Instance.ContestArenaManager.LvGrade;
            var curExp = data.lv > lvGrade
                ? 0
                : GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrGrade;
            ContestArenaHonorInfo.SetData(data.lv, curExp);

            var vipModuleManager = GameDocument.Instance.CrossArenaVipModuleManager;
            toggleDatas.Clear();
            List<CrossArenaVipModuleCfg> dataList = vipModuleManager.GetUnlockModulesById(data.lv);
            CommToggle firstToggle = null;
            if (dataList != null)
            {
                foreach (var item in dataList)
                {
                    var hotfixCfg = vipModuleManager.GetHotfixCrossArenaVipModule(item.id, item.viplvl);
                    CommToggleData toggleData = new CommToggleData();
                    toggleData.Name = GameDocument.Instance.StrLib[hotfixCfg.modulename];
                    toggleData.parameter = item;
                    toggleDatas.Add(toggleData);
                }
                toggles_UIControlPool.UpdateList<CommToggleData, CommToggle>(toggleDatas, (s) =>
                {
                    s.ChoesAction = OnToggle;
                    if (firstToggle == null)
                        firstToggle = s;
                });
            }
            if (firstToggle == null)
            {
                toggles_UIControlPool.Hide();
                NotTip.gameObject.SetActive(true);
                PrivilegeItem_ContestArenaHonorListViewItem.Hide();
            }
            else
            {
                toggles_UIControlPool.Show();
                NotTip.gameObject.SetActive(false);
                PrivilegeItem_ContestArenaHonorListViewItem.Show();
                firstToggle.ChoesIt(true);
            }

            if (data.lv <= lvGrade)//已达成
            {
                ProgressValue.text = GameDocument.Instance.StrLib[4033];
            }
            else if (data.lv - lvGrade == 1)//显示进度
            {
                ProgressValue.text = string.Format(ColorStringUtil.numberFormat1, 
                    GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrGrade.ToString().SetColorByForamt(ColorStringUtil.greenFromat), data.nextlvlexp);
            }
            else//未达成
            {
                ProgressValue.text = GameDocument.Instance.StrLib[2408];
            }
        }

        private void OnToggle(object arg1, bool arg2)
        {
            if (arg2)
            {
                if (arg1 is CrossArenaVipModuleCfg vipModuleCfg)
                {
                    PrivilegeItem_ContestArenaHonorListViewItem.PoolSetData(vipModuleCfg);
                }
            }
        }
    }
}