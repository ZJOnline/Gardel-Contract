using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;

namespace ETHotfix
{
    public enum CommonTipEnum
    {
        Title = 3,
        /// <summary>
        /// 宝石，铭文
        /// </summary>
        Inscription = 4,
        /// <summary>
        /// 迷雾森林焦点事件UI逻辑
        /// </summary>
        MistRuleUIFocusEvent = 5,
        /// <summary>
        /// 表示训练营商店祝福卡
        /// </summary>
        TrainingCard = 6,
        /// <summary>
        /// 擂台赛特权模块查看
        /// </summary>
        CrossArenaVip = 7,
        /// <summary>
        /// 迷雾森林移动拖尾特效
        /// </summary>
        MistMoveEffect = 8,
    }
    /// <summary>
    /// 用来处理点击rewardview的数据的展示响应
    /// </summary>
    public partial class RewardViewFloatInvoker : UIControllerBase
    {
        [UIFieldInit("FloatTipInvoker")]
        public FloatTipInvoker FloatTipInvoker_FloatTipInvoker;
        [UIFieldInit("FloatTipInvoker")]
        public SimpleRaycast FloatTipInvoker_SimpleRaycast;
        RewardView rewardView;
        bool isShowInfo = false;
        private int petId;

        public event Action OnClick;
        protected override void OnAwake()
        {
            FloatTipInvoker_FloatTipInvoker.OnClick += FloatTipInvoker_FloatTipInvoker_OnClick;
        }

        private void FloatTipInvoker_FloatTipInvoker_OnClick()
        {
            OnClick?.Invoke();
            if (isShowInfo)
            {
                switch (rewardView.Type)//以下是非浮动界面，所以floattip不会处理，由这个地方处理
                {
                    case RewardTypeEnum.RteGem:
                        GameDocument.Instance.UIManager.ShowUI<PetGemTip>().SetData(rewardView);
                        break;
                    case RewardTypeEnum.RteRune:
                        GameDocument.Instance.UIManager.ShowUI<RuneInformationTip>().SetInfo(rewardView.Id);
                        break;
                    case RewardTypeEnum.RtePetFragment:
                    case RewardTypeEnum.RtePet:
                        if (petId > 0)
                        {
                            GameDocument.Instance.UIManager.ShowUI<PetBriefIinformation>().SetInfo(petId);
                        }
                        break;
                }
            }
        }
        public void SetRewardView(RewardView view, bool isShowInfo)
        {
            this.rewardView = view;
            this.isShowInfo = isShowInfo;
            FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.TextTip;
            switch (rewardView.Type)
            {
                case RewardTypeEnum.RtePet:
                    {
                        petId = rewardView.Id;
                        if (petId == 0 || !isShowInfo)
                        {
                            FloatTipInvoker_FloatTipInvoker.ContentStrID = rewardView.TipId;
                            FloatTipInvoker_FloatTipInvoker.TitleStrID = rewardView.TipTitleId;
                        }
                        else
                        {
                            FloatTipInvoker_FloatTipInvoker.ContentStrID = 0;
                            FloatTipInvoker_FloatTipInvoker.TitleStrID = 0;
                        }
                    }
                    break;
                case RewardTypeEnum.RteRune:
                case RewardTypeEnum.RteGem:
                    FloatTipInvoker_FloatTipInvoker.ContentStrID = 0;
                    FloatTipInvoker_FloatTipInvoker.TitleStrID = 0;
                    FloatTipInvoker_FloatTipInvoker.ParameterId = 0;
                    break;
                case RewardTypeEnum.RtePetFragment:
                    var config = GameDocument.Instance.PetViewManager.PetDebrisFindById(rewardView.Id);
                    if (config != null)
                    {
                        if (config.debristype != 0)
                        {
                            petId = config.petid;
                            if (!isShowInfo || petId != 0)
                            {
                                FloatTipInvoker_FloatTipInvoker.ContentStrID = 0;
                                FloatTipInvoker_FloatTipInvoker.TitleStrID = 0;
                            }
                            else
                            {
                                FloatTipInvoker_FloatTipInvoker.ContentStrID = rewardView.TipId;
                                FloatTipInvoker_FloatTipInvoker.TitleStrID = rewardView.TipTitleId;
                            }

                        }
                        else//位置宠物不展示宠物形象信息
                        {
                            petId = 0;
                            FloatTipInvoker_FloatTipInvoker.ContentStrID = rewardView.TipId;
                            FloatTipInvoker_FloatTipInvoker.TitleStrID = rewardView.TipTitleId;
                        }
                    }
                    break;
                case RewardTypeEnum.RteItem:
                case RewardTypeEnum.RteTrain:
                    if (isShowInfo)
                    {
                        SetTreasure(view.IsShowTreasure);
                    }
                    else
                    {
                        FloatTipInvoker_FloatTipInvoker.ContentStrID = 0;
                        FloatTipInvoker_FloatTipInvoker.TitleStrID = 0;
                        FloatTipInvoker_FloatTipInvoker.ParameterId = 0;
                    }
                    break;
                case RewardTypeEnum.RteNewTitleSystem:
                    FloatTipInvoker_FloatTipInvoker.CommonType = (int)CommonTipEnum.Title;//表示称号系统
                    FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.CommTip;
                    FloatTipInvoker_FloatTipInvoker.Parameters.Clear();
                    if (isShowInfo)
                    {
                        FloatTipInvoker_FloatTipInvoker.Parameters.Add(view.Id);
                    }
                    else
                    {
                        FloatTipInvoker_FloatTipInvoker.ParameterId = 0;
                    }
                    break; ;
                case RewardTypeEnum.RteInscription:
                    FloatTipInvoker_FloatTipInvoker.CommonType = (int)CommonTipEnum.Inscription;//
                    FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.CommTip;
                    FloatTipInvoker_FloatTipInvoker.Parameters.Clear();
                    if (isShowInfo)
                    {
                        FloatTipInvoker_FloatTipInvoker.Parameters.Add(view.Id);
                    }
                    else
                    {
                        FloatTipInvoker_FloatTipInvoker.ParameterId = 0;
                    }
                    break;
                case RewardTypeEnum.RteMistMoveEffect:
                    FloatTipInvoker_FloatTipInvoker.CommonType = (int)CommonTipEnum.MistMoveEffect;
                    FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.CommTip;
                    FloatTipInvoker_FloatTipInvoker.Parameters.Clear();
                    if (isShowInfo)
                    {
                        FloatTipInvoker_FloatTipInvoker.Parameters.Add(view.Id);
                    }
                    else
                    {
                        FloatTipInvoker_FloatTipInvoker.ParameterId = 0;
                    }
                    break;
                default://通用点击，宝石
                    if (isShowInfo)
                    {
                        FloatTipInvoker_FloatTipInvoker.ContentStrID = view.TipId;
                        FloatTipInvoker_FloatTipInvoker.TitleStrID = view.TipTitleId;
                    }
                    else
                    {
                        FloatTipInvoker_FloatTipInvoker.ContentStrID = 0;
                        FloatTipInvoker_FloatTipInvoker.TitleStrID = 0;
                    }
                    break;
            }
        }
        bool isTreasure;
        public void SetTreasure(bool isTreasure)
        {
            if (rewardView.Type != RewardTypeEnum.RteItem && rewardView.Type != RewardTypeEnum.RteTrain)
            {
                return;
            }

            var itemCfg = LogicConfigManager.Instance.Item_id[rewardView.Id];
            if (itemCfg != null && itemCfg.paramname.Equals(ItemParamName.TrainCard))
            {
                FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.CommTip;
                FloatTipInvoker_FloatTipInvoker.CommonType = (int) CommonTipEnum.TrainingCard;//表示训练营商店祝福卡
                FloatTipInvoker_FloatTipInvoker.Parameters.Add(rewardView.Id);
                return;
            }
            if (isTreasure)
            {
                FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.TreasureChestTip;
                FloatTipInvoker_FloatTipInvoker.ParameterId = rewardView.Id;
            }
            else
            {
                FloatTipInvoker_FloatTipInvoker.ContentStrID = rewardView.TipId;
                FloatTipInvoker_FloatTipInvoker.TitleStrID = rewardView.TipTitleId;
                FloatTipInvoker_FloatTipInvoker.floatTipType = FloatTipInvoker.FloatTipType.TextTip;
            }
        }
    }

}