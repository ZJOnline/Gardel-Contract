using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
namespace ETHotfix
{
    public class DropBtnItem : UIControllerBase
    {
        [UIFieldInit("ItemAdd")]
        public Button ItemAdd;
        [UIFieldInit("ItemEdit")]
        public Button ItemEdit;
        [UIFieldInit("ItemClick")]
        public Button ItemClick;
        [UIFieldInit("ItemText")]
        public Text ItemText;
        [UIFieldInit("ItemImg")]
        public Image ItemImage;
        [UISerializable]
        public bool isImg = false;
        public Action<int> EditAction;

        public delegate void OnClickItemHandle(DropBtnItem sender);
        public event OnClickItemHandle OnClickItem;

        public delegate void OnClickItemAddHandle(DropBtnItem sender);
        public event OnClickItemAddHandle OnClickItemAdd;

        public delegate void OnClickItemEditHandle(DropBtnItem sender);
        public event OnClickItemEditHandle OnClickItemEdit;
        public int Index;
       
        public void InitItem(string _str, int inedx, int Selecindex, bool editShow)
        {
            if (isImg)
            {
                ItemImage.gameObject.SetActive(!_str.Equals(string.Empty));
                ItemImage.SetSprite(_str);
            }
            else
            {
                if (ItemText != null)
                {
                    ItemText.gameObject.SetActive(!_str.Equals(string.Empty));
                    ItemText.text = _str;
                }
            }
            if (ItemAdd != null)
            {
                ItemAdd.gameObject.SetActive(_str.Equals(string.Empty));
                ItemAdd.onClick.Add(() => OnClickItemAdd?.Invoke(this));
            }
            if (ItemEdit != null)
            {
                ItemEdit.onClick.Add(() => OnClickItemEdit?.Invoke(this));
                ItemEdit.gameObject.SetActive(false);
            }

            Index = inedx;

            if (!_str.Equals(string.Empty))
            {
                ItemClick.onClick.Add(() => OnClickItem?.Invoke(this));

                gameObject.SetActive(inedx != Selecindex);
            }
            else
            {
                ItemClick.onClick.Add(() => OnClickItemAdd?.Invoke(this));
            }
        }
        public void UpdateShow(int Selecindex)
        {
            gameObject.SetActive(Index != Selecindex);
        }
        public void OnSelect(int select)
        {
            gameObject.SetActive(Index != select);

        }
    }
}