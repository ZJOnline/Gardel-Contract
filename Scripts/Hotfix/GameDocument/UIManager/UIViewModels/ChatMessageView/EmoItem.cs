using ETHotfix;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
namespace ETHotfix
{
    public class EmoItem : UIControllerBase, ILoopListItem<string>
    {

        [UIFieldInit("Item")]
        public Image image;

        [UIFieldInit("Item")]
        public Button imagebtn;

        public Action<string> ClickAction;
        private string iconName;
        protected override void OnAwake()
        {
            imagebtn.onClick.Add(()=> {
                ClickAction?.Invoke(iconName);
            });
        }
        public void SetData(string data)
        {
            iconName = data;
            image.SetSprite(data);

        }
    }


}
