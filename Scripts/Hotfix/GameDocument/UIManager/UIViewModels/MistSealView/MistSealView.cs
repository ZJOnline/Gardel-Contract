using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("MistSealView", EnumUIType.Window)]
    public partial class MistSealView : UIViewModelBase
    {
        private MistSealViewItem _preSelectItemView;
        private int _selectedId;
        private int SelectedId
        {
            set
            {
                _selectedId = value;
            }
            get { return _selectedId; }
        }

        private SealColumnUnit mistUnit;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);

            Btn_YellowSmall_ButtonEx.onClick.Add(() =>
            {
                if (mistUnit != null && SelectedId != 0)
                {
                    GameDocument.Instance.MistBattleManager.MistEnv.EventInvoker.SubmitJewellery(mistUnit.UnitId, SelectedId);
                }
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistLootPackChanged, ShowState);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistLootPackChanged, ShowState);
        }
        private void ShowState()
        {
            SelectedId = 0;
            root_UIControlPool.UpdateList<int, MistSealViewItem>(GameDocument.Instance.GameConfig.mistorb, (item) =>
            {
                item.action = ClickItem;
            });
        }

        public void SetData(SealColumnUnit sealColumnUnit)
        {
            mistUnit = sealColumnUnit;
            ShowState();
        }

        private void ClickItem(MistSealViewItem item)
        {
            //if (mistUnit != null)
            //{
            //    if (mistUnit.IsLight)
            //    {
            //        TipsView.ShowTipsView(GameDocument.Instance.StrLib[8956]);
            //    }
            //    else
            //    {
            {
                {
                    if (SelectedId == 0)
                    {
                        SelectedId = item.Curdata;
                        item.SelectItem(SelectedId);
                    }
                    if (_preSelectItemView != null && SelectedId != item.Curdata)
                    {
                        SelectedId = item.Curdata;
                        _preSelectItemView.SelectItem(SelectedId);
                        item.SelectItem(SelectedId);
                    }
                    _preSelectItemView = item;
                }
            }
        }
    }
}
