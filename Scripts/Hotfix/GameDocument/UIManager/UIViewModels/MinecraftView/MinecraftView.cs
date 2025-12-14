using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using GPCommon;
using System;
using ETHotfix.GameManager;
using System.Linq;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("MinecraftView", EnumUIType.Page)]
    public partial class MinecraftView : UIViewModelBase, IUIUpdator, IRevertableUI
    {
        public override CommonTools.BroadcastType broadcastType => CommonTools.BroadcastType.EMS_AllScene|CommonTools.BroadcastType.EMS_Mine ;

        private List<Transform> m_minePosInfo = new List<Transform>();
        private List<Transform> m_surpricePosInfo = new List<Transform>();
        private Dictionary<Transform, MineObject> m_containShowPos = new Dictionary<Transform, MineObject>();
        private GameObjectPool m_mineObjectPool;
        private GameObject mineObjectTemplate;
        private string abName;
        private Dictionary<MineSurprise, MineCraftView_SurpriseItem> m_runtimeSurpriseItemList = new Dictionary<MineSurprise, MineCraftView_SurpriseItem>();
        private List<Minecraft_EffectTimer> m_runtimeEffectItemUIList = new List<Minecraft_EffectTimer>();
        private RectTransform viewPortRectTrans;

        protected override void OnAwake()
        {
            Mask.Visible = false;

            viewPortRectTrans = viewportFix.transform as RectTransform;

            BackBtn_ButtonEx.onClick.Add(async () =>
            {
                GameDocument.Instance.MinecraftManager.ExistMinecraft();

                //使用场景切换逻辑,释放矿区资源
                await SceneSwitcher.BeginSwitchPagebackUIOnly(LoadingView.ViewStyle.Cloud, LoadingView.ViewSubStyle.None,
                async (setProgress) =>
                {
                    setProgress(1f);
                    await Awaiters.NextFrame;
                });
            });
            DailyProduBtn_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<MineDailyProduView>());

            RecordBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MineFightRecordView>();
            });
            FriendHelpBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MineFriendHelperView>();
            });
            CurrencyBar.SetType(GameManager.MoneyType.Gold);
            CurrencyBar1.SetType(GameManager.MoneyType.Diamond);

            //注册界面矿区位置节点
            for (int i = 0; i < MineNode.transform.childCount; i++)
            {
                var trans = MineNode.transform.GetChild(i);
                m_minePosInfo.Add(trans);
            }
            //注册界面惊喜位置节点
            for (int i = 0; i < SurpriseNode.transform.childCount; i++)
            {
                var trans = SurpriseNode.transform.GetChild(i);
                m_surpricePosInfo.Add(trans);
            }

            var abInfo = GameDocument.Instance.UIManager.GetUIControllerInfo(typeof(MineObject));
            abName = abInfo.UIControllerAssetBundleName;
            var prefabName = abInfo.UIControllerAssetName;
            GameDocument.Instance.UIManager.ResourcesComponent.LoadBundle(abName);
            mineObjectTemplate = GameDocument.Instance.UIManager.ResourcesComponent.GetAsset(abName, prefabName) as GameObject;
            m_mineObjectPool = GameObjectPool.CreateSetScalePool("MineobjectPool", gameObject.transform);

            //设置矿区队伍数据
            var minerTeams = GameDocument.Instance.MinecraftManager.GetAllMineTeams();
            for (int i = 0; i < MinerTeamInfoItem.Count; i++)
            {
                MinerTeamInfoItem[i].Setup(minerTeams[i]);
            }

        }

        protected override void OnShow()
        {
            if (GameDocument.Instance.MinecraftManager.LastOccupyMine == null)
            {
                var contentRect = ContentBg.transform as RectTransform;
                contentRect.anchoredPosition = new Vector2(-contentRect.rect.width / 2, -contentRect.rect.height / 2);
                var viewportRect = (viewport.transform as RectTransform).rect;
                contentRect.anchoredPosition += new Vector2(viewportRect.width / 2, viewportRect.height / 2);
            }
            else
            {
                SetViewportTarget(GameDocument.Instance.MinecraftManager.LastOccupyMine);
            }

            UpdateUI();

            GameDocument.Instance.MinecraftManager.OnFightRecordAddNew += MinecraftManager_OnFightRecordAddNew;
            GameDocument.Instance.MinecraftManager.OnNewSurpriseArrived += AddSurpriseItem;
            GameDocument.Instance.MinecraftManager.OnSurpriseRemoved += RemoveSurpriseItem;
            GameDocument.Instance.MinecraftManager.OnMineBuffUpdated += UpdateBuffItemUIList;

            UpdateMineNodeUI();
        }

        private void UpdateUI()
        {
            ShowUnreadNotify();
            foreach (var surprise in GameDocument.Instance.MinecraftManager.GetMineSurpriseList())
            {
                AddSurpriseItem(surprise);
            }
            UpdateBuffItemUIList();
        }

        private void UpdateBuffItemUIList()
        {
            foreach (var effectItem in m_runtimeEffectItemUIList)
            {
                effectItem.Hide();
            }
            for (int i = 0; i < GameDocument.Instance.MinecraftManager.MineBuffList.Count; i++)
            {
                if (m_runtimeEffectItemUIList.Count <= i)
                {
                    var newItem = CreateChildController<Minecraft_EffectTimer>(UIControllerBase.AssetList.BuffTimerItem, BuffEffectNode_ContentSizeFitter.transform);
                    m_runtimeEffectItemUIList.Add(newItem);
                }

                m_runtimeEffectItemUIList[i].Show();
                m_runtimeEffectItemUIList[i].SetData(GameDocument.Instance.MinecraftManager.MineBuffList[i]);
            }
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MinecraftManager.OnFightRecordAddNew -= MinecraftManager_OnFightRecordAddNew;
            GameDocument.Instance.MinecraftManager.OnNewSurpriseArrived -= AddSurpriseItem;
            GameDocument.Instance.MinecraftManager.OnSurpriseRemoved -= RemoveSurpriseItem;
            GameDocument.Instance.MinecraftManager.OnMineBuffUpdated -= UpdateBuffItemUIList;

            var temp = m_runtimeSurpriseItemList.Keys.ToList();
            foreach (var surprise in temp)
            {
                RemoveSurpriseItem(surprise);
            }
            foreach (var effectTimer in m_runtimeEffectItemUIList)
            {
                effectTimer.Dispose();
            }
            m_runtimeEffectItemUIList.Clear();
        }

        private void RemoveSurpriseItem(MineSurprise removedItem)
        {
            if (m_runtimeSurpriseItemList.ContainsKey(removedItem))
            {
                m_runtimeSurpriseItemList[removedItem].Dispose();
                m_runtimeSurpriseItemList.Remove(removedItem);
            }

            Debug.Log($"移除Surprise:{removedItem.ID}");
        }

        private void AddSurpriseItem(MineSurprise newSurprise)
        {
            if (!m_runtimeSurpriseItemList.ContainsKey(newSurprise))
            {
                var surpriseItem = CreateChildController<MineCraftView_SurpriseItem>(UIControllerBase.AssetList.Mine_SurpriseItem, m_surpricePosInfo[0]);
                surpriseItem.gameObject.transform.localPosition = Vector3.zero;
                m_runtimeSurpriseItemList.Add(newSurprise, surpriseItem);
            }
            m_runtimeSurpriseItemList[newSurprise].SetData(newSurprise, getPosition);

            Debug.Log($"新增Surprise:{newSurprise.ID}");
        }

        private Transform getPosition(int positionIndex)
        {
            if (m_surpricePosInfo.Count > positionIndex)
                return m_surpricePosInfo[positionIndex];

            return default;
        }

        private void MinecraftManager_OnFightRecordAddNew()
        {
            ShowUnreadNotify();
        }

        private void ShowUnreadNotify()
        {
            var notify = GameDocument.Instance.MinecraftManager.GetNotify();
            if (notify != null)
            {
                var strLib = GameDocument.Instance.StrLib;
                string noticeString = null;
                string noticeTitle = null;
                if (notify.IsDefense)
                {
                    if (notify.IsWinner)
                    {
                        noticeTitle = strLib[2289];
                        noticeString = string.Format(strLib[2283], notify.TimeBonus);
                    }
                    else
                    {
                        noticeTitle = strLib[2290];
                        noticeString = strLib[2284];
                    }
                }
                else
                {
                    if (notify.IsWinner)
                    {
                        noticeTitle = strLib[2287];
                        noticeString = string.Format(strLib[2285], notify.TimeBonus);
                    }
                    else
                    {
                        noticeTitle = strLib[2288];
                        noticeString = string.Format(strLib[2286], notify.Name);
                    }
                }

                MessageBox.Invoke(noticeTitle, noticeString, MessageBox.MessageBoxStyleFlag.BTN_OK,
                    (flag) =>
                    {
                        ShowUnreadNotify();
                    });
            }
        }

        public async ETTask SetViewportTarget(Mine target, bool smooth = false)
        {
            var contentRect = ContentBg.transform as RectTransform;
            var targetPos = (m_minePosInfo[target.ID - 1] as RectTransform).anchoredPosition;
            var viewportRect = (viewport.transform as RectTransform).rect;
            var contentEndPosition = new Vector2(-targetPos.x, -targetPos.y) + new Vector2(viewportRect.width / 2, viewportRect.height / 2);
            if (!smooth)
                contentRect.anchoredPosition = contentEndPosition;
            else
                ILDotween.To(
                    () => contentRect.anchoredPosition,
                    (value) => contentRect.anchoredPosition = value,
                    contentEndPosition,
                    0.2f
                    );

            await 0.2f;
        }

        protected override void OnDispose()
        {
            m_mineObjectPool.ClearAll();
            mineObjectTemplate = null;
            GameDocument.Instance.UIManager.ResourcesComponent.UnloadBundle(abName);
        }

        private Vector2 lastContentPos;
        public void OnUpdate()
        {
            if (lastContentPos != ContentBg.rectTransform.anchoredPosition)
            {
                UpdateMineNodeUI();
                lastContentPos = ContentBg.rectTransform.anchoredPosition;
            }
        }

        private void UpdateMineNodeUI()
        {
            for (int i = 0; i < m_minePosInfo.Count; i++)
            {
                var pos = m_minePosInfo[i];
                if (MonoCommonTools.IsContain(viewPortRectTrans, pos))
                {
                    if (!m_containShowPos.ContainsKey(pos))
                    {
                        var mineGo = m_mineObjectPool.Get(mineObjectTemplate, pos);
                        mineGo.transform.localPosition = Vector3.zero;
                        var mine = AddMissingController<MineObject>(mineGo);
                        mine.SetData(GameDocument.Instance.MinecraftManager.GetMineById(i + 1));
                        m_containShowPos.Add(pos, mine);
                    }
                    else
                    {
                        if (m_containShowPos[pos].DataContext == null)
                            m_containShowPos[pos].SetData(GameDocument.Instance.MinecraftManager.GetMineById(i + 1));
                    }
                    pos.gameObject.SetActive(true);
                }
                else
                {
                    if (m_containShowPos.ContainsKey(pos))
                    {
                        m_mineObjectPool.Release(m_containShowPos[pos].gameObject);
                        m_containShowPos.Remove(pos);
                    }
                    pos.gameObject.SetActive(false);
                }
            }
        }

        public async void RevertUI()
        {
            await GameDocument.Instance.MinecraftManager.UpdateMinecraftData();
            UpdateUI();
        }
    }
}
