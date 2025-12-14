using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;

namespace ETHotfix
{
    public class MainLineTrackBtnController : UIControllerBase
    {

        [UIFieldInit("Button")]
        public SimpleRaycast Button_SimpleRaycast;
        [UIFieldInit("Button")]
        public ButtonEx Button_ButtonEx;
        [UIFieldInit("RewardNode")]
        public UnityEngine.Animation RewardNode;
        [UIFieldInit("TipNode")]
        public UnityEngine.Animation TipNode;
        [UIFieldInit("TipText")]
        public GameClass.UI.LinkImageText TipText;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("node")]
        public UnityEngine.GameObject node;


        private int CurNodeId;
        protected override void OnAwake()
        {
            Button_ButtonEx.onClick.Add(() =>
            {
                if (CurNodeId > 0)
                {
                    GameDocument.Instance.MainLineManager.CsClaimmainlineAdditionRewards(CurNodeId);
                }
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.AdditionRewardsAction += InitInfo;
            InitInfo();
        }

        private void InitInfo()
        {
            node.gameObject.SetActive(GameDocument.Instance.MainLineManager.ShowRewards.Count > 0);
            if (GameDocument.Instance.MainLineManager.ShowRewards.Count > 0)
            {
                var tempNodeId = GameDocument.Instance.MainLineManager.ShowRewards.Keys.First();
                var rewardView = GameDocument.Instance.MainLineManager.ShowRewards[tempNodeId];
                if (rewardView != null)
                {
                    CurNodeId = tempNodeId;
                    CommItem.SetData(rewardView);
                    if (GameDocument.Instance.MainLineManager.PassCheckNode.Contains(CurNodeId))
                    {
                        CommItem.OpenEffect(1);
                    }
                    else
                    {
                        CommItem.CloesEffect();
                    }
                  
                    RewardNode.gameObject.SetActive(GameDocument.Instance.MainLineManager.PassCheckNode.Contains(CurNodeId));
                    TipNode.gameObject.SetActive(!GameDocument.Instance.MainLineManager.PassCheckNode.Contains(CurNodeId));
                    TipText.text = $"{string.Format(GameDocument.Instance.StrLib[3677].TrimEnd(), CurNodeId - GameDocument.Instance.MainLineManager.MainLineHookCheckNode)}";
                    Button_ButtonEx.gameObject.SetActive(GameDocument.Instance.MainLineManager.PassCheckNode.Contains(CurNodeId));
                }
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.AdditionRewardsAction -= InitInfo;
        }
    }
}
