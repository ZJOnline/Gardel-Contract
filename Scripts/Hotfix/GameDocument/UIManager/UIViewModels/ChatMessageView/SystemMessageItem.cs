using ETHotfix.GameManager;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class SystemMessageItem : UIControllerBase, ILoopListResizableItem<SystemMessage>
    {
        [UIFieldInit("SystemMessageItem")]
        public RectTransform MessageItemRect;

        [UIFieldInit("Left")]
        public GameObject LeftGo;

        [UIFieldInit("TimeGo")]
        public GameObject TimeGo;

 
        [UIFieldInit("LeftText")]
        public LinkImageText LeftText;

        [UIFieldInit("LeftTextBg")]
        public Image LeftTextBg;

        [UIFieldInit("TimeText")]
        public Text TimeText;

        public event Action OnSizeChanged;

        public  void SetData(SystemMessage data)
        {
            if (!data.receiveText.Equals(string.Empty))
            {
                LeftGo.gameObject.SetActive(true);
                TimeGo.gameObject.SetActive(false);
                Image image = null;
                 image = LeftTextBg;
                data.isShow = true;
                LeftText.text = data.receiveText;
                if (image.rectTransform.rect.height > 45)
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 45- 30 + image.rectTransform.rect.height);
                    OnSizeChanged?.Invoke();
                }
                else
                {
                    MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 45f);
                    OnSizeChanged?.Invoke();
                }
            }
            else
            {
                LeftGo.gameObject.SetActive(false);
                TimeGo.gameObject.SetActive(true);
                TimeText.text = data.receiveTime.ToString();
                MessageItemRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 30);
                OnSizeChanged?.Invoke();
            }
        }

    }

}
