using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class MistPointGoldStoneSelectItem : UIControllerBase
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("emptyNode")]
        public UnityEngine.GameObject emptyNode;
        [UIFieldInit("Node")]
        public UnityEngine.GameObject Node;


        public int CarryId { get; internal set; }
        private bool isChoose;
        public Action<MistPointGoldStoneSelectItem> ClickAction;
        protected override void OnAwake()
        {
            Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn)
                {
                    ClickAction?.Invoke(this);
                }
            });
        }

        public void SetData(int iCarryId, bool choose)
        {
            CarryId = iCarryId;
            isChoose = choose;
            Toggle.isOn = false;
            if (iCarryId!=0)
            {
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][CarryId];
                if (conf != null)
                {
                    var reward = new RewardView(conf.rewardtype, conf.rewardid, 1);
                    Name.text = reward.Name;
                    CommItem.SetData(reward);
                }
            }
            Toggle.gameObject.SetActive(choose);
            Node.gameObject.SetActive(iCarryId!=0);
            emptyNode.gameObject.SetActive(iCarryId==0);
        }

    }
}
