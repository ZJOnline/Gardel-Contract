/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/1 16:06:41
* 文件名：PetHeadItem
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
    /// 宠物头像
    /// </summary>
    public class PetHeadItem : UIControllerBase
    {
        [UIFieldInit("AvatarIcon")]
        public CImage AvatarIcon_Image;
        [UIFieldInit("AvatarIcon")]
        public CircleImageSetter AvatarIcon_CircleImageSetter;

        public void SetPetInfo(PetInfo petInfo)
        {
            if (petInfo != null)
            {
                AvatarIcon_Image.SetSprite(petInfo.PetConfig.petres);
                AvatarIcon_CircleImageSetter.RefreshCircleShader();
            }
            else
            {
                Hide();
            }
        }
        public void SetPet(string petId)
        {
            var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petId);
            if (petInfo != null)
            {
                SetPetInfo(petInfo);
            }
            else
            {
                Hide();
            }
        }
    }
}