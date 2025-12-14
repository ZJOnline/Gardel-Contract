using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class EggStageNodeItem : UIControllerBase, IUIPool<IStagePoint>
    {
        bool canGetAward;
        bool hasGetAward;


        [UIFieldInit("LocalText")]
        public GameClass.UI.LocalizationText LocalText;
        [UIFieldInit("baoxiang_kai")]
        public CImage baoxiang_kai;
        [UIFieldInit("baoxiang_guan")]
        public CImage baoxiang_guan_Image;
        [UIFieldInit("baoxiang_guan")]
        public UnityEngine.Animation baoxiang_guan_Animation;
        [UIFieldInit("btn")]
        public ButtonEx btn_ButtonEx;
        [UIFieldInit("btn")]
        public SimpleRaycast btn_SimpleRaycast;
        [UIFieldInit("progressPoint")]
        public CImage progressPoint;



        [UISerializable]
        public string lightPoint = "common_jindutiao_dian1";
        [UISerializable]
        public string blackPoint = "common_jindutiao_dian2";


        public List<string> m_openBoxSprits =
            new List<string> { UISpriteLoader.FestivalBossView._fhj_dan_1_an, UISpriteLoader.FestivalBossView._fhj_dan_2_an,
        UISpriteLoader.FestivalBossView._fhj_dan_3_an};

        public List<string> m_closeBoxSprits = new List<string> { UISpriteLoader.FestivalBossView._fhj_dan_1, UISpriteLoader.FestivalBossView._fhj_dan_2,
        UISpriteLoader.FestivalBossView._fhj_dan_3};

        public System.Action<IStagePoint> ShowAwardAndRefreshViewAction;
        IStageAgent manager;
        IStagePoint data;
        List<GameManager.TreasureChestShowItemData> TreasureChestShowItemDatas = new List<TreasureChestShowItemData>();
        bool isShowEffect = false;
        float effectTime = 0.2f;
        protected override void OnAwake()
        {
            btn_ButtonEx.onClick.Add(OnClick);
        }
        protected override void OnShow()
        {
            isSending = false;
        }
        protected override void OnHide()
        {
        }
        private async void OnClick()
        {
            if (canGetAward)
            {
                ReqGetAward();
            }
            else
            {
                TreasureChestFloatTipView.PopTreasureChest(Input.mousePosition, TextAnchor.UpperCenter, Vector2.zero, TreasureChestShowItemDatas, 0, null);
            }
        }

        bool isSending = false;
        public async void ReqGetAward()
        {
            if (isSending)
                return;
            isSending = true;
            bool isSucess = await manager.ReqClaimStageReward(data.Index);
            if (isSucess)
            {
                ShowAwardAndRefreshViewAction?.Invoke(data);
            }
            isSending = false;
        }
        public void Init(IStageAgent manager, System.Action<IStagePoint> ShowAwardAndRefreshViewAction, List<string> openBoxSprits = null, List<string> closeBoxSprites = null)
        {
            this.manager = manager;
            this.ShowAwardAndRefreshViewAction = ShowAwardAndRefreshViewAction;
            if (openBoxSprits != null)
            {
                m_openBoxSprits = openBoxSprits;
            }
            if (closeBoxSprites != null)
            {
                m_closeBoxSprits = closeBoxSprites;
            }
            UpdateView();
        }
        public void PoolSetData(IStagePoint data)
        {
            this.data = data;
            TreasureChestShowItemDatas.Clear();

            foreach (var it in data.Rewards)
            {
                TreasureChestShowItemDatas.Add(new TreasureChestShowItemData((int)it.RewardType, it.Id, it.Count, TreasureChestTag.None, it.Count, it.Count));
            }
            if (manager != null)
                UpdateView();
        }
        void UpdateView()
        {
            if (data == null)
                return;
            hasGetAward = false;
            canGetAward = false;
            baoxiang_kai.gameObject.SetActive(false);
            baoxiang_guan_Image.gameObject.SetActive(false);
            if (manager.ClaimedProgress.Contains(data.Index))
            {//已领取
                hasGetAward = true;
                baoxiang_kai.gameObject.SetActive(true);
            }
            else if (manager.CurrentProgress >= data.Point)
            {//能够领取
                canGetAward = true;
                baoxiang_guan_Image.gameObject.SetActive(true);
            }
            else
            {
                baoxiang_guan_Image.gameObject.SetActive(true);
            }
            LocalText.text = data.Point.ToString();
            string kaiSprite = string.Empty;
            string guanSprite = string.Empty;
            int spriteCount = m_openBoxSprits.Count;
            int index = manager.Points.IndexOf(data);
            if (index == manager.Points.Count - 1)
            {
                index = spriteCount - 1;//最后一个点取最后一张图
            }
            else
            {
                if (index > 0 && index >= spriteCount - 2)
                {
                    index = Mathf.Max(0, spriteCount - 2);
                }
            }

            kaiSprite = m_openBoxSprits[index];
            guanSprite = m_closeBoxSprits[index];
            baoxiang_kai.SetSprite(kaiSprite);
            baoxiang_guan_Image.SetSprite(guanSprite);
            if (manager.CurrentProgress >= data.Point)
            {
                progressPoint.SetSprite(lightPoint);
            }
            else
            {
                progressPoint.SetSprite(blackPoint);
            }
        }
    }
}