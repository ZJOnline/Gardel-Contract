using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using Excel;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using System.Linq;
using GPCommon;

namespace ETHotfix
{
    public class ORItemRelease : UIControllerBase, ILoopListItem<OfferRewardData>
    {
        [UIFieldInit("ImageGrade")]
        public CImage ImageGrade;
        [UIFieldInit("StarArray")]
        public List<CImage> StarArray;
        [UIFieldInit("ItemArray")]
        public List<ETHotfix.CommItem> ItemArray;
        [UIFieldInit("ORBossInfo")]
        public ETHotfix.ORBossInfo ORBossInfo;
        [UIFieldInit("TextTime")]
        public GameClass.UI.LocalizationTextEx TextTime;
        [UIFieldInit("ImageIcon")]
        public CImage ImageIcon_Image;
        [UIFieldInit("ImageIcon")]
        public UnityEngine.UI.LayoutElement ImageIcon_LayoutElement;
        [UIFieldInit("TextConsume")]
        public GameClass.UI.LocalizationTextEx TextConsume;
        [UIFieldInit("ButtonChallenge")]
        public CImage ButtonChallenge_Image;
        [UIFieldInit("ButtonChallenge")]
        public ButtonEx ButtonChallenge_ButtonEx;
        [UIFieldInit("TextNum")]
        public GameClass.UI.LocalizationTextEx TextNum;

        private OfferRewardData data;

        private GPCommon.Timer timer;

        protected override void OnAwake()
        {
            ButtonChallenge_ButtonEx.onClick.Add(OnChallenge);
        }

        public void SetData(OfferRewardData _data)
        {
            data = _data;
            //星级
            for (int i = 0; i < StarArray.Count; i++)
            {
                if(i < data.Star)
                {
                    StarArray[i].gameObject.SetActive(true);
                }
                else
                {
                    StarArray[i].gameObject.SetActive(false);
                }
            }
            //奖励
            var rewards = data.Boss.Reward.ToList();
            for (int i = 0; i < ItemArray.Count; i++)
            {
                if(i < rewards.Count)
                {
                    ItemArray[i].gameObject.SetActive(true);
                    ItemArray[i].SetData(new RewardView(rewards[i]));
                }
                else
                {
                    ItemArray[i].gameObject.SetActive(false);
                }
            }
            //boss信息处理
            ORBossInfo.SetData(data.Boss);
            TextNum.text = data.WinCount + "/3";
            //倒计时和过期时间检测
            if (timer != null)
            {
                timer.TryKill();
            }
            TimeSpan ts = CommonTools.TimestampToDateTime(data.EndTime) - CommonTools.ServerTime;
            TextTime.text = ts.ToStr();
            timer = GPCommon.Timer.EndlessRepeat(1, () =>
            {
                ts = CommonTools.TimestampToDateTime(data.EndTime) - CommonTools.ServerTime;
                TextTime.text = ts.ToStr();
                if (data.EndTime <= CommonTools.CurrentTimestamp)
                {
                    //过期，需要处理
                    GameDocument.Instance.OfferRewardManager.OtherTaskTimeOut(data.Id);
                    timer.TryKill();
                }
            });
            //消耗处理
            OfferReward config = GameDocument.Instance.ExcelLoader.GetExcelData<OfferReward>()["id"][data.Grade];
            if (config == null)
            {
                Debug.LogError("检查OfferReward配置，不存在id=" + data.Grade);
                return;
            }
            RewardView rv = new RewardView(config.acceptconsume);
            ImageIcon_Image.SetSprite(rv.Icon);
            TextConsume.text = GameDocument.Instance.BagManager.GetItemNumber(rv.Id).ToKMString() + "/" + rv.Num.ToKMString();
        }

        private void OnChallenge()
        {
            //需要增加一个次数判定
            if (GameDocument.Instance.GameConfig.offerreward_daylimit <= GameDocument.Instance.OfferRewardManager.DayFight)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1810009]
                    /*"今日已达悬赏奖励领取上限，继续接收悬赏将不再获得奖励，请问是否继续?"*/, MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                 {
                     if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                     {
                         Chanllege();
                     }
                 });
            }
            else
            {
                Chanllege();
            }
        }

        private void Chanllege()
        {
            OfferReward config = GameDocument.Instance.ExcelLoader.GetExcelData<OfferReward>()["id"][data.Grade];
            var rv = new RewardView(config.acceptconsume);
            if (GameDocument.Instance.BagManager.GetItemNumber(rv.Id) < rv.Num)
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[4118], rv.Name));
                return;
            }
            if (GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneOfferReward] == null || GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneOfferReward].PetMap.FirstOrDefault(s => s != null && s.PetIdx != null) == null)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9311], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        //是否使用主线编队
                        var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                        view.SetEnterType(BattleSubTypeEnum.BsteOfferReward, TeamTypeEnum.TteOfferReward);
                        view.UseMainLineBestTeam();
                    }
                });
            }
            else
            {
                GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetData(BattleSubTypeEnum.BsteOfferReward, data.Boss.FightMakeId, data.Id);
            }
        }

        protected override void OnHide()
        {
            timer.TryKill();
        }
    }
}
