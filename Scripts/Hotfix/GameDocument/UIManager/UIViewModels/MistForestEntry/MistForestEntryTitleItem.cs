using ETModel;
using HotfixExcel;
using System;
using UnityEngine;

namespace ETHotfix
{
    public class MistForestEntryTitleItem : UIControllerBase, ILoopListResizableItem<MapInfo>
    {
        [UIFieldInit("Item_normal")]
        public CImage Item_normal;
        [UIFieldInit("Item_Disable")]
        public CImage Item_Disable;
        [UIFieldInit("Item_Select")]
        public CImage Item_Select;
        [UIFieldInit("Title1")]
        public GameClass.UI.LocalizationTextEx Title1;
        [UIFieldInit("Title2")]
        public GameClass.UI.LocalizationTextEx Title2;
        [UIFieldInit("Title3")]
        public UnityEngine.UI.Outline Title3_Outline;
        [UIFieldInit("Title3")]
        public GameClass.UI.LocalizationTextEx Title3_LocalizationTextEx;
        [UIFieldInit("ItemBtn")]
        public ButtonEx ItemBtn_ButtonEx;
        [UIFieldInit("ItemBtn")]
        public SimpleRaycast ItemBtn_SimpleRaycast;
        [UIFieldInit("IconPass")]
        public GameClass.UI.LocalizationImage IconPass;
        [UIFieldInit("IconLock")]
        public CImage IconLock;
        [UIFieldInit("IconRunning")]
        public GameClass.UI.LocalizationImage IconRunning;
        [UIFieldInit("IconPreview")]
        public GameClass.UI.LocalizationImage IconPreview;



        public event Action OnSizeChanged;
        public Action<int> OnSelectItem;

        private MapInfo CurMapInfo;
        private int _maxAvaiableMapId;

        protected override void OnAwake()
        {
            _maxAvaiableMapId = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_GameConfig>()["id"][1].maxavaiablemistmapid;
            ItemBtn_ButtonEx.onClick.Add(() =>
            {
                int curEnterMapId = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
                if (MapId < curEnterMapId)
                {
                    TipsView.ShowTipsView(4011);
                }
                else if (MapId > curEnterMapId)
                {
                    if (MapId > _maxAvaiableMapId)
                    {
                        TipsView.ShowTipsView(3628);
                    }
                    else
                    {
                        if (CurMapInfo.MapUnLockMissions.Count > 0)
                        {
                            var item = CurMapInfo.MapUnLockMissions[0];
                            TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[item.Describ], item.MaxStep).ColoredByUse(ByUseColor.Insufficient));
                        }
                        else
                        {
                            Debug.Log("解锁任务数量为0");
                        }
                        if (MapId == curEnterMapId + 1)
                        {
                            OnSelectItem(MapId);
                        }
                    }
                }
                else
                {
                    OnSelectItem(MapId);
                }
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.SelectMistMap, CheckSelect);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.SelectMistMap, CheckSelect);
        }

        public void SetData(MapInfo data)
        {
            CurMapInfo = data;
            int curEnterMapId = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
            Title1.text = GameDocument.Instance.StrLib[data.Name];
            Title2.text = GameDocument.Instance.StrLib[data.Name];
            Title3_LocalizationTextEx.text = GameDocument.Instance.StrLib[data.Name];
            IconPass.gameObject.SetActive(MapId < curEnterMapId);
            IconRunning.gameObject.SetActive(MapId == curEnterMapId);
            IconLock.gameObject.SetActive(MapId > curEnterMapId + 1 || MapId > _maxAvaiableMapId);
            IconPreview.gameObject.SetActive(MapId == curEnterMapId + 1 && MapId <= _maxAvaiableMapId);
            CheckSelect();

            OnSizeChanged?.Invoke();
        }

        public void CheckSelect()
        {
            int curEnterMapId = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.CurEnterMistMapId;
            bool isSelect = GameDocument.Instance.MistBattleManager.SelectMapId == MapId;
            if (isSelect)
            {
                Item_normal.gameObject.SetActive(false);
                Item_Select.gameObject.SetActive(true);
                Item_Disable.gameObject.SetActive(false);
            }
            else
            {
                Item_Select.gameObject.SetActive(false);
                Item_normal.gameObject.SetActive(MapId <= curEnterMapId);
                Item_Disable.gameObject.SetActive(MapId > curEnterMapId);
            }
        }

        public int MapId => CurMapInfo.MapId;
    }
}
