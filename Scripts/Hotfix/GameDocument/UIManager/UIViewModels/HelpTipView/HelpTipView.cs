using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("HelpTipView", EnumUIType.Window)]
    public partial class HelpTipView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            base.OnAwake();
            Ok.onClick.Add(() =>
            {
                Hide();
            });
            startPos = ScrollView.content.transform.localPosition;
        }
        private Vector3 startPos;
        public void ShowView(string content)
        {
            TitleText_LocalizationText.text = GameDocument.Instance.StrLib[971];
            Text_LinkImageText.text = content;
            ScrollView.content.transform.localPosition = startPos;
            ScrollView.verticalNormalizedPosition = 1;//定位到开头
            TextContent.GetComponent<RectTransform>().sizeDelta = new Vector2(TextContent.GetComponent<RectTransform>().sizeDelta.x, Text_LinkImageText.GetComponent<RectTransform>().sizeDelta.y);
        }
        public void ShowView(int titleId, int contentId)
        {
            TitleText_LocalizationText.text = GameDocument.Instance.StrLib[titleId];
            Text_LinkImageText.text = GameDocument.Instance.StrLib[contentId];
            ScrollView.content.transform.localPosition = startPos;
        }
    }
}