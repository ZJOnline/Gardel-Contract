/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/25 14:53:59
* 文件名：BigDrawCardItem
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
using ETHotfix.PetUtils;
using GPCommon;
using ExcelModelBase;

namespace ETHotfix
{
    /// <summary>
    /// 【本类功能简述】
    /// </summary>
    public class BigDrawCardItem : UIControllerBase
    {
        [UIFieldInit("ka01_ren")]
        public UnityEngine.UI.Image ka01_ren;
        [UIFieldInit("ka01_kuang")]
        public UnityEngine.UI.Image ka01_kuang;
        [UIFieldInit("ka01_faguang")]
        public UnityEngine.UI.Image ka01_faguang;
        [UIFieldInit("ka01_faguang_qianghua")]
        public UnityEngine.UI.Image ka01_faguang_qianghua;
        [UIFieldInit("ka01_suipianNum")]
        public UnityEngine.UI.Text ka01_suipianNum;
        [UIFieldInit("ka01_suipian")]
        public Image suipianImage;
        [UIFieldInit("ka01_donghua")]
        public UnityEngine.Animation glowAnimation;
        [UIFieldInit("ka01_petType")]
        public CImage petTypeImage;
        [UIFieldInit("header")]
        public CImage suipianHeaderImage;
        [UIFieldInit("type")]
        public CImage suipianPetTypeImage;
        [UIFieldInit("ka01_suipianContent")]
        public GameObject suipianContent;
        [UIFieldInit("ka01_suipianContent")]
        public CImage suipianBG;

        public RewardView rewardView;
        Button button;
        FloatTipInvoker floatTipInvoker;
        PetViewManager petManager;
        int quality;
        public System.Action<int> ClickAction;

        public bool isHighQuality;
        public bool isTotal;
        public int keyFrame = 18;//展示详细页面的关键帧事件
        public Action PauseAllAnimAction;
        public Action<int> CallDetailViewAction;//自动展示高质量完整的宠物详细页面
        private PetViewManager petViewManager => GameDocument.Instance.PetViewManager;
        private MultiKeyDictionary<PetFragmentConfig> PetFragmentConfig => GameDocument.Instance.ExcelLoader.GetExcelData<PetFragmentConfig>();
        private MultiKeyDictionary<PetBaseProperties> PetBaseConfig => GameDocument.Instance.ExcelLoader.GetExcelData<PetBaseProperties>();
        private bool isFragment = false;//是否是宠物碎片
        private bool isCommonFragment = false;//是否是通用类型的碎片
        protected override void OnAwake()
        {
            button = gameObject.GetComponent<Button>();
            floatTipInvoker = gameObject.GetComponent<FloatTipInvoker>();
            petManager = GameDocument.Instance.PetViewManager;
            button.onClick.Add(() =>
            {
                if(isCommonFragment)
                {
                    return;
                }
                if (isFragment)
                {
                    PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(rewardView.Id);
                    if (petFragment != null)
                    {
                        ClickAction?.Invoke(petFragment.petid);
                    }
                }
                else
                {
                    ClickAction?.Invoke(rewardView.Id);
                }
            });

            AnimationEventUtil animationEventUtil = glowAnimation.AddAnimationEventUtil();
            animationEventUtil.RegistFunc(PauseAllAnim);
            glowAnimation.clip.AddEventByFrameEx(0, String.Empty);
            animationEventUtil.RegistFunc(CallDetailView);//glow动画开始时进入detailView
            // glowAnimation.AddClipPlayEnd(CallDetailView);//glow动画结束后进入detailView

            // glowAnimation.clip.AddEventByFrameEx(keyFrame, String.Empty);
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        /// <summary>
        /// 是否是宠物碎片
        /// </summary>
        /// <param name="reward"></param>
        /// <returns></returns>
        private bool IsFragment(Reward reward)
        {
            PetFragmentConfig fragmentCfg = PetFragmentConfig["ID"][reward.Id];
            return fragmentCfg != null;
        }

        /// <summary>
        /// 是否是整个宠物
        /// </summary>
        /// <param name="reward"></param>
        /// <returns></returns>
        private bool IsTotalPet(Reward reward)
        {
            PetBaseProperties petBaseProperties = PetBaseConfig["petid"][reward.Id];
            return petBaseProperties != null;
        }

        public void SetReward(Reward reward)
        {
            rewardView = new RewardView(reward);
            PetBaseProperties petBaseCfg = null;
            PetFragmentConfig fragmentCfg = null;

            if (IsFragment(reward))
            {
                //如果是碎片ID
                fragmentCfg = PetFragmentConfig["ID"][reward.Id];

                if (fragmentCfg.petid == 0)
                {
                    //并且是通用碎片
                    isCommonFragment = true;
                }
                else
                {
                    //是普通宠物碎片
                    //将碎片配置转换为PetBase配置
                    petBaseCfg = petViewManager.FindPetCfgByBookId(fragmentCfg.petid);
                    isFragment = true;
                    isCommonFragment = false;
                }
            }
            else if(IsTotalPet(reward))
            {
                //如果是整卡ID
                petBaseCfg = PetBaseConfig["petid"][reward.Id];
                isFragment = false;
                isCommonFragment = false;
            }
            else
            {
                Debug.LogError(String.Format("在配置表PetFragmentConfig和PetBaseProperties里未发现id为{0}的配置", reward.Id));
            }

            if (isCommonFragment)
            {
                //是通用碎片
                ka01_ren.enabled = false;
                suipianContent.SetActive(true);
                PetRarity petRarity = fragmentCfg.debrisrarity.GetRarityInfo();
                ka01_kuang.SetSprite(petRarity.Cfg.drawcardbg);
                suipianBG.SetQualityResBg(petRarity.Index);
                suipianHeaderImage.SetSprite(fragmentCfg.icon1);
                suipianImage.SetSprite(petRarity.Cfg.fragmenticon);
                ka01_suipianNum.text = $"{reward.Count}";
                petTypeImage.SetNotCornerPetType(fragmentCfg.debristype);
                if (fragmentCfg.debristype != 0)
                {
                    suipianPetTypeImage.SetTypeRes(fragmentCfg.debristype);
                }
                else
                {
                    //无种族的通用碎片不展示种族
                    suipianPetTypeImage.gameObject.SetActive(false);
                }
                ka01_faguang.gameObject.SetActiveEx(false);
                ka01_faguang_qianghua.gameObject.SetActiveEx(false);
                isTotal = false;

                floatTipInvoker.TitleStrID = rewardView.TipTitleId;
                floatTipInvoker.ContentStrID = rewardView.TipId;
                floatTipInvoker.enabled = true;
            }
            else
            {
                //不是通用碎片

                PetRarity petRarity = petBaseCfg.startrarity.GetRarityInfo();
                petTypeImage.SetNotCornerPetType(petBaseCfg.pettype);
                ka01_kuang.SetSprite(petRarity.Cfg.drawcardbg);
                bool needConvertFullCard = false;//是否将碎片转换为整卡；紫卡即以上的才转换

                if (petBaseCfg.IsPetCore())
                {
                    //是核心魔灵，展示核心魔灵特效
                    ka01_faguang_qianghua.gameObject.SetActiveEx(true);
                    ka01_faguang.gameObject.SetActiveEx(false);
                    isHighQuality = true;
                    needConvertFullCard = true;
                }
                else if (petRarity.Color >= RarityColorEnum.Purple)
                {
                    //非核心魔灵，但是是高级魔灵，展示特效
                    ka01_faguang.gameObject.SetActiveEx(true);
                    ka01_faguang_qianghua.gameObject.SetActiveEx(false);
                    isHighQuality = true;
                    needConvertFullCard = true;
                }
                else
                {
                    //普通魔灵
                    ka01_faguang.gameObject.SetActiveEx(false);
                    ka01_faguang_qianghua.gameObject.SetActiveEx(false);
                    isHighQuality = false;
                }

                if ((isFragment && reward.Count >= fragmentCfg.amount && needConvertFullCard) || !isFragment)
                {
                    //获得整个魔灵
                    suipianContent.SetActive(false);
                    ka01_ren.enabled = true;
                    ka01_ren.SetSprite(petBaseCfg.half_drawicon);
                    isTotal = true;
                }
                else
                {
                    //获得碎片
                    ka01_ren.enabled = false;
                    suipianContent.SetActive(true);
                    suipianBG.SetQualityResBg(petRarity.Index);
                    suipianHeaderImage.SetSprite(petBaseCfg.petres);
                    suipianPetTypeImage.SetTypeRes(petBaseCfg.pettype);
                    suipianImage.SetSprite(petRarity.Cfg.fragmenticon);
                    ka01_suipianNum.text = $"{reward.Count}";
                    isTotal = false;
                }
                floatTipInvoker.enabled = false;
            }
        }

        /// <summary>
        /// 每张卡每次都会执行
        /// </summary>
        /// <param name="animName"></param>
        /// <param name="cardNum"></param>
        private void PauseAllAnim(string animName, string cardNum)
        {
            if (isHighQuality && isTotal)
            {
                PauseAllAnimAction?.Invoke();
            }
        }

        /// <summary>
        /// 每张卡每次都会执行
        /// </summary>
        /// <param name="animName"></param>
        /// <param name="cardNum"></param>
        private void CallDetailView(string animName, string cardNum)
        {
            AudioManager.PlaySound(500021);
            if (isHighQuality && isTotal)
            {
                //PetFragmentConfig petFragment = GameDocument.Instance.PetViewManager.PetDebrisFindById(rewardView.Id);
                PetFragmentConfig petFragment = PetFragmentConfig["ID"][rewardView.Id];
                if (petFragment != null)
                {
                    CallDetailViewAction?.Invoke(petFragment.petid);
                }
                else
                {
                    PetBaseProperties petBaseProperties = PetBaseConfig["petid"][rewardView.Id];
                    if(petBaseProperties != null)
                    {
                        CallDetailViewAction?.Invoke(petBaseProperties.petid);
                    }
                    else
                    {
                        Debug.LogError("未找到碎片id或petBaseProperties表中petdebrisid字段错误");
                    }
                }
            }
        }

    }
}