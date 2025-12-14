using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using static ETHotfix.MessageBox;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("BuyMessageBox", EnumUIType.Window)]
    public partial class BuyMessageBox : UIViewModelBase
    {
        private Action<MessageBoxStyleFlag, int> m_callBack;
        private MessageBoxStyleFlag m_style;

        private int count = 1;
        private int maxBuyOneTime = 0;
        private List<int> shopPrice;
        public List<int> cachePrice = new List<int>() { 0, 0, 0 };
        protected override void OnAwake()
        {
            btn_add_RepeatedButton.onClick.Add(() =>
            {
                if (diffInfo == null)
                {
                    count++;
                    if (maxBuyOneTime > 0 && count > maxBuyOneTime)
                    {
                        count = maxBuyOneTime;
                        TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[1069]));//已达单次最大上限
                    }
                    RefreshView();
                }
                else
                {
                    OnAdd_DiffCost();
                }
            });
            btn_Subtraction_RepeatedButton.onClick.Add(() =>
            {
                if (diffInfo == null)
                {
                    if (int.Parse(number_InputField.text) <= 1)
                    {
                        return;
                    }
                    count--;
                    RefreshView();
                }
                else
                {
                    OnCut_DiffCost();
                }
            });

            Btn_Red_ButtonEx.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            }
            );

            Btn_Close.onClick.Add(() =>
            {
                InvokeCallback(MessageBoxStyleFlag.BTN_CANCEL);
            });

            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                if (!(consumeBar_ConsumeBar.gameObject.activeSelf && ResUtil.TryUseResNotShowTip(consumeBar_ConsumeBar.resList) == false))
                {
                    InvokeCallback(MessageBoxStyleFlag.BTN_OK);
                }
            });
        }

        void RefreshView()
        {
            number_InputField.text = count.ToKMString();
            if (shopPrice.Count >= 3)
            {
                cachePrice[2] = shopPrice[2] * count;
                consumeBar_ConsumeBar.SetCfgInfo(cachePrice, true, true);
                var canBuyIt = ResUtil.EnoughRes(cachePrice);
                number_InputField.caretColor = canBuyIt ? Color.white : Color.red;
            }
            btn_add_RepeatedButton.interactable = count >= maxBuyOneTime ? false : true;
            btn_Subtraction_RepeatedButton.interactable = count <= 1 ? false : true;
        }
        private void InitParam(string title, string content, string tips2, int maxtimes, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag, int> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            count = maxtimes;
            maxBuyOneTime = maxtimes;
            consumeBar_ConsumeBar.gameObject.SetActive(false);
            TitleText_LocalizationText.text = title;
            ContentText.text = CommonTools.ParsingNetworkIssu(content);
            TimesTips.text = tips2;
            m_style = style;
            m_callBack = callBack;
            Btn_Yellow_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_OK) == MessageBoxStyleFlag.BTN_OK);
            Btn_Red_ButtonEx.gameObject.SetActive((m_style & MessageBoxStyleFlag.BTN_CANCEL) == MessageBoxStyleFlag.BTN_CANCEL);
            oKBtnText = oKBtnText == null ? GameDocument.Instance.StrLib[1] : oKBtnText;
            cancelBtnText = cancelBtnText == null ? GameDocument.Instance.StrLib[2] : cancelBtnText;
            Btn_Yellow_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = oKBtnText;
            Btn_Red_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = cancelBtnText;
            RefreshView();
        }
        private void ShowCostParam(string title, string content, string tips2, int maxtimes, MessageBoxStyleFlag style, List<int> m_shopPrice, Action<MessageBoxStyleFlag, int> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            diffInfo = null;
            shopPrice = m_shopPrice;
            for (int i = 0; i < shopPrice.Count; i++)
            {
                cachePrice[i] = shopPrice[i];
            }
            InitParam(title, content, tips2, maxtimes, style, callBack, oKBtnText, cancelBtnText);
            consumeBar_ConsumeBar.gameObject.SetActive(true);
            //consumeBar_ConsumeBar.SetRewardView(reward, true, true);

        }

        public static async void Invoke(string title, string content, string tips2, int maxtimes, MessageBoxStyleFlag style, List<int> shopPrice, Action<MessageBoxStyleFlag, int> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<BuyMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;
            msgBox = GameDocument.Instance.UIManager.ShowUI<BuyMessageBox>();
            msgBox.ShowCostParam(title, content, tips2, maxtimes, style, shopPrice, callBack, oKBtnText, cancelBtnText);
        }
        protected override void OnClickMask()
        {

        }
        private void InvokeCallback(MessageBoxStyleFlag flag)
        {
            Hide();
            int num = 1;
            int.TryParse(number_InputField.text, out num);
            if (m_callBack != null)
                m_callBack.Invoke(flag, num);
        }

        #region 每次消耗不同扩展
        DiffCostInfo diffInfo = null;
        public static async void Invoke_DiffCost(DiffCostInfo info, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag, int> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            var msgBox = GameDocument.Instance.UIManager.GetUIViewModel<BuyMessageBox>();
            if (msgBox != null && msgBox.UIState == EnumViewState.Hidding)
                while (msgBox.UIState == EnumViewState.Hidding) await Awaiters.NextFrame;
            msgBox = GameDocument.Instance.UIManager.ShowUI<BuyMessageBox>();
            msgBox.InitDiffCost(info, style, callBack, oKBtnText, cancelBtnText);
        }

        private void InitDiffCost(DiffCostInfo info, MessageBoxStyleFlag style, Action<MessageBoxStyleFlag, int> callBack = null, string oKBtnText = null, string cancelBtnText = null)
        {
            diffInfo = info;
            m_callBack = callBack;
            Btn_Yellow_ButtonEx.gameObject.SetActive((style & MessageBoxStyleFlag.BTN_OK) == MessageBoxStyleFlag.BTN_OK);
            Btn_Red_ButtonEx.gameObject.SetActive((style & MessageBoxStyleFlag.BTN_CANCEL) == MessageBoxStyleFlag.BTN_CANCEL);
            oKBtnText = oKBtnText == null ? GameDocument.Instance.StrLib[1] : oKBtnText;
            cancelBtnText = cancelBtnText == null ? GameDocument.Instance.StrLib[2] : cancelBtnText;
            Btn_Yellow_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = oKBtnText;
            Btn_Red_ButtonEx.GetComponentInChildren<UnityEngine.UI.Text>().text = cancelBtnText;

            count = diffInfo.costlist.Count;
            maxBuyOneTime = diffInfo.costlist.Count;
            ShowDiffCost(count);
        }

        private void ShowDiffCost(int _count)
        {
            TitleText_LocalizationText.text = diffInfo.title;
            TimesTips.text = string.Format(GameDocument.Instance.StrLib[1861], maxBuyOneTime.ColorByCon(maxBuyOneTime > 0));
            number_InputField.text = _count.ToKMString();

            List<int> pricetemp = new List<int>() { 0, 0, 0 };
            string costname = "";
            if (diffInfo.costlist.Count > 0)
            {
                var _cost = new RewardView(diffInfo.costlist[0]);
                costname = _cost.Name;
                for (int i = 0; i < diffInfo.costlist[0].Count; i++)
                {
                    pricetemp[i] = diffInfo.costlist[0][i];
                }
            }
            pricetemp[2] = 0;
            for (int i = 0; i < _count; i++)
            {
                if (diffInfo.costlist[i].Count >= 3)
                {
                    pricetemp[2] += diffInfo.costlist[i][2];
                }
            }
            consumeBar_ConsumeBar.SetCfgInfo(pricetemp, true, true);
            var canBuyIt = ResUtil.EnoughRes(pricetemp);
            number_InputField.caretColor = canBuyIt ? Color.white : Color.red;
            btn_add_RepeatedButton.interactable = count >= maxBuyOneTime ? false : true;
            btn_Subtraction_RepeatedButton.interactable = count <= 1 ? false : true;
            ContentText.text = string.Format(GameDocument.Instance.StrLib[71716], pricetemp[2], costname, _count);
        }

        private void OnAdd_DiffCost()
        {
            count++;
            ShowDiffCost(count);
        }

        private void OnCut_DiffCost()
        {
            count--;
            ShowDiffCost(count);
        }
        #endregion
    }

    public class DiffCostInfo
    {
        public string title;
        public List<List<int>> costlist;
        public DiffCostInfo(string _title, List<List<int>> _costlist)
        {
            title = _title;
            costlist = _costlist;
        }
    }
}
