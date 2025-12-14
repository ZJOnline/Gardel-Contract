using System;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("TrainingCardFloatTipView", EnumUIType.Window)]
    public partial class TrainingCardFloatTipView : UIViewModelBase, IUIUpdator
    {
        private static readonly int[] QUALITY_PERCENT_TEXT = {3, 2, 1};//3/4特殊处理
        private int popupFrame;
        private Item itemCfg;
        private TrainingManager mgr;
        private TweenerCore<Vector2, Vector2, VectorOptions> moveAni;

        /// <summary>
        /// {quality:weight}
        /// </summary>
        /// <returns></returns>
        private Dictionary<int, int> weightByQuality = new Dictionary<int, int>();

        private int totalWeight;
        public override bool Topmonst => true;
        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }
        protected override void OnAwake()
        {
            Mask.Visible = false;
            mgr = GameDocument.Instance.TrainingManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public static TrainingCardFloatTipView PopView(Vector3 screenPos, TextAnchor aligment, Vector2 offset, int itemId)
        {
            Vector2 pivot = FloatTipView.AnchorToPivot(aligment);
            var view= GameDocument.Instance.UIManager.ShowUI<TrainingCardFloatTipView>();
            view.PopTip(screenPos, pivot, offset, itemId);
            return view;
        }
        private void SetData(int id)
        {
            itemCfg = LogicConfigManager.Instance.Item_id[id];
            if (itemCfg == null)
            {
                Debug.LogError("道具不存在 id=" + id);
                return;
            }
            // TitleTxt.text = GameDocument.Instance.StrLib[itemCfg.name];
            TitleTxt.SetCardPackQuality(itemCfg.quality);
            CountTipsText.text = GameDocument.Instance.StrLib[itemCfg.desc_tips].Format(itemCfg.paramname[1]);
            ProbaPercentText();
        }

        private void AddWeight(int quality, int weight)
        {
            if (!weightByQuality.ContainsKey(quality))
            {
                weightByQuality.Add(quality,0);
            }

            totalWeight += weight;
            weightByQuality[quality] += weight;            
        }
        
        
        private void AddLuckPoolWeight(List<int> list)
        {
            var cfg = LogicConfigManager.Instance.TrainingLuckPool_id[list[0]];
            for (int i = 0; i < cfg.cards.Count; i++)
            {
                var id = cfg.cards[i][0];
                var weight = cfg.cards[i][1];
                var littleCfg = LogicConfigManager.Instance.TrainingLuckPoolLittle_id[id];
                AddWeight(littleCfg.GetQuality(), weight);
            }
        }
        
        private void AddBaseWeight(List<TrainKV> baseWeights)
        {
            if (baseWeights == null)
            {
                return;
            }

            for (int i = 0; i < baseWeights.Count; i++)
            {
                if (!weightByQuality.ContainsKey(baseWeights[i].Key))
                {
                    continue;
                }
                AddWeight(baseWeights[i].Key, baseWeights[i].Vue);
            }
        }
        private void ProbaPercentText()
        {
            weightByQuality.Clear();
            totalWeight = 0;
            List<TrainKV> baseWeights = new List<TrainKV>()
            {
                new TrainKV() {Key = 1, Vue = 0},
                new TrainKV() {Key = 2, Vue = 0},
                new TrainKV() {Key = 3, Vue = 0},
                new TrainKV() {Key = 4, Vue = 0},
            };
            for (int i = 0; i < itemCfg.paramstr.Count; i++)
            {
                AddLuckPoolWeight(itemCfg.paramstr[i]);
            }
            AddBaseWeight(baseWeights);

            int totalPer = 0;
            for (int i = 0; i < PercentTexts.Count; i++)
            {
                var txt = PercentTexts[i];
                var quality = QUALITY_PERCENT_TEXT[i];
                if (weightByQuality.ContainsKey(quality))
                {
                    txt.transform.parent.gameObject.SetActiveEx(true);
                    int p = Mathf.CeilToInt(weightByQuality[quality] * 1.0f / totalWeight * 100.0f);
                    if (totalPer + p <= 100)
                    {
                        txt.text = p + "%";
                        totalPer += p;
                    }
                    else
                    {
                        txt.text = (100 - totalPer) + "%";
                    }
                }
                else
                {
                    txt.transform.parent.gameObject.SetActiveEx(false);
                }
            }
        }
        public void PopTip(Vector3 screenPos, Vector2 pivot, Vector2 offset, int tipId)
        {
            // var contentRect = Node.gameObject.transform as RectTransform;
            // SetData(tipId);
            // var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);
            // popupFrame = Time.frameCount;
            // pivot.x = 1 - pivot.x;
            // pivot.y = 1 - pivot.y;
            // contentRect.pivot = pivot;
            // contentRect.position = pos;
            // contentRect.anchoredPosition += offset;
            // FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
            
            var contentRect = Node.gameObject.transform as RectTransform;
            bool needAnimation = Node.gameObject.activeSelf;
            
            SetData(tipId);

            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(screenPos);

            popupFrame = Time.frameCount;
            
            contentRect.gameObject.SetActive(true);

            pivot.x = 1 - pivot.x;
            pivot.y = 1 - pivot.y;
            contentRect.pivot = pivot;
            var startpos = contentRect.anchoredPosition;
            contentRect.position = pos;
            contentRect.anchoredPosition += offset;
            FloatTipView.ClampToScreenRect(gameObject.transform as RectTransform, contentRect);
            var endPos = contentRect.anchoredPosition;

            if (moveAni != null)
            {
                moveAni.Kill();
                moveAni = null;
            }
            if (needAnimation)
            {
                contentRect.anchoredPosition = startpos;
                moveAni = ILDotween.To(
                    () => contentRect.anchoredPosition,
                    (value) => contentRect.anchoredPosition = value,
                    endPos,
                    0.2f).SetEase(Ease.InOutQuart);
            }            
        }

        public void OnUpdate()
        {
            if (popupFrame != Time.frameCount)//当前帧为弹出帧时,不响应关闭逻辑
            {
                if (Input.GetMouseButtonUp(0))
                {
                    Hide();
                }
            }
        }
    }
}
