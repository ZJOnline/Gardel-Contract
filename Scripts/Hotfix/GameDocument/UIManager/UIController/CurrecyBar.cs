using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GPCommon;
using Excel;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class CurrecyBar : UIControllerBase, IUIPool<List<int>>
    {
        [UIFieldInit("Value")]
        private RollNumberText Value;
        [UIFieldInit("ChargeButton")]
        private Button button;
        [UIFieldInit("CurrentcyIcon")]
        private Image CurrentcyIcon;
        [UIFieldInit("CurrentcyIcon")]
        private FloatTipInvoker CurrentcyIconFloatTip;
        [UIFieldInit("comRedPoint")]
        private RedPoint comRedPoint;
        [UISerializable]
        private MoneyType moneyTpe;
        [UISerializable]
        private int id;
        private MoneyType curType;

        private int subId;
        private Action onClickAtion;

        public GameObject TestGo { get; private set; }
        public static Dictionary<string, int> RefrenceDic = new Dictionary<string, int>();
        static bool isRegister = false;
        public static void RegisterIt()
        {
            isRegister = true;
            ConsoleSetup.LookCurrecyBarReference = Log;
        }
        public static void Log()
        {
            Debug.LogError("==================================我是分割线===========================================>>>>");
            foreach (var it in RefrenceDic)
            {
                Debug.Log(it + ":" + it.Value);
            }
            Debug.LogError("==================================我是分割线===========================================>>>>");
        }
        protected override void OnAwake()
        {
            if (!isRegister)
                RegisterIt();
            if (moneyTpe > 0)
            {
                SetType((MoneyType)moneyTpe, null, id);
            }

            button.onClick.Add(() =>
            {
                onClickAtion?.Invoke();
                if (curType == MoneyType.Gold)
                {
                    GameDocument.Instance.UIManager.ShowUI<ExchangeGold>();
                }
                else if (curType == MoneyType.Coupon)
                {
                    TargetManager.GoToView(TargetView.Recharge);
                }
                else if (curType == MoneyType.Diamond)
                {
                    GameDocument.Instance.ShopManager.ShowDiamondShopView();
                }
                else if (curType == MoneyType.Item)
                {
                    if (subId == (int)ItemIDEnum.ArenaTicket)
                    {
                        GameDocument.Instance.ArenaManager.BuyArenaTicket();
                    }else if (subId == (int)ItemIDEnum.StarrySkyMeta)
                    {
                        TargetManager.GoToView(TargetView.Recharge);
                    }
                }


            });
        }
        public void UpdateCountUI()
        {
            try
            {
                Value.SetNumber((long)m_countGetter?.Invoke(), (s) => (s).ToKMString(), curType.ToString() + subId);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex);
                //Log();
            }
        }
        private void UpdateCountUIGold(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == curType)
                UpdateCountUI();
        }
        private void OnUpdateUICurreny(int acId)
        {
            if (acId == subId)
                UpdateCountUI();
        }

        protected override void OnDispose()
        {
            UnregistEvent();
        }

        private void UnregistEvent()
        {
            GameDocument.Instance.BagManager.OnBagUpdate -= UpdateCountUI;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= UpdateCountUIGold;
            //if (!RefrenceDic.ContainsKey(gameObject.GetGameOjectNodeName()))
            //{
            //    //Debug.Log("Error not find key " + gameObject.GetGameOjectNodeName());
            //    //RefrenceDic.Add(gameObject.GetGameOjectNodeName(), 0);
            //}
            //else
            //{
            //    RefrenceDic[gameObject.GetGameOjectNodeName()]--;
            //}
        }
        private void RegistEvent()
        {
            switch (curType)
            {
                case MoneyType.Gold:
                    GameDocument.Instance.PlayerManager.OnMoneyUpdate += UpdateCountUIGold;
                    break;
                case MoneyType.Diamond:
                    GameDocument.Instance.PlayerManager.OnMoneyUpdate += UpdateCountUIGold;
                    break;
                case MoneyType.Item:
                    GameDocument.Instance.BagManager.OnBagUpdate += UpdateCountUI;
                    break;
                case MoneyType.Coupon:
                    GameDocument.Instance.PlayerManager.OnMoneyUpdate += UpdateCountUIGold;
                    break;
                case MoneyType.HolyWater:
                    GameDocument.Instance.PlayerManager.OnMoneyUpdate += UpdateCountUIGold;
                    break;
            }
        }

        private Func<long> m_countGetter;
        private void Init(string icon, Func<long> countGetter, int title, int content)
        {
            m_countGetter = countGetter;
            CurrentcyIcon.SetSprite(icon);
            Value.SetNumber((long)m_countGetter?.Invoke(), (s) => (s).ToKMString(), curType.ToString() + subId);
            CurrentcyIconFloatTip.TitleStrID = title;
            CurrentcyIconFloatTip.ContentStrID = content;
        }

        public void SetType(MoneyType type, Action action = null, int id = 0)
        {
            if (UIState == EnumViewState.Disposed)
            {
                Debug.LogError("SetType Error=====>>>>>");
                return;
            }
            subId = id;
            curType = type;
            UnregistEvent();
            RegistEvent();
            comRedPoint.SetPoint("");
            button.gameObject.SetActive(false);
            switch (type)
            {
                case MoneyType.Gold:
                    comRedPoint.SetPoint(RedTreeNodeName.GOLDRED_LEAF);
                    Init(
                        UISpriteLoader.Item._icon_moshi,
                        () => GameDocument.Instance.PlayerManager.Gold,
                        TipUtil.GetTip(TipConfigName.jinbi).title,
                        TipUtil.GetTip(TipConfigName.jinbi).tip
                        );
                    button.gameObject.SetActive(true);
                    break;
                case MoneyType.Diamond:
                    Init(
                        UISpriteLoader.Item._common_huobi_zuanshi,
                        () => GameDocument.Instance.PlayerManager.Diamond,
                        TipUtil.GetTip(TipConfigName.moshi).title,
                        TipUtil.GetTip(TipConfigName.moshi).tip
                        );

                    button.gameObject.SetActive(!GameDocument.Instance.GameConfig.islockpayment);
                    break;
                case MoneyType.Item:
                    var item = GameDocument.Instance.ShopManager.ItemFindById(id);
                    Init(
                        item.icon,
                        () =>
                        {
                            BagItem bagItem = GameDocument.Instance.BagManager.GetItemByCfgId(item.id);
                            return bagItem == null ? 0 : bagItem.Num;
                        },
                         item.name,
                         item.tips
                        );
                    if (id == (int)ItemIDEnum.StarrySkyMeta ||id == (int)ItemIDEnum.ArenaTicket || id == (int)ItemIDEnum.OathContract && action != null)
                    {
                        button.gameObject.SetActive(true);
                    }
                    break;
                case MoneyType.Coupon:
                    Init(
                       UISpriteLoader.Item._icon_dianjuan,
                        () => GameDocument.Instance.PlayerManager.Coupon,
                        TipUtil.GetTip(TipConfigName.mojing).title,
                        TipUtil.GetTip(TipConfigName.mojing).tip
                        );
                    button.gameObject.SetActive(!GameDocument.Instance.GameConfig.islockpayment);
                    break;
                case MoneyType.HolyWater:
                    Init(
                        TheWarUtils.GetIcon(SupportIncomingTypeEnum.HolyWater),
                        () => GameDocument.Instance.PlayerManager.HolyWater,
                        TipUtil.GetTip(TipConfigName.shengshui).title,
                        TipUtil.GetTip(TipConfigName.shengshui).tip
                        );
                    button.gameObject.SetActive(false);
                    break;
            }
            onClickAtion = action;
            //if (!RefrenceDic.ContainsKey(gameObject.GetGameOjectNodeName()))
            //{
            //    RefrenceDic.Add(gameObject.GetGameOjectNodeName(), 1);
            //}
            //else
            //{
            //    RefrenceDic[gameObject.GetGameOjectNodeName()]++;
            //}
        }
        /// <summary>
        /// 取消自动设值 使用给定值
        /// </summary>
        /// <param name="countGetter"></param>
        public void OverrideSetNumber(long number)
        {
            UnregistEvent();
            Value.SetNumber(number, (s) => (s).ToKMString(), curType.ToString() + subId);
        }
        /// <summary>
        /// 恢复自动设值
        /// </summary>
        public void RecoveryAutoNumber()
        {
            UnregistEvent();
            RegistEvent();
            Value.SetNumber((long)m_countGetter?.Invoke(), (s) => (s).ToKMString(), curType.ToString() + subId);
        }

        public void PoolSetData(List<int> data)
        {
            SetType((MoneyType)data[0], null, data[1]);
        }
    }
}

