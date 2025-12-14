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
    public partial class AwakeLvlItem : UIControllerBase, IUIPool<AwakeLvlData>, ILoopListItem<AwakeLvlData>
    {
        [UIFieldInit("Image")]
        public UnityEngine.UI.Image Image;
        [UIFieldInit("Lvl")]
        public GameClass.UI.LocalizationText Lvl;
        [UIFieldInit("PropertyNumber")]
        public UnityEngine.UI.Text PropertyNumber;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;

        public AwakeLvlData data;

        protected override void OnAwake()
        {
        }
        protected override void OnShow()
        {
            if (effect != null)
                effect.SetActive(false);
        }
        protected override void OnHide()
        {
        }
        private void SetInfo(AwakeLvlData data)
        {
            this.data = data;
            Lvl.text = data.nameStr;
            PropertyNumber.text = data.numberString;
            if (data.isLock)
            {
                Image.SetSprite(UISpriteLoader.PetView._cw_di_hui, true);
            }
            else
            {
                Image.SetSprite(UISpriteLoader.UIBase2._vip_di_lingxing, true);
            }
        }

        public void PoolSetData(AwakeLvlData data)
        {
            SetInfo(data);

        }

        public void SetData(AwakeLvlData data)
        {
            SetInfo(data);
        }
        public async void PlayEffect()
        {
            Debug.Log("playEffect");
            effect.gameObject.SetActive(true);
            //await 1f;
            //effect.gameObject.SetActive(false);
        }
    }
    public struct AwakeLvlData
    {
        public int lvl;
        public string nameStr;
        public string numberString;
        public bool isLock;
    }
}