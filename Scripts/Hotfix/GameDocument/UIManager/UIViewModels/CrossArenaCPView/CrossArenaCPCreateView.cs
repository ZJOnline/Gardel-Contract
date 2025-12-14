/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:12:41
* 文件名：CrossArenaCPCreateView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 新擂台赛创建组队大厅界面
    /// </summary>
    [UIViewModel("CrossArenaCPCreateView", EnumUIType.Window)]
    public partial class CrossArenaCPCreateView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Ok_ButtonEx.onClick.Add(OnClick);
            autoAgreeJoinToggle_SimpleToggle.ChoesIt();
        }

        private void OnClick()
        {
            string input = teamName_InputField.text;
            if (input.Length == 0)
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[100010059]);
                return;
            }
            //input = input.Replace(" ", "");    //去掉空格
            input = Regex.Replace(input, @"\s", "");
            // byte[] tempByte = Encoding.GetEncoding("GB2312").GetBytes(input.ToCharArray());
            var count = input.GetStringWeight();
            if (count >= 14)
            {
                teamName_InputField.text = string.Empty;
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[77]);
            }
            else
            {  //在字节数小于限制时重现设置输入上限
                long ability = 1;
                if (long.TryParse(ability_InputField.text, out ability))
                {
                    GameDocument.Instance.CrossArenaCPManager.ReqCreateCpTeam(input, ability, autoAgreeJoinToggle_SimpleToggle.IsOn);
                    Hide();
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[80021]);
                }
            }
        }
        const string one = "1";
        protected override void OnShow()
        {
            ability_InputField.text = one;
            teamName_InputField.text = string.Empty;
        }
        protected override void OnHide()
        {
        }
    }
}