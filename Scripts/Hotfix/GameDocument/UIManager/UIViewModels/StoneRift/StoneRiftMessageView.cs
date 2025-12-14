using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("StoneRiftMessageView", EnumUIType.Window)]
    public partial class StoneRiftMessageView : UIViewModelBase
    {

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        protected override void OnAwake()
        {
            BackBtn.onClick.Add(Hide);
            ButtonSend_ButtonEx.onClick.Add(OnClick_Send);
            List<Dropdown.OptionData> options = new List<Dropdown.OptionData>();
            for (int i = 0; i < manager.StoneConfig.messgeid.Count; i++)
            {
                options.Add(new Dropdown.OptionData(GameDocument.Instance.StrLib[manager.StoneConfig.messgeid[i]]));
            }
            Dropdown_Dropdown.options = options;
            //Dropdown_Dropdown.onValueChanged.Add(OnDropChange);
            Dropdown_Dropdown.AddListener(UnityEngine.EventSystems.EventTriggerType.Select, OnDropSelect);
        }

        protected override void OnShow()
        {
            ShowMessages();
        }

        public async void ShowMessages()
        {
            InputField_InputField.text = "";
            //这个界面只有再其他玩家矿区时才能点出
            ScrollView_LoopListView.UpdateList<StoneRiftMsg, StoneRiftMessageItem>(this, manager.WorldPlayerInfo.MsgInfoList);
        }

        private async void OnClick_Send()
        {
            if (!string.IsNullOrEmpty(InputField_InputField.text))
            {
                var b = await manager.Send_CS_AddStoneRiftMsg(manager.WorldPlayerInfo.PlayerIdx, InputField_InputField.text);
                if (b)
                {
                    ShowMessages();
                }
            }
        }

        private void OnDropSelect(UnityEngine.EventSystems.BaseEventData data)
        {
            string msg = GameDocument.Instance.StrLib[manager.StoneConfig.messgeid[Dropdown_Dropdown.value]];
            InputField_InputField.text = msg;
        }

        //private void OnDropChange(int index)
        //{
        //    Debug.LogError("OnDropChange");
        //    string msg = GameDocument.Instance.StrLib[manager.StoneConfig.messgeid[index]];
        //    InputField_InputField.text = msg;
        //}
    }
}
