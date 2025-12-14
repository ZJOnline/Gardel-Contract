using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class FarmBiddingItem : UIControllerBase, ILoopListItem<int>
    {
        [UIFieldInit("MineObject")]
        public CImage MineObject_Image;
        [UIFieldInit("MineObject")]
        public ETHotfix.FarmMineUI MineObject_FarmMineUI;
        [UIFieldInit("Button_Look")]
        public CImage Button_Look_Image;
        [UIFieldInit("Button_Look")]
        public ButtonEx Button_Look_ButtonEx;
        [UIFieldInit("PlayerInfo")]
        public UnityEngine.GameObject PlayerInfo;
        [UIFieldInit("Image_Head")]
        public CImage Image_Head;
        [UIFieldInit("Text_Name")]
        public GameClass.UI.LocalizationText Text_Name;
        [UIFieldInit("Toggle")]
        public UnityEngine.UI.Toggle Toggle;
        [UIFieldInit("SeflPrice")]
        public GameClass.UI.LocalizationTextEx SeflPrice;

        private FarmManager manager => GameDocument.Instance.FarmManager;
        private int currentIdx;

        protected override void OnAwake()
        {
            Button_Look_ButtonEx.onClick.Add(OnClick_Look);
            Toggle.onValueChanged.AddListener(async (b) =>
            {
                if (b && manager.MyAuction.FirstIdx != currentIdx)
                {
                    var rb = await manager.Send_CS_FarmMineMark(currentIdx);     //成功之后应该会有MyAuction更新
                    if (!rb)
                    {
                        Toggle.isOn = false;
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000002]);
                    }
                }
                else if (!b && manager.MyAuction.FirstIdx == currentIdx)
                {
                    var rb = await manager.Send_CS_FarmMineMark(currentIdx);
                    if (!rb)
                    {
                        Toggle.isOn = true;
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[1000002]);
                    }
                }
            });
        }

        public void SetData(int idx)
        {
            currentIdx = idx;
            var info = manager.MineDic[idx];
            if (manager.Auction.State == 0)
            {
                //竞拍阶段，自己没出价就显示参考价格，出价就显示竞标价格
                MineObject_FarmMineUI.SetData(info);
                int selfprice = manager.MineSelfPrice(idx);
                if (selfprice == -1)
                {
                    SeflPrice.gameObject.SetActive(false);
                    Toggle.gameObject.SetActive(false);
                }
                else
                {
                    SeflPrice.gameObject.SetActive(true);
                    SeflPrice.text = GameDocument.Instance.StrLib[8919] + ": " + selfprice;
                    Toggle.gameObject.SetActive(true);
                    Toggle.isOn = manager.MyAuction.FirstIdx == idx;
                }
                Button_Look_ButtonEx.gameObject.SetActive(true);
                PlayerInfo.SetActive(false);
            }
            else if (manager.Auction.State == 1)
            {
                //告示阶段
                MineObject_FarmMineUI.SetData(info);
                Toggle.gameObject.SetActive(false);
                Button_Look_ButtonEx.gameObject.SetActive(false);
                SeflPrice.gameObject.SetActive(false);
                if (string.IsNullOrEmpty(info.PlayerIdx))
                {
                    PlayerInfo.SetActive(false);
                }
                else
                {
                    PlayerInfo.SetActive(true);
                    var avatorRes = GameDocument.Instance.PlayerManager.FindAvatarById(info.Avatar);
                    Image_Head.SetSprite(avatorRes);
                    Text_Name.text = info.PlayerName;
                }
            }
        }

        private void OnClick_Look()
        {
            GameDocument.Instance.UIManager.ShowUI<FarmBiddingDetailView>().SetData(currentIdx);
        }
    }
}
