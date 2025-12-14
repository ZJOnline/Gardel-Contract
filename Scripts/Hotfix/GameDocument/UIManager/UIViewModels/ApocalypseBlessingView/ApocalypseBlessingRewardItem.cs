using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class ApocalypseBlessingRewardItem : UIControllerBase, ILoopListItem<IActivityMission>
    {
        [UIFieldInit("Grid")]
        public ETHotfix.UIControlPool Grid_UIControlPool;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.GridLayoutGroup Grid_GridLayoutGroup;
        [UIFieldInit("Btn_Receive")]
        public ButtonEx Btn_Receive_ButtonEx;
        [UIFieldInit("Btn_Receive")]
        public SimpleRaycast Btn_Receive_SimpleRaycast;
        [UIFieldInit("Value")]
        public UnityEngine.UI.Text Value;
        [UIFieldInit("receiveNode")]
        public UnityEngine.GameObject receiveNode;

        public IActivityMission info;
        public Action<ApocalypseBlessingRewardItem> receiveRewarClick;
        public void SetData(IActivityMission data)
        {
            info = data;
            Btn_Receive_ButtonEx.gameObject.SetActive(data.State == MissionStatusEnum.MseFinished);
            receiveNode.gameObject.SetActive(data.State == MissionStatusEnum.MseFinishedAndClaim);
            Grid_UIControlPool.UpdateList<RewardView, CommItem>(data.RewardList, (it) =>
            {
                if (data.State != MissionStatusEnum.MseFinishedAndClaim)
                { it.OpenEffectByActivity(); }
                else
                {
                    it.CloesEffect();
                }
            });
            Value.text = data.MaxStep.ToString();
        }

        protected override void OnAwake()
        {
            Btn_Receive_ButtonEx.onClick.Add(() =>
            {
                receiveRewarClick?.Invoke(this);
            });
        }
    }
}
