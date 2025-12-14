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
using GameClass;

namespace ETHotfix
{
    public partial class ArenaMissionItem : UIControllerBase, ILoopListItem<ArenaMissonData>
    {
        [UIFieldInit("Receive")]
        public UnityEngine.UI.Image Receive;
        [UIFieldInit("ReceiveBtn")]
        public UnityEngine.UI.Image ReceiveBtn_Image;
        [UIFieldInit("ReceiveBtn")]
        public ButtonEx ReceiveBtn_ButtonEx;
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("Description")]
        public GameClass.UI.LinkImageText Description;
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("NotFinshedted")]
        public UnityEngine.UI.Image NotFinshedted_Image;
        [UIFieldInit("NotFinshedted")]
        public ButtonEx NotFinshedted_ButtonEx;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;

        const int speicalType = 76;

        ArenaMissonData data;
        ArenaManager manager;
        List<RewardView> rewardViews = new List<RewardView>();
        public System.Action<ArenaMissonData> ReceiveAction;
        protected override void OnAwake()
        {
            ReceiveBtn_ButtonEx.onClick.Add(OnReceive);
            manager = GameDocument.Instance.ArenaManager;
        }
        private void OnReceive()
        {
            ReceiveAction?.Invoke(data);
        }
        public void SetData(ArenaMissonData data)
        {
            this.data = data;
            switch (data.Statue)
            {
                case MissionStatusEnum.MseExpired:
                    break;
                case MissionStatusEnum.MseUnFinished:
                    NotFinshedted_ButtonEx.gameObject.SetActive(true);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(false);
                    Receive.gameObject.SetActive(false);
                    break;
                case MissionStatusEnum.MseFinished:
                    NotFinshedted_ButtonEx.gameObject.SetActive(false);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(true);
                    Receive.gameObject.SetActive(false);
                    break;
                case MissionStatusEnum.MseFinishedAndClaim:
                    NotFinshedted_ButtonEx.gameObject.SetActive(false);
                    ReceiveBtn_ButtonEx.gameObject.SetActive(false);
                    Receive.gameObject.SetActive(true);
                    break;
            }
            Mission mission = data.Mission;
            progressSlider.value = (float)data.Progress / mission.targetcount;
            string stepString = "(" + mission.targetcount.TargetColorByConCom(data.Progress) + ")";
            if (mission.missiontype == speicalType)
            {
                Description.text = string.Format(GameDocument.Instance.StrLib[mission.missiondesc], mission.addtion);
            }
            else
            {
                Description.text = string.Format(GameDocument.Instance.StrLib[mission.missiondesc], mission.targetcount) + stepString;
            }
            rewardViews.Clear();
            foreach (var rewardView in mission.finishreward)
            {
                rewardViews.Add(new RewardView(rewardView));
            }
            RewardGrid_UIControlPool.UpdateList<RewardView, CommItem>(rewardViews);

            switch (data.Type)
            {
                case ArenaMissionType.Daily:
                    comRedPoint.SetPoint(RedTreeNodeName.ARENADAYMISSIONINS_LEAF, data.Mission.id.ToString());
                    break;
                case ArenaMissionType.Challenge:
                    comRedPoint.SetPoint(RedTreeNodeName.ARENARANKMISSIONINS_LEAF, data.Mission.id.ToString());
                    break;
            }
        }
    }
}