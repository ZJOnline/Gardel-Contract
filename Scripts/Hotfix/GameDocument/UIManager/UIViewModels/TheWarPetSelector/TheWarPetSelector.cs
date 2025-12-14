using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using GPCommon;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("TheWarPetSelector", EnumUIType.Window)]
    public partial class TheWarPetSelector : UIViewModelBase
    {
        Action<IPetDisplay> OnSelectedCallback;
        Action<List<IPetDisplay>> OnMutiSelectedCallback;
        int MutiSelectionCount;
        public bool ShowCoolDown { get; private set; }

        private List<IPetDisplay> m_petSelects;

        public int MutiSelectLimitedTipId { get; set; }

        public HashSet<IPetDisplay> MutiSelections = new HashSet<IPetDisplay>();

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            OKBtn_ButtonEx.onClick.Add(OnClickOKBtn);
            AutoSelectBtn_ButtonEx.onClick.Add(AutoSelect);
        }

        private void OnClickOKBtn()
        {
            if (MutiSelections.Count >= 1 && OnMutiSelectedCallback != null)
            {
                OnMutiSelectedCallback.Invoke(MutiSelections.ToList());
            }
            else if (MutiSelections.Count == 1 && OnSelectedCallback != null)
            {
                OnSelectedCallback.Invoke(MutiSelections.ToList()[0]);
            }
            Hide();
        }

        public void SetUIReplace(bool replaceTipShow = true)
        {
            ReplaceTip_Text.gameObject.SetActiveEx(replaceTipShow);
            var cd = TimeSpan.FromMinutes(GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.BanishTime);
            ReplaceTip_Text.text = string.Format(GameDocument.Instance.StrLib[3494], (int)cd.TotalHours == cd.TotalHours ? $"{(int)cd.TotalHours}" : $"{cd.TotalHours:0.0}");

            Btn_txt.text = GameDocument.Instance.StrLib[3495];
        }

        public void SetUINormal()
        {
            GarrisonInfo.SetActive(false);
            ReplaceTip_Text.gameObject.SetActiveEx(false);
            TipText.text = string.Format(GameDocument.Instance.StrLib[8429], GameDocument.Instance.TheWarManager.CurrentPlan.MapConfig.petverifylevel);
            TipGrid.gameObject.SetActive(true);
            Btn_txt.text = GameDocument.Instance.StrLib[1];
        }

        public void BeginSelect(List<IPetDisplay> petSelects, Action<IPetDisplay> onSelectedCallback, bool needShowCoolDown, TheWarLogicCell theWarLogicCell = null)
        {
            m_petSelects = petSelects.OrderByDescending(p => p.Rarity * 100000 + p.Level).ToList();
            AutoSelectBtn_ButtonEx.gameObject.SetActiveEx(false);
            MutiSelectLimitedTipId = 0;
            OnSelectedCallback = onSelectedCallback;
            OnMutiSelectedCallback = null;
            MutiSelections.Clear();
            MutiSelectionCount = 1;
            ShowCoolDown = needShowCoolDown;
            PetListView_LoopListView.UpdateList<IPetDisplay, TheWarPetSelector_OptionItem>(this, m_petSelects,
                (item) =>
                {
                    item.OnClicked = OnClickItem;
                }
            );

            SetUINormal();

            GarrisonInfo.SetActive(theWarLogicCell != null);
            if (theWarLogicCell != null)
            {
                CellName.text = GameDocument.Instance.StrLib[theWarLogicCell.TileNameLocal];
                CellPos_Text.text = theWarLogicCell.Position.ToString();
            }
            TipGrid.gameObject.SetActive(theWarLogicCell != null);
            TipText.text = string.Format(GameDocument.Instance.StrLib[8429], GameDocument.Instance.TheWarManager.CurrentPlan.MapConfig.petverifylevel);

            if (petSelects.Count > 0)
                NoItemTip.gameObject.SetActiveEx(false);
            else
            {
                NoItemTip.gameObject.SetActiveEx(true);
                NoItemTip.SetTip(GameDocument.Instance.StrLib[4123]);
            }
        }

        public void BeginMutiSelect(List<IPetDisplay> petSelects, int maxSelectionCount, Action<List<IPetDisplay>> onSelectedCallback, bool needShowCoolDown)
        {
            m_petSelects = petSelects.OrderByDescending(p => p.Rarity * 100000 + p.Level).ToList();
            AutoSelectBtn_ButtonEx.gameObject.SetActiveEx(m_petSelects.Count > 1);

            MutiSelectLimitedTipId = 0;
            OnSelectedCallback = null;
            OnMutiSelectedCallback = onSelectedCallback;
            MutiSelections.Clear();
            MutiSelectionCount = maxSelectionCount;
            ShowCoolDown = needShowCoolDown;

            PetListView_LoopListView.UpdateList<IPetDisplay, TheWarPetSelector_OptionItem>(this, m_petSelects,
                (item) =>
                {
                    item.OnClicked = OnClickItemByMutiSelectMode;
                }
            );

            SetUINormal();

            if (petSelects.Count > 0)
                NoItemTip.gameObject.SetActiveEx(false);
            else
            {
                NoItemTip.gameObject.SetActiveEx(true);
                NoItemTip.SetTip(GameDocument.Instance.StrLib[4123]);
            }
        }

        private void OnClickItem(TheWarPetSelector_OptionItem sender)
        {
            MutiSelections.Clear();
            MutiSelections.Add(sender.DataContext);

            EventManager.Dispatch(ETModel.EventId.OnPetSelectorChanged);
        }

        private void OnClickItemByMutiSelectMode(TheWarPetSelector_OptionItem sender)
        {
            if (MutiSelections.Contains(sender.DataContext))
                MutiSelections.Remove(sender.DataContext);
            else if (MutiSelectionCount > MutiSelections.Count)
                MutiSelections.Add(sender.DataContext);
            else if (MutiSelectLimitedTipId > 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[MutiSelectLimitedTipId]);
            }


            EventManager.Dispatch(ETModel.EventId.OnPetSelectorChanged);
        }

        private void AutoSelect()
        {
            foreach (var option in m_petSelects)
            {
                if (MutiSelectionCount <= MutiSelections.Count) break;
                MutiSelections.Add(option);
            }

            EventManager.Dispatch(ETModel.EventId.OnPetSelectorChanged);
        }
    }
}
