using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class ClosetPlotControll : UIControllerBase
    {
        [UIFieldInit("ClosePlot")]
        public ButtonEx ClosePlot_ButtonEx;
        [UIFieldInit("ClosePlot")]
        public CImage ClosePlot_Image;
        [UIFieldInit("ClosePlot")]
        public UnityEngine.UI.HorizontalLayoutGroup ClosePlot_HorizontalLayoutGroup;


        public Action ClickAction;
        protected override void OnAwake()
        {
            ClosePlot_ButtonEx.onClick.Add(() =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[10093], GameDocument.Instance.StrLib[10095], MessageBox.MessageBoxStyleFlag.BTN_OK| MessageBox.MessageBoxStyleFlag.BTN_CANCEL,(flag)=> 
                {
                    if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        GameDocument.Instance.PlayerManager.CloseMainlinePlot = true;
                        ClickAction?.Invoke();
                    }
                },null,null,10096);
            });
        }
    }
}
