/* ========================================================================
* 自动可变高度的组件，到达最大bigNode高度时，使用bigNode高度的组件及使用scrollview，小于bigNode高度的使用samllNode
* 
* 作者：zxl 时间：2022/2/19 15:03:14
* 文件名：AutoHeightTipControl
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
    /// 自动可变高度的组件，到达最大bigNode高度时，使用bigNode高度的组件及使用scrollview，小于bigNode高度的使用samllNode
    /// </summary>
    public class AutoHeightTipControl : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("smallNode")]
        public GameObject smallNode;
        [UIFieldInit("bigNode")]
        public GameObject bigNode;
        private int popupFrame;
        [UIFieldInit("bigScrollView")]
        public UnityEngine.UI.ScrollRect bigScrollView;

        bool needUpdateSize = false;
        private int awaitframeCount = 2;
        private RectTransform smallNodeTran;
        private RectTransform bigNodeTran;
        private float bigHeight;
        /// <summary>
        /// 为true 表示大的scrollview false表示小的node
        /// </summary>
        public System.Action<bool> EndUpdateSize;

        private void HideAllNode()
        {
            smallNode.gameObject.SetActive(false);
            bigNode.gameObject.SetActive(false);
        }

        protected override void OnAwake()
        {
            smallNodeTran = smallNode.transform as RectTransform;
            bigNodeTran = bigNode.transform as RectTransform;
            bigHeight = bigNodeTran.sizeDelta.y;
            HideAllNode();

        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
            HideAllNode();
        }
        public void StartChangeSize()
        {
            smallNode.gameObject.SetActive(true);
            bigNode.gameObject.SetActive(false);
            popupFrame = Time.frameCount;
            needUpdateSize = true;
        }
        public void OnUpdate()
        {
            if (Time.frameCount >= (popupFrame + awaitframeCount) && needUpdateSize)
            {
                UpdateBySize();
            }
        }
        private void UpdateBySize()
        {
            needUpdateSize = false;
            bigNode.gameObject.SetActive(smallNodeTran.sizeDelta.y >= bigHeight);
            smallNode.gameObject.SetActive(smallNodeTran.sizeDelta.y < bigHeight);
            EndUpdateSize?.Invoke(smallNodeTran.sizeDelta.y >= bigHeight);
            if (smallNodeTran.sizeDelta.y >= bigHeight)
            {
                bigScrollView.verticalNormalizedPosition = 1;
            }
        }
    }
}