/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/29 14:34:16
* 文件名：CPLinePointItem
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
    public class CpLinePointData
    {
        public int Index;
        public Vector3 eulerAngles;
    }
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class CPLinePointItem : UIControllerBase, IUIPool<CpLinePointData>
    {
        [UIFieldInit("target")]
        public UnityEngine.GameObject target;
        [UIFieldInit("animationlPointItem")]
        public CImage animationlPointItem_Image;
        [UIFieldInit("animationlPointItem")]
        public UnityEngine.Animation animationlPointItem_Animation;
        public float showAnimationTime = 0.5f;

        public void PoolSetData(CpLinePointData data)
        {
            SetInfo(data.eulerAngles, data.Index);
        }

        public void SetInfo(Vector3 eulerAngles, int index)
        {
            gameObject.transform.localEulerAngles = new Vector3(eulerAngles.x, eulerAngles.y, -eulerAngles.z);
            string sprite = string.Empty;
            switch (index)
            {
                case 0:
                    sprite = UISpriteLoader.CrossArenaCPView._zudui_icon_taizi2;
                    break;
                case 1:
                    sprite = UISpriteLoader.CrossArenaCPView._zudui_icon_taizi3;
                    break;
                case 2:
                    sprite = UISpriteLoader.CrossArenaCPView._zudui_icon_taizi4;
                    break;
                default:
                    break;
            }
            animationlPointItem_Image.SetSprite(sprite);
        }
        public async ETTask PlayShowAnimation()
        {
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
            {
                return;
            }
            animationlPointItem_Image.gameObject.SetActive(true);
            animationlPointItem_Animation.Play();
            await showAnimationTime;
            if (TransObjUtil.IsGameObjectNullOrDisable(gameObject))
            {
                return;
            }
        }
        public void HidePoint()
        {
            animationlPointItem_Image.gameObject.SetActive(false);
        }
    }
}