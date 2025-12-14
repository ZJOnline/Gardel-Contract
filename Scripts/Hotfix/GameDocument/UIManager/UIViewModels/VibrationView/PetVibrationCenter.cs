/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 9:42:07
* 文件名：PetVibrationCenter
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
using manager = ETHotfix.VibrationManager;

namespace ETHotfix
{
    /// <summary>
    /// 新共鸣系统宠物详情界面控件
    /// </summary>
    public class PetVibrationCenter : UIControllerBase, IPetCenterComp
    {
        [UIFieldInit("Content")]
        public ETHotfix.UIControlPool Content_UIControlPool;
        [UIFieldInit("Content")]
        public UnityEngine.UI.VerticalLayoutGroup Content_VerticalLayoutGroup;
        [UIFieldInit("Content")]
        public UnityEngine.UI.ContentSizeFitter Content_ContentSizeFitter;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;
        [UIFieldInit("window")]
        public UnityEngine.GameObject window;



        List<VibrationInfo> list = new List<VibrationInfo>();
        Dictionary<int, List<VibrationNeedPet>> vibrationNeedPets = new Dictionary<int, List<VibrationNeedPet>>();

        private void SetInfo(PetInfo petInfo)
        {
            ScrollView.verticalNormalizedPosition = 1;

            if (petInfo.IsMap)
            {
                list = manager.Ins.GetMapVibrationOfPet(petInfo.Id);
                vibrationNeedPets.Clear();
            }
            else
            {
                vibrationNeedPets.Clear();
                var dic = manager.Ins.GetAllVibrationOfPet(petInfo);
                if (list != null)
                {
                    list.Clear();
                }
                else
                {
                    list = new List<VibrationInfo>();
                }
                foreach (var item in dic)
                {
                    vibrationNeedPets.Add(item.Key.Cfg.id, item.Value);
                    list.Add(item.Key);
                }

            }
            if (list.Count == 0)
            {
                NoItemTip.gameObject.SetActive(true);
                window.gameObject.SetActive(false);
                return;
            }

            NoItemTip.gameObject.SetActive(false);
            window.gameObject.SetActive(true);

            list = list.OrderByDescending((s) => s.Cfg.id).ToList();
            Content_UIControlPool.UpdateList<VibrationInfo, PetVibrationItem>(list, (s) => s.SetInfo(petInfo.Id, petInfo.IsMap ? null : vibrationNeedPets));
        }

        public void ShowAndSetData(PetCommonData petCommonData)
        {
            SetInfo(petCommonData.GetPetInfo());
            Show();
        }


        public void HideComp()
        {
            Hide();
        }
    }
}