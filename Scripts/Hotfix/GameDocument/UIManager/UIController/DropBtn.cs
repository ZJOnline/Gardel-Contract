using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using UnityEngine.EventSystems;
using GameClass;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;

namespace ETHotfix
{
    public class DropBtn : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("TitleImg")]
        public Image TitleImg;
        [UIFieldInit("Title")]
        public Text TitleText;
        [UIFieldInit("TitleEdit")]
        public Button TitleEdit;
        [UIFieldInit("Button")]
        public Button TitleBtn;
        [UIFieldInit("Content")]
        public GameObject Content;
        [UIFieldInit("Xiala")]
        public GameObject Xiala;
        [UIFieldInit("XialaBg")]
        public UnityEngine.UI.Image XialaBg;


        private List<DropBtnItem> dropBtnItems;
        private int SelectIndex = 0;
        private Action m_noSelectionCallback;
        private TweenerCore<Vector3, Vector3, VectorOptions> doRotatoin;

        public delegate void OnClickItemAddHandle(DropBtnItem sender);
        public event OnClickItemAddHandle OnClickItemAdd;

        public delegate void OnClickItemEditHandle(DropBtnItem sender);
        public event OnClickItemEditHandle OnClickItemEdit;

        public delegate void OnClickItemHandle(DropBtnItem sender);
        public event OnClickItemHandle OnClickItem;

        public delegate ETTask<bool> OnClickItemHandleAsyn(DropBtnItem sender);
        public event OnClickItemHandleAsyn OnClickItemAsyn;
        [UISerializable]
        public bool isImg = false;
        private int popupFrame;

        public void SetImg(bool isImg)
        {
            this.isImg = isImg;
        }
        public void InitStr(List<string> strlist, int selectIndex = 0, bool showAdd = true, string ItemAsset = null, bool EditShow = true, Action noSelectionCallback = null, bool ShowarrowBg = false)
        {
            m_noSelectionCallback = noSelectionCallback;
            Rest();
            if (showAdd)
            {
                strlist.Add(string.Empty);
            }
            SelectIndex = selectIndex;
            dropBtnItems = new List<DropBtnItem>();

            for (int i = 0; i < strlist.Count; i++)
            {
                ItemAsset = ItemAsset ?? DropBtnItem.AssetList.DropBtnItem;
                var item = CreateChildController<DropBtnItem>(ItemAsset, Content.transform);
                item.isImg = isImg;
                item.InitItem(strlist[i], i, selectIndex, EditShow);
                item.OnClickItem += Item_OnClickItem;
                item.OnClickItemAdd += Item_OnClickItemAdd;
                item.OnClickItemEdit += Item_OnClickItemEdit;
                dropBtnItems.Add(item);
            }
            if (selectIndex < strlist.Count)
            {
                if (!isImg)
                {
                    if (TitleText != null)
                        TitleText.text = strlist[SelectIndex];
                }
                else
                {
                    TitleImg.SetSprite(strlist[SelectIndex]);
                }
            }
            TitleBtn.onClick.Add(() =>
           {
               if (dropBtnItems.Count > 1)
               {
                   Content.gameObject.SetActive(!Content.gameObject.activeSelf);
                   popupFrame = Time.frameCount;
                   foreach (var item in dropBtnItems)
                   {
                       item.UpdateShow(SelectIndex);
                   }
                   ArrowAnim();
               }
               else
               {
                   m_noSelectionCallback?.Invoke();
               }
           }
            );
            if (TitleEdit != null)
            {
                TitleEdit.gameObject.SetActive(EditShow);
            }
            TitleEdit?.onClick.Add(() =>
            {
                foreach (var item in dropBtnItems)
                {
                    if (item.Index == SelectIndex)
                    {
                        OnClickItemEdit?.Invoke(item);
                        break;
                    }
                }
            });
            Content.gameObject.SetActive(false);
            if (Xiala != null)
            {
                Xiala.transform.SetRotatoin(0, 0, 180);
            }
            TitleBtn.interactable = dropBtnItems.Count > 1;
            Xiala.gameObject.SetActive(dropBtnItems.Count > 1);
            if (XialaBg != null)
            {
                XialaBg.gameObject.SetActive(false);
                if (ShowarrowBg)
                {
                    XialaBg.gameObject.SetActive(dropBtnItems.Count > 1);
                }
            }

        }
        private void ArrowAnim()
        {
            if (Xiala != null)
            {
                Vector3 vector = new Vector3(0f, 0f, 0);
                Vector3 end = new Vector3(0f, 0f, 180f);
                if (Content.gameObject.activeSelf)
                {
                    vector = new Vector3(0f, 0f, 180f);
                    end = new Vector3(0f, 0f, 0f);
                }
                doRotatoin?.Kill();
                doRotatoin = ILDotween.To(
                    () => vector,
                    (value) =>
                    {
                        vector = value;
                        Xiala.transform.SetRotatoin(value.x, value.y, value.z);
                    },
                    end,
                    0.2f
                    );
            }
        }

        private void Item_OnClickItemEdit(DropBtnItem sender)
        {
            Content.gameObject.SetActive(!Content.gameObject.activeSelf);
            OnClickItemEdit?.Invoke(sender);
        }

        private void Item_OnClickItemAdd(DropBtnItem sender)
        {
            Content.gameObject.SetActive(!Content.gameObject.activeSelf);
            ArrowAnim();
            OnClickItemAdd?.Invoke(sender);
        }

        private async void Item_OnClickItem(DropBtnItem sender)
        {
            Content.gameObject.SetActive(!Content.gameObject.activeSelf);
            ArrowAnim();
            foreach (var item in dropBtnItems)
            {
                item.OnSelect(SelectIndex);
            }
            bool result = true;
            if (OnClickItem != null)
            {
                OnClickItem?.Invoke(sender);
            }
            else if (OnClickItemAsyn != null)
            {
                result = await OnClickItemAsyn(sender);
            }

            if (result)
            {
                if (!isImg)
                {
                    if (TitleText != null)
                        TitleText.text = sender.ItemText.text;
                }
                else
                {
                    TitleImg.sprite = sender.ItemImage.sprite;
                }
                SelectIndex = sender.Index;

            }
        }
        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    if (Content.activeSelf)
                    {
                        Content.SetActive(false);
                        ArrowAnim();
                    }
                }
            }
        }
        public void Rest()
        {
            TitleBtn.onClick.RemoveAllListeners();
            TitleEdit?.onClick.RemoveAllListeners();
            if (dropBtnItems != null)
            {
                foreach (var item in dropBtnItems)
                {
                    item.Dispose();
                }
            }
        }
    }
}
