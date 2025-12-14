using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.UI;
using UnityEngine.EventSystems;

namespace ETHotfix
{
    public class GrowthTrackBtnController : UIControllerBase, IUIPool<GrowthTrackMissInfo>, IUIPoolIndex, IHeedCallUI
    {
        [UIFieldInit("TipText")]
        public GameClass.UI.LinkImageText TipText;
        [UIFieldInit("TipNode")]
        public UnityEngine.UI.ContentSizeFitter TipNode_ContentSizeFitter;
        [UIFieldInit("TipNode")]
        public UnityEngine.UI.HorizontalLayoutGroup TipNode_HorizontalLayoutGroup;
        [UIFieldInit("Button")]
        public SimpleRaycast Button_SimpleRaycast;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("Name")]
        public UnityEngine.UI.Text Name_Text;
        [UIFieldInit("Name")]
        public UnityEngine.UI.ContentSizeFitter Name_ContentSizeFitter;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("RewardNode")]
        public UnityEngine.GameObject RewardNode;
        [UIFieldInit("TipNode")]
        public UnityEngine.GameObject TipNode;
        [UIFieldInit("AdImage")]
        public GameClass.UI.LocalizationImage AdImage;
        [UIFieldInit("LoginRewardImg")]
        public UnityEngine.UI.Image LoginRewardImg_Image;
        [UIFieldInit("LoginRewardImg")]
        public CircleImageSetter LoginRewardImg_CircleImageSetter;


        private GrowthTrackMissInfo Biginfo;

        private GrowthTrackMissInfo mCurInfo;

        private int mIndex;
        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.GrowthTrack_FirstBtn };

        public IPointerClickHandler InterableUI => Button_ButtonEx;

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.GrowthTrack_FirstBtn)
            {
                return mIndex == 0;
            }
            return false;
        }

        public void PoolSetData(GrowthTrackMissInfo data)
        {
            Biginfo = data;
            var rewards = CommonTools.GetRewardView(data.Mission.finishreward);
            CommItem_CommItem.gameObject.SetActive(rewards.Count > 0);
            if (rewards.Count > 0)
            {
                CommItem_CommItem.SetData(rewards[0]);
                LoginRewardImg_Image.SetSprite(rewards[0].Icon);
                LoginRewardImg_CircleImageSetter.RefreshCircleShader();

                CommItem_CommItem.gameObject.SetActive(rewards[0].Type != RewardTypeEnum.RtePetFragment);
                LoginRewardImg_Image.gameObject.SetActive(rewards[0].Type == RewardTypeEnum.RtePetFragment);
            }
            var config = GameDocument.Instance.GrowthTrackManager.FindGrowthTrackConfigById(Biginfo.GrowthTrackConfigId);
            if (config != null)
            {
                AdImage.gameObject.SetActive(!string.IsNullOrEmpty(config.bigrewardicon));
                AdImage.SetSprite(config.bigrewardicon, true);

            }
            if (GameDocument.Instance.GrowthTrackManager.GrowthTrackMissInfoDic.TryGetValue(Biginfo.GrowthTrackConfigId, out List<GrowthTrackMissInfo> list))
            {
                mCurInfo = list.FirstOrDefault(s => s.Status == MissionStatusEnum.MseUnFinished || s.Status == MissionStatusEnum.MseFinished);

                //这类型的任务都已完成并且已领取完了
                if (mCurInfo == null)
                {
                    mCurInfo = list[list.Count - 1];
                }
            }
            if (mCurInfo != null)
            {
                RewardNode.SetActive(mCurInfo.Status == MissionStatusEnum.MseFinished);
                TipNode.SetActive(mCurInfo.Status == MissionStatusEnum.MseUnFinished);
                //LoginRewardImg_Image.gameObject.SetActive(false);
                if (mCurInfo.Status == MissionStatusEnum.MseUnFinished)
                {
                    var rewardsList = CommonTools.GetRewardView(mCurInfo.Mission.finishreward);
                    if (rewardsList.Count > 0)
                    {
                        string rewardName = string.Empty;

                        rewardName = rewardsList[0].Num > 1 ? $"{rewardsList[0].Name}X{rewardsList[0].Num}" : $"{rewardsList[0].Name}";
                        if (rewardsList[0].Type != RewardTypeEnum.RtePetFragment)
                        {
                            rewardName = rewardsList[0].Num > 1 ? $"::{rewardsList[0].Icon}::{rewardsList[0].Num}": $"::{rewardsList[0].Icon}::";
                        }
 
                        rewardName = rewardName.SetNameByQuality(rewardsList[0].Quality);
                        //CommItem_CommItem.gameObject.SetActive(true);
                        switch ((TargetTypeEnum)mCurInfo.Mission.missiontype)
                        {
                            case TargetTypeEnum.TeeFunctionUnlock:
                                {
                
                                    TipText.text = $"{string.Format(GameDocument.Instance.StrLib[3678], mCurInfo.Point - GameDocument.Instance.MainLineManager.MainLineProgress.AlreadyPassed, GameDocument.Instance.StrLib[mCurInfo.FuctionName])}{rewardName}";
                                }
                                break;
                            case TargetTypeEnum.TtePlayerLvReach:
                                {
                                    TipText.text = $"{string.Format(GameDocument.Instance.StrLib[3680], mCurInfo.Mission.targetcount - GameDocument.Instance.PlayerManager.PlayerLv)}{rewardName}";
                                }
                                break;
                            case TargetTypeEnum.TtePassMianLineChapter:
                                {
                                    TipText.text = $"{string.Format(GameDocument.Instance.StrLib[3677], mCurInfo.Mission.targetcount - GameDocument.Instance.MainLineManager.MainLineHookCheckNode)}{rewardName}";
                                }
                                break;
                            case TargetTypeEnum.TteCumuLogin:
                                {
                                    TipText.text = $"{GameDocument.Instance.StrLib[3679]}{rewardName}";
                                
                                }
                                //CommItem_CommItem.gameObject.SetActive(false);
                                TipNode.gameObject.SetActive(false);
                                //LoginRewardImg_Image.gameObject.SetActive(true);
                                //RewardNode.gameObject.SetActive(false);
                                break;
                            default:
                                break;
                        }
                    }
                }
                //else
                //{
                //    CommItem_CommItem.gameObject.SetActive((TargetTypeEnum)mCurInfo.Mission.missiontype != TargetTypeEnum.TteCumuLogin);
                //    LoginRewardImg_Image.gameObject.SetActive((TargetTypeEnum)mCurInfo.Mission.missiontype == TargetTypeEnum.TteCumuLogin);
                //}
            }
        }

        public void SetIndex(int index)
        {
            mIndex = index;
        }

        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(() =>
            {
                if (mCurInfo != null)
                {
                    GameDocument.Instance.UIManager.ShowUI<GrowthTrackView>().SetData(mCurInfo);
                }
            });
        }
    }
}
