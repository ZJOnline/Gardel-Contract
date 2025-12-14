using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class DrawcardMapItem : UIControllerBase, ILoopListItem<DrawPetLimit>
    {
        [UIFieldInit("lockImg")]
        public CImage lockImg;
        [UIFieldInit("PetItem")]
        public ButtonEx PetItem_ButtonEx;
        [UIFieldInit("lockTip")]
        public UnityEngine.UI.Text lockTip;
        [UIFieldInit("CommPetItemSkin")]
        public ETHotfix.CommPetItem CommPetItemSkin;
        [UIFieldInit("unlockImg")]
        public CImage unlockImg;

        DrawPetLimit m_data;


        PetMapManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetMapManager;
            PetItem_ButtonEx.onClick.Add(OnShowPet);
        }

        private void OnShowPet()
        {
            GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetPetConfigId(m_data.PetId);
        }
        public void SetData(DrawPetLimit data)
        {
            m_data = data;
            var petinfo = manager.FindPetMapByBookId(data.PetId);

            CommPetItemSkin.SetPet(petinfo,true);

            if (data.Limit > 0)//未解锁
            {
                unlockImg.gameObject.SetActive(false);
                lockImg.gameObject.SetActive(true);
                //取消显示lockTip
                // var nodeName = GameDocument.Instance.MainLineManager.GetNodeName(data.Limit);
                // var nodeNameTip = string.Format(ColorStringUtil.Kuohao, nodeName);

                // if (!string.IsNullOrEmpty(nodeName))
                // {
                //     lockTip.text = nodeNameTip;
                // }
                // else
                // {
                //     Debug.LogError($"服务器节点id:{data.Limit}错误，未在配置里找到");
                //     lockTip.text = string.Empty;
                // }
            }
            else if (data.Limit == 0)//没有解锁条件
            {
                unlockImg.gameObject.SetActive(false);
                lockImg.gameObject.SetActive(false);
            }
            else//已解锁
            {
                lockImg.gameObject.SetActive(false);
                unlockImg.gameObject.SetActive(true);
            }

            if (data.IsOwn == 0)
            {
                CommPetItemSkin.gameObject.SetUIGrayInChildren();

            }
            else
            {
                CommPetItemSkin.gameObject.RecoveryInChildren();
            }
        }
    }
}