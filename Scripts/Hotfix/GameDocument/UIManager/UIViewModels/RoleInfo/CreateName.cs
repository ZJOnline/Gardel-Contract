using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System.Text.RegularExpressions;

namespace ETHotfix
{
    [UIViewModel("CreateName", EnumUIType.Window)]
    public partial class CreateName : UIViewModelBase
    {
        protected override void OnAwake()
        {

            Btn_Yellow_ButtonEx.onClick.Add(()=>
            {
                if (InputField_InputField.text.Length>0)
                {
                    Debug.Log((maleToggle.isOn == true ? 1 : 0).ToString());
                    GameDocument.Instance.PlayerManager.CreateName(InputField_InputField.text, maleToggle.isOn == true ? 1 : 0,() => { Hide(); });
                }

            });
            RandName_ButtonEx.onClick.Add(() => 
            {
                InputField_InputField.text = GameDocument.Instance.PlayerManager.RandomName();
            });

            InputField_InputField.onValueChanged.Add((input)=> 
            {
                //input = input.Replace(" ", "");    //去掉空格
                input = Regex.Replace(input, @"\s", "");
                // byte[] tempByte = Encoding.GetEncoding("GB2312").GetBytes(input.ToCharArray());
                var count = input.GetStringWeight();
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

        protected override void OnClickMask()
        {
           
        }

        protected override void OnShow()
        {
            InputField_InputField.text = GameDocument.Instance.PlayerManager.RandomName();
            maleToggle.isOn=true;
        }

    }
}
