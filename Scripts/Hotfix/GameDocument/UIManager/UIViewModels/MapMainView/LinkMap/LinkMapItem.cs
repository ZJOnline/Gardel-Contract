/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/10 15:02:00
* 文件名：LinkMapItem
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
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 链接图鉴item
    /// </summary>
    public class LinkMapItem : UIControllerBase, ILoopListItem<LinkConfig>
    {
        [UIFieldInit("pets")]
        public List<CImage> pets;
        [UIFieldInit("bg")]
        public CImage bg;
        [UIFieldInit("name")]
        public UnityEngine.UI.Text name;
        [UIFieldInit("button")]
        public ButtonEx button_ButtonEx;
        [UIFieldInit("button")]
        public SimpleRaycast button_SimpleRaycast;
        [UIFieldInit("button")]
        public CImage button_Image;
        [UIFieldInit("node")]
        public UnityEngine.GameObject node;
        [UIFieldInit("lock")]
        public CImage lockImage;


        LinkConfig m_cfg;
        PetMapManager manager;
        /// <summary>
        /// 是否是cfg模式：即全部显示
        /// </summary>
        bool isCfg = false;
        Color darkColor = new Color(0.3f, 0.3f, 0.3f);
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetMapManager;
            button_ButtonEx.onClick.Add(OnLookMap);
        }

        private void OnLookMap()
        {
            GameDocument.Instance.UIManager.ShowUI<LinkMapInfoView>().SetInfo(m_cfg);
        }

        protected override void OnShow()
        {
            manager.UpdatePetCollectAction += Manager_UpdatePetCollectAction;
        }
        protected override void OnHide()
        {
            manager.UpdatePetCollectAction -= Manager_UpdatePetCollectAction;
        }

        private void Manager_UpdatePetCollectAction()
        {
            SetView();
        }
        void SetView()
        {

            bool isGetAllPet = true;
            foreach (var pet in pets)
            {
                pet.gameObject.SetActive(false);
            }
            for (int i = 0; i < m_cfg.petpos.Count; i++)
            {
                int index = (int)m_cfg.petpos[i][2];
                string petIcon = m_cfg.peticons[i];

                Vector3 petPos = new Vector3(m_cfg.petpos[i][0], m_cfg.petpos[i][1]);
                pets[i].gameObject.SetActive(true);
                pets[i].SetSprite(petIcon, true);
                pets[i].rectTransform.anchoredPosition = petPos;

                if (isCfg)
                {
                    // pets[i].Recovery();
                    pets[i].color = Color.white;
                }
                else
                {
                    if (manager.CollectedPets.Contains(m_cfg.needpet[index]))
                    {
                        // pets[i].Recovery();
                        pets[i].color = Color.white;
                    }
                    else
                    {
                        // pets[i].SetUIGray();
                        pets[i].color = darkColor;
                        isGetAllPet = false;
                    }
                }
            }
            bg.SetSprite(m_cfg.bgicon);
            if (isGetAllPet || isCfg)
            {
                node.RecoveryInChildren();
                // bg.Recovery();
                bg.color = Color.white;
                name.text = GameDocument.Instance.StrLib[m_cfg.name];
                lockImage.gameObject.SetActive(false);
            }
            else
            {
                string content = CommonTools.Html2Text(GameDocument.Instance.StrLib[m_cfg.name]);
                name.text = content;
                node.SetUIGrayInChildren();
                // bg.SetUIGray();
                bg.color = darkColor;
                lockImage.gameObject.SetActive(true);
            }
        }

        public void SetData(LinkConfig data)
        {
            isCfg = false;
            m_cfg = data;
            SetView();
        }
        public void SetCfg(LinkConfig data)
        {
            isCfg = true;
            m_cfg = data;
            SetView();
        }
    }
}