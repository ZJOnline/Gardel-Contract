using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    [UIViewModel("FarmMsgPriceview", EnumUIType.Window)]
    public partial class FarmMsgPriceView : UIViewModelBase
    {
        Action<int> call;
        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
            CancelBtn_ButtonEx.gameObject.SetActive(false);
            OkBtn_ButtonEx.onClick.Add(OnClick_Sure);
            InputField_InputField.placeholder.GetComponent<Text>().text = GameDocument.Instance.StrLib[8906];
        }

        protected override void OnShow()
        {
            InputField_InputField.text = "";
        }

        public void Init(string title, int peoplenum, int price, Action<int> surecall)
        {
            call = surecall;
            Title_LocalizationText.text = title;
            Text_Price_LocalizationTextEx.text = GameDocument.Instance.StrLib[8908] + ": " + price; 
            Text_PeopleNum_LocalizationTextEx.text = GameDocument.Instance.StrLib[8910] + ":" + peoplenum;
        }

        private void OnClick_Sure()
        {
            if(int.TryParse(InputField_InputField.text, out int price))
            {
                call?.Invoke(price);
                Hide();
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[8911]);
            }
        }
    }
}
