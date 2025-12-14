using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("ExchangeView", EnumUIType.Window)]
    public partial class ExchangeView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());
            Ok_ButtonEx.onClick.Add(() => 
            {
                if (!InputField_InputField.text.Equals(string.Empty))
                {
                    GameDocument.Instance.PlayerManager.ExchangeCode(InputField_InputField.text);
                }
            });
            Btn_Red_ButtonEx.onClick.Add(() => Hide());
        }

        protected override void OnShow()
        {
            InputField_InputField.text = string.Empty;
        }
    }

}

