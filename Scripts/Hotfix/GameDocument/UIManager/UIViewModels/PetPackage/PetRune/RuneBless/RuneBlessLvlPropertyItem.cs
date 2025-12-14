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
    public class RuneBlessLvlPropertyItem : UIControllerBase, IUIPool<RuneExPropertyData>
    {
        [UIFieldInit("PropertyItem")]
        public ETHotfix.RuneNumberProperty PropertyItem_RuneNumberProperty;
        [UIFieldInit("PropertyItem")]
        public UnityEngine.UI.LayoutElement PropertyItem_LayoutElement;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        [UIFieldInit("blessRate")]
        public CImage blessRate;
        [UIFieldInit("blessRateText")]
        public TextEx blessRateText;
        [UIFieldInit("animation")]
        public UnityEngine.Animation animation;
        public RuneExPropertyData PropertyData;

        RuneManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
        }
        protected override void OnShow()
        {

        }
        protected override void OnHide()
        {

        }

        /// <summary>
        /// 成功率
        /// </summary>
        /// <param name="successfulRateLvl"></param>
        public void PlayAnimation(int successfulRateLvl, RuneExPropertyData data)
        {
            if (animation.isPlaying)
            {
                animation.Stop();
            }
            blessRateText.text = GameDocument.Instance.RuneManager.GetRuneBlessRateTag(successfulRateLvl);
            PropertyData = data;
            animation.Play();
            PropertyItem_RuneNumberProperty.PlayBlessEffect(PropertyData.blessLvl,data);
        }

        public void PoolSetData(RuneExPropertyData data)
        {
            PropertyData = data;
            PropertyItem_RuneNumberProperty.SetInfo(data);
            effect.SetActive(false);
            blessRate.gameObject.SetActive(false);
        }
    }
}