using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using DG.Tweening;

namespace ETHotfix
{
    public class StylishHitPointBar : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("FrontSlider")]
        public Slider FrontSlider;
        [UIFieldInit("BackGraphic")]
        public Graphic BackGraphic;
        [UIFieldInit("BarCount")]
        public Text BarCountTxt;

        /// <summary> 血条总数 </summary>
        public int BarCount { get; private set; }
        /// <summary> 当前血条百分比 </summary>
        public float TopBarPerValue { get; private set; }
        float m_totalValue;
        /// <summary> 每一管血代表数值 </summary>
        public float OneBarValue { get; private set; }
        /// <summary> 血条颜色循环队列 </summary>
        List<Color> BarColorCycle = new List<Color>();
        /// <summary> 当前总值 </summary>
        public float RealTotalValue { get; private set; }
        protected override void OnAwake()
        {
            CalcData();
        }

        public void Setup(float totalValue, float oneBarValue, List<Color> barColorCycle)
        {
            m_totalValue = totalValue;
            OneBarValue = oneBarValue;
            RealTotalValue = totalValue;

            //反向添加颜色队列便于计算
            BarColorCycle.Clear();
            for (int i = barColorCycle.Count - 1; i >= 0; i--)
            {
                BarColorCycle.Add(barColorCycle[i]);
            }

            CalcData();
        }

        public void SetNewTotalValue(float newValue)
        {
            RealTotalValue = newValue;
            if (RealTotalValue < 0) RealTotalValue = 0;
            tweenAni?.Kill();
            tweenAni = ILDotween.To(() => m_totalValue, (x) => { m_totalValue = x; CalcData(); }, RealTotalValue, 0.2f);
        }

        private int cacheBarCount = -1;
        private TweenerCore<float, float, FloatOptions> tweenAni;

        void CalcData()
        {
            if (m_totalValue < 0) m_totalValue = 0;

            //计算血条总数
            BarCount = Mathf.CeilToInt(m_totalValue / OneBarValue);
            if (BarCount != cacheBarCount)
            {
                cacheBarCount = BarCount;
                if (cacheBarCount <= 1)
                    BarCountTxt.text = string.Empty;
                else
                    BarCountTxt.text = $"x{cacheBarCount}";
            }

            //计算顶部血条百分比
            var temp = m_totalValue % OneBarValue;
            if (temp <= 0 && m_totalValue > 0)
                TopBarPerValue = 1;
            else
                TopBarPerValue = temp / OneBarValue;

            //计算前后血条颜色
            var colorIndex = (int)Mathf.Repeat(BarCount + 1, BarColorCycle.Count);
            var frontColor = BarColorCycle[colorIndex];
            colorIndex = (int)Mathf.Repeat(BarCount, BarColorCycle.Count);
            var backColor = BarColorCycle[colorIndex];

            //设置颜色
            FrontSlider.targetGraphic.color = frontColor;
            if (BarCount > 1)
                BackGraphic.color = backColor;
            else
                BackGraphic.color = new Color(0, 0, 0, 0);
            //设置进度
            FrontSlider.value = TopBarPerValue;
        }

        public void OnUpdate()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                Setup(100.6f, 1, new List<Color> { Color.red, Color.green, Color.blue });
            }
            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                if (Input.GetKey(KeyCode.W))
                    SetNewTotalValue(RealTotalValue - 30f);
                else
                    SetNewTotalValue(RealTotalValue - 0.3f);
            }
            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                if (Input.GetKey(KeyCode.W))
                    SetNewTotalValue(RealTotalValue + 30f);
                else
                    SetNewTotalValue(RealTotalValue + 0.3f);
            }
        }
    }
}
