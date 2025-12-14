using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using GPCommon;
using System;
using System.Text;
using System.Text.RegularExpressions;

namespace ETHotfix
{
    [UIViewModel("ModifyName", EnumUIType.Window)]
    public partial class ModifyName : UIViewModelBase
    {
        private GPCommon.Timer _timer;
        private DateTime nextTime;
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());

            Ok_ButtonEx.onClick.Add(() =>
            {
                if (!InputField_InputField.text.Equals(string.Empty))
                {
                    GameDocument.Instance.PlayerManager.Altername(InputField_InputField.text, () => Hide());
                }

            });
            InputField_InputField.onValueChanged.Add((input) =>
            {
                //input = input.Replace(" ", "");    //去掉空格
                input = Regex.Replace(input, @"\s", "");
                // byte[] tempByte = Encoding.GetEncoding("GB2312").GetBytes(input.ToCharArray());
                var count=input.GetStringWeight();
                if (count >= 14)
                {
                    InputField_InputField.characterLimit = input.Length;
                    Tip.gameObject.SetActive(true);
                    Tip.text = GameDocument.Instance.StrLib[77];
                }
                else
                {  //在字节数小于限制时重现设置输入上限
                    InputField_InputField.characterLimit = 14;
                    Tip.gameObject.SetActive(false);
                }
                InputField_InputField.text = input;
            });
        }

        protected override void OnShow()
        {
            InputField_InputField.text = string.Empty;
            GameDocument.Instance.PlayerManager.OnNameUpdate += ModifyName_OnNameUpdate;
            ModifyName_OnNameUpdate();
            consumeBar_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, GameDocument.Instance.GameConfig.renameexpend, true, true);
        }

        private void ModifyName_OnNameUpdate()
        {
            nextTime = CommonTools.TimestampToDateTime(GameDocument.Instance.PlayerManager.NextRenameTime);
            var time = nextTime - CommonTools.ServerTime;
            if (time.TotalSeconds > 0)
            {
                Tip.gameObject.SetActive(true);
                Tip.text = string.Format(GameDocument.Instance.StrLib[304], time.Days, time.Hours, time.Minutes);
                _timer.TryKill();
                _timer = GPCommon.Timer.Repeat((float)time.TotalSeconds, 60f, InitTip);
            }
            else
            {
                Tip.gameObject.SetActive(false);
            }
        }

        private void InitTip()
        {
            var time = nextTime - CommonTools.ServerTime;
            if (time.TotalSeconds > 0)
            {
                Tip.gameObject.SetActive(true);
                Tip.text = string.Format(GameDocument.Instance.StrLib[304], time.Days, time.Hours, time.Minutes);
            }
            else
            {
                Tip.gameObject.SetActive(false);
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnNameUpdate -= ModifyName_OnNameUpdate;
            _timer.TryKill();
        }



    }
}
