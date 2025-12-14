using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class ResourceBattleItem : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("Name")]
        public Text Nametext;
        [UIFieldInit("ResourceBattleItem")]
        public Image Res;
        [UIFieldInit("ResourceBattleItem")]
        public Button btn;

        [UIFieldInit("Count")]
        public Text CountText;

        [UIFieldInit("reward")]
        public Image rewardImg;

        [UIFieldInit("reward")]
        public FloatTipInvoker rewardtip;

        [UIFieldInit("Lock")]
        public GameObject lockGo;

        [UIFieldInit("Effect")]
        public GameObject EffectGo;

        [UIFieldInit("LockText")]
        public Text locktext;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        
        
        private int numIndex;
        private UIEffectObject effectObj;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.ResourceBattle_ArtifactBattle };

        public IPointerClickHandler InterableUI => btn;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (CanHeedtype.Contains(heedCallType))
            {
                return numIndex == 3;
            }

            return false;
        }

        public void SetData(int i)
        {
            numIndex = i;
            var conf = GameDocument.Instance.ResourceBattleManager.GetResourceCopyConfigbyId(i);
            if (conf != null)
            {
                var reward = CommonTools.GetRewardView(conf.showreward);
                rewardImg.gameObject.SetActive(reward.Count > 0);
                if (reward.Count > 0)
                {
                    rewardImg.SetSprite(reward[0].Icon);
                    rewardtip.TitleStrID = reward[0].TipTitleId;
                    rewardtip.ContentStrID = reward[0].TipId;
                    //item.SetData(reward[0]);
                }

                var items = GameDocument.Instance.ResourceBattleManager.CustomResourceCopyDic[conf.id];
                Nametext.text = $"<color=#{conf.textcolor}>{GameDocument.Instance.StrLib[conf.copyname]}</color>";
                Res.SetSprite(conf.res, true);
                if (items.Count > 0)
                {
                    EnumFunction fun = EnumFunction.RelicsRes;
                    switch (conf.id)
                    {
                        case 1: fun=EnumFunction.RelicsRes; break;
                        case 2: fun = EnumFunction.SoulRes; break;
                        case 3: fun = EnumFunction.ArtifactRes; break;
                        case 4: fun = EnumFunction.RuinsRes; break;
                        case 5: fun = EnumFunction.GoldenRes; break;
                    }
                    lockGo.SetActive(GameDocument.Instance.PlayerManager.FunctionLockStatus(fun));
                    locktext.text = CommonTools.GetFunctionUnLcokTip(fun);
                }
                if (effectObj == null && lockGo.activeSelf == false && !string.IsNullOrEmpty(conf.effect))
                {
                    effectObj = CreateUIEffect(conf.effect, EffectGo.transform);
                }
                btn.onClick.Add(() =>
                {
                    if (lockGo.activeSelf)
                    {
                        TipsView.ShowTipsView(locktext.text);
                    }
                    else
                    {
                        GameDocument.Instance.UIManager.ShowUI<ResourceBattleMessagebox>().SetData(conf);
                    }

                });
                if (GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic.ContainsKey(conf.id))
                {
                    var resCopy = GameDocument.Instance.ResourceBattleManager.ResCopyResponseDic[conf.id];
                    CountText.text = $"<color=#{conf.textcolor}>{resCopy.BuyTimes + conf.challengetimes - resCopy.ChallengeTimes}/{resCopy.BuyTimes + conf.challengetimes}</color>";
                }
                else
                {
                    CountText.text = $"<color=#{conf.textcolor}>{ conf.challengetimes}/{ conf.challengetimes}</color>";
                }
                CountText.gameObject.SetActive(!lockGo.activeSelf);
                
                comRedPoint.SetPoint(RedTreeNodeName.RESOURCEBATTLE_RESTYPE1_LEAF, conf.id.ToString());
            }

        }

        public void UpdataShow()
        {
            SetData(numIndex);
        }
    }

}

