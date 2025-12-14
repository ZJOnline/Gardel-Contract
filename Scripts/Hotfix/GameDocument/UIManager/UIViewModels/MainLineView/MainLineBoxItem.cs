using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using System.Collections;

namespace ETHotfix
{
    public class MainLineBoxItem : UIControllerBase
    {
        [UIFieldInit("raycast")]
        public SimpleRaycast raycast;
        [UIFieldInit("TipPos")]
        public UnityEngine.GameObject TipPos;
        [UIFieldInit("NextArrow")]
        public CImage NextArrow_Image;
        [UIFieldInit("NextArrow")]
        public DG.Tweening.DOTweenAnimation NextArrow_DOTweenAnimation;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("normalEffect")]
        public UnityEngine.Animation normalEffect;
        [UIFieldInit("normalItem")]
        public UnityEngine.GameObject normalItem;
        [UIFieldInit("baoxiang_guan")]
        public CImage baoxiang_guan;
        [UIFieldInit("baoxiang_kai")]
        public CImage baoxiang_kai;

        public bool MainLineItemIsBattle;

        const string normalAnimation = "ui_ttcz_baoxiang_01";
        const string canGetAwardAnimation = "ui_ttcz_baoxiang_02";
        const string openAnimation = "ui_ttcz_baoxiang_03";

        public LogicNodeInfo logicNodeInfo;
        public Action<LogicNodeInfo> OnClickAction;
        public int PosIndex;
        protected override void OnAwake()
        {

            Button_ButtonEx.onClick.Add(() =>
            {
                if (logicNodeInfo.staus == NodeInfoStaus.UnLock)
                {
                    OnClickAction?.Invoke(logicNodeInfo);
                }
                else
                {

                    Vector3 screenPos = GameDocument.Instance.UIManager.WorldPosToScreen(TipPos.transform.position);
                     SmallTreasureChestFloatTipView.PopTreasureChest(screenPos, TextAnchor.UpperCenter, Vector2.zero, TreasureChestShowItemDatas, 0);
                }
            });

        }
        List<GameManager.TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();
        public void SetLogicNodeInfo(LogicNodeInfo logic)
        {
            logicNodeInfo = logic;
            baoxiang_guan.SetSprite(GameDocument.Instance.StrImgeLib[logic.LineNode.noderes], true);
            baoxiang_kai.SetSprite($"{GameDocument.Instance.StrImgeLib[logic.LineNode.noderes]}_k", true);
            TreasureChestShowItemDatas.Clear();
            raycast.enabled = logic.staus != NodeInfoStaus.Pass;
            NextArrow_DOTweenAnimation.gameObject.SetActive(logic.staus == NodeInfoStaus.UnLock);
            MainLineItemIsBattle = logic.staus == NodeInfoStaus.UnLock;
            switch (logic.staus)
            {
                case NodeInfoStaus.Pass:
                    normalEffect.StopAnimationInLast(openAnimation);
                    break;
                case NodeInfoStaus.Lock:
                case NodeInfoStaus.Hide:
                    normalEffect.Play(normalAnimation);
                    var config = GameDocument.Instance.MainLineManager.GetHotfixConfigByNodePointId(logic.LineNode.id);
                    foreach (var it in config.reward)
                    {
                        if (it.Count == 3)
                        {
                            TreasureChestShowItemDatas.Add(new TreasureChestShowItemData(it[0], it[1], it[2], TreasureChestTag.None, it[2], it[2]));
                        }
                    }
                    break;
                case NodeInfoStaus.UnLock:
                    normalEffect.Play(canGetAwardAnimation);
                   
                    break;
            }


        }

        public IEnumerator ShowUnLockAnim()
        {
            NextArrow_DOTweenAnimation.gameObject.SetActive(true);
            normalEffect.Play(canGetAwardAnimation);
            MainLineItemIsBattle = true;
            yield return MianlineAnim.EndFlag;
        }

        public IEnumerator ShowPassAnim()
        {
            raycast.enabled = false;
            NextArrow_DOTweenAnimation.gameObject.SetActive(false);
            normalEffect.StopAnimationInLast(openAnimation);
            yield return MianlineAnim.EndFlag;
        }
    }
}
