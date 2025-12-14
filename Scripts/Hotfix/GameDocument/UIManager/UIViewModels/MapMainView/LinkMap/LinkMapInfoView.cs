/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/10 19:08:45
* 文件名：LinkMapInfoView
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
    public struct LinkMapPetData
    {
        public int BookId;
        public int BuffId;
    }
    /// <summary>
    /// 图鉴链接详情界面
    /// </summary>
    [UIViewModel("LinkMapInfoView", EnumUIType.Window)]
    public partial class LinkMapInfoView : UIViewModelBase
    {
        LinkConfig m_cfg;
        List<LinkMapPetData> mapPetDataList = new List<LinkMapPetData>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        public void SetInfo(LinkConfig cfg)
        {
            m_cfg = cfg;
            mapPetDataList.Clear();
            for (int i = 0; i < m_cfg.needpet.Count; i++)
            {
                int petId = cfg.needpet[i];
            
                int buffId = cfg.bufflist[i];
                LinkMapPetData mapPetData = new LinkMapPetData() { BookId = petId,  BuffId = buffId };
                mapPetDataList.Add(mapPetData);
            }
            pets_UIControlPool.UpdateList<LinkMapPetData, LinkMapInfoView_PetItem>(mapPetDataList);
            skillItems_UIControlPool.UpdateList<LinkMapPetData, LinkMapInfoView_SkillItem>(mapPetDataList);
            unlocktip.text = GameDocument.Instance.StrLib[cfg.unlocktip];
        }
    }
}