/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/20 14:17:19
* 文件名：AvatarIcon_CircleImageControl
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
    /// 【本类功能简述】
    /// </summary>
    public class AvatarIcon_CircleImageControl : UIControllerBase
    {
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public CImage AvatarIcon_CircleImageControl_Image;
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public CircleImageSetter AvatarIcon_CircleImageControl_CircleImageSetter;

        public void SetIcon(string icon)
        {
            AvatarIcon_CircleImageControl_Image.SetSprite(icon);
            AvatarIcon_CircleImageControl_CircleImageSetter.RefreshCircleShader();
        }
    }
}