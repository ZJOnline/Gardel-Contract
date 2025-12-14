using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using SuperScrollView;
using System;
using GPCommon;
using System.Collections.Generic;
using Excel;
using DG.Tweening;

namespace ETHotfix
{
    public class ScratchFunPage : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("desStr")]
        public Text DescribTxt;
        [UIFieldInit("remainTimeValue")]
        public Text TextValue;
        [UIFieldInit("CurrencyBar")]
        public CurrecyBar TicketBar;
        [UIFieldInit("RewardGridItemList")]
        public List<CommItem> GridItems;
        [UIFieldInit("EraseController")]
        public UIEraserTexture Eraser;
        /// <summary> 累计刮奖次数 </summary>
        [UIFieldInit("currentNumber")]
        public Text currentNumber;
        /// <summary> 累计刮奖进度条 </summary>
        [UIFieldInit("ScratchProgress")]
        public Slider ScratchProgress;
        /// <summary> 累计奖励UI父节点 </summary>
        [UIFieldInit("Points")]
        public RectTransform BonusParent;
        /// <summary> 中奖记录列表 </summary>
        [UIFieldInit("BingoRecordListView")]
        public LoopListView RecordListView;
        [UIFieldInit("Remaining")]
        public Text Remaining;
        [UIFieldInit("ActivityDetailBtnControl")]
        public ActivityDetailBtnControl ActivityDetailBtnControl;
        [UIFieldInit("OpenOddViewBtn")]
        public Button OpenOddViewBtn;

        private GPCommon.Timer timeRemainTimer;
        private ScratchLotteryParams m_ticketConfig;
        private string m_ticketName;
        private List<ScratchCreditItem> bonusCrediItems = new List<ScratchCreditItem>();

        private ScratchFunActivity activity => GameDocument.Instance.ActivityManager.ScratchActivity;

        protected override void OnAwake()
        {
            Eraser.OnEraseHitPerChanged += Eraser_OnEraseHitPerChanged;
            Eraser.OnInvalidErase += Eraser_OnInvalidErase;
            m_ticketConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.ScratchLotteryParams>()["id"][1];
            var itemConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Item>()["id"][m_ticketConfig.consume[1]];
            m_ticketName = GameDocument.Instance.StrLib[itemConfig.name];

            OpenOddViewBtn.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<ScratchOddsIntroView>());
        }

        private void Eraser_OnInvalidErase()
        {
            TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[2485], m_ticketName));
        }

        private async void Eraser_OnEraseHitPerChanged(float hitPer)
        {
            if (hitPer >= 0.8f)
            {
                var ani = ILDotween.To(
                    () => Eraser.Image.canvasRenderer.GetAlpha(),
                    (x) => Eraser.Image.canvasRenderer.SetAlpha(x),
                    0,
                    0.5f
                    );
                var isSuccess = await activity.ClaimReward();
                if (isSuccess)
                {
                    await Awaiters.Until(
                        () =>
                        {
                            var view = GameDocument.Instance.UIManager.GetUIViewModel<CommGetView>();
                            return view != null && view.UIState != EnumViewState.Shown;
                        });
                    ani.Kill();
                    //关闭奖励显示界面后，刷新界面
                    Refresh();
                }
                else
                {
                    ani.Kill();
                    await activity.RequestServerData();
                    Refresh();
                }
            }
        }

        protected override void OnShow()
        {
            if (activity != null)
            {
                DescribTxt.text = activity.ActivityDescrib;
                ActivityDetailBtnControl.SetDetail(activity);
            }


            UpdateTime();

            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
            timeRemainTimer = GPCommon.Timer.EndlessRepeat(1, UpdateTime);

            activity.OnBingoMessageUpdated += UpdateBingoRecord;

            //设置刮刮乐消耗品数量
            TicketBar.SetType((MoneyType)m_ticketConfig.consume[0], null, m_ticketConfig.consume[1]);


            //设置中将信息
            UpdateBingoRecord();
            //刷新UI
            Refresh();
        }

        private void SetBonusItemUI()
        {
            if (bonusCrediItems.Count == 0)
            {
                float max = activity.GetCumuScratchTimeMaxRecord();
                float width = BonusParent.rect.width;

                var bonusItem = activity.GetCumuScratchBonus();
                foreach (var cumuBonus in bonusItem)
                {
                    var uiItem = CreateChildController<ScratchCreditItem>(UIControllerBase.AssetList.ScratchCreditItem, BonusParent);
                    uiItem.SetData(cumuBonus);
                    bonusCrediItems.Add(uiItem);
                    //计算累计奖励UI在进度条上的排列位置
                    (uiItem.gameObject.transform as RectTransform).anchoredPosition = new Vector3(width * (cumuBonus.TargetTime / max), 0);
                }
            }
            else
            {
                foreach (var uiItem in bonusCrediItems)
                    uiItem.UpdateUI();
            }
        }

        private void Refresh()
        {
            if (activity == null) return;
            Eraser.Image.canvasRenderer.SetAlpha(1);
            //设置刮奖区域
            for (int i = 0; i < GridItems.Count; i++)
            {
                if (activity.RewardGrids.Count - 1 < i) break;
                GridItems[i].SetData(activity.RewardGrids[i]);
            }
            //设置刮奖控件
            Eraser.Reset();
            if (GameDocument.Instance.BagManager.GetItemNumber(m_ticketConfig.consume[1]) < 1)
            {
                Eraser.EnableErase = false;
            }
            else
            {
                Eraser.EnableErase = true;
            }

            //设置累计刮奖次数
            currentNumber.text = activity.CumuScratchTime.ToString();
            //设置刮奖进度条
            int max = activity.GetCumuScratchTimeMaxRecord();
            int current = activity.CumuScratchTime;
            ScratchProgress.maxValue = max;
            ScratchProgress.value = current;
            //设置累计奖励
            SetBonusItemUI();
        }

        private void UpdateBingoRecord()
        {
            var recordList = activity.GetBingoRecord();
            RecordListView.UpdateList<ScratchFunActivity.BingoRecord, ScratchBingoRecordItem>(this, recordList);
        }

        private void UpdateTime()
        {
            if (activity == null) return;

            Remaining.text = GameDocument.Instance.StrLib[activity.State == Activity.EnumActivityState.CommingSoon ? 353 : 1004];
            TextValue.text = activity.GetStateRelativeTimeSpan().GetACTEndCountDown();
        }

        protected override void OnHide()
        {
            activity.OnBingoMessageUpdated -= UpdateBingoRecord;

            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
        }

        AudioSource ad;
        public void OnUpdate()
        {
            if (Eraser.isDrawing && ad == null)
            {
                ad = AudioManager.PlaySound(135, true);
            }
            else if (!Eraser.isDrawing && ad != null)
            {
                ad.Stop(); ad = null;
            }
        }
    }
}
