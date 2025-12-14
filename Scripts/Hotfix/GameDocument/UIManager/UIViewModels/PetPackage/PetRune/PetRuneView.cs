using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using ETModel;
using Excel;
using ETHotfix.PetUtils;
using System;
using System.Linq;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    /// <summary>
    /// 装备类型
    /// </summary>
    public enum EquipType
    {
        Rune,
        Gem,
        GemInscription,
    }
    [UIViewModel("PetRuneView", EnumUIType.Page)]
    public partial class PetRuneView : UIViewModelBase, GameClass.UI.IRevertableUI
    {
        private RuneManager manager;
        private StrLib strLib;
        private Rune runeSave;
        private int runePropertyNumbers;
        private PackageRuneItemData pitchOn;
        private bool isPitchOns = true;
        private int count = 0;
        private int runePackageCapacity;
        List<PackageRuneItem.IPackageRuneItemDataContext> packageRuneItem;
        List<PackageRuneItem.IPackageRuneItemDataContext> currentPackageRuneItem;
        int eachLineCount = 6;
        int lineCount = 6;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Rune;
        const int hightRunerarity = 7;
        public PetGemController petGemController;
        public PetGemInscriptionController petGemInscriptionController;
        bool isShowMatrials = true;

        public void ChoesGem()
        {
            goldCurrencyBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.GemStone);
            diamondCurrencyBar.SetType(MoneyType.Gold);
            if (petGemController == null)
            {
                petGemController = CreateChildController<PetGemController>(AssetList.PetGemController, PetGemNode.transform);
            }
            PetRuneNode.SetActive(false);
            PetGemNode.SetActive(true);
            PetGemInscriptionNode.SetActive(false);
        }

        public void ChoesRune()
        {
            PetRuneNode.SetActive(true);
            PetGemNode.SetActive(false);
            PetGemInscriptionNode.SetActive(false);
            goldCurrencyBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.HighRuneExp);
            diamondCurrencyBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.RuneExp);
        }
        public void SetEquipType(EquipType equipType)
        {
            switch (equipType)
            {
                case EquipType.Rune:
                    PetRune_CommToggle.ChoesIt(true);
                    PetGem_CommToggle.NotChoesIt();
                    PetGemInscription_CommToggle.NotChoesIt();
                    break;
                case EquipType.Gem:
                    PetRune_CommToggle.NotChoesIt();
                    PetGem_CommToggle.ChoesIt(true);
                    PetGemInscription_CommToggle.NotChoesIt();
                    break;
                case EquipType.GemInscription:
                    PetRune_CommToggle.NotChoesIt();
                    PetGem_CommToggle.NotChoesIt();
                    PetGemInscription_CommToggle.ChoesIt(true);
                    break;
                default:
                    break;
            }
        }
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneManager;
            strLib = GameDocument.Instance.StrLib;
            runePackageCapacity = manager.RunePackageCapacity;
            packageRuneItem = new List<PackageRuneItem.IPackageRuneItemDataContext>();
            back_ButtonEx.onClick.Add(() => { this.Hide(); });
            intensify_ButtonEx.onClick.Add(() =>
            {
                RuneUtils.ShowRuneIntesify(runeSave);
            });
            buy_ButtonEx.onClick.Add(() =>
            {
                PetRuneInfo runeInfo = manager.GetPetRuneByIdx(runeSave.Id);
                if (runeInfo == null)
                {
                    Debug.LogError("该符文已被删除");
                    AutoSelectedRune();
                    LoadRune();//特殊处理防止报错
                    return;
                }
                if (runeSave.RuneLockStatus == 1)
                {
                    TipsView.ShowTipsView(strLib[989]);
                }
                else if (runeInfo.petRuneConfig.runerarity >= hightRunerarity)
                {
                    MessageBox.Invoke(strLib[402], strLib[1117],
                  MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style1) =>
                  {
                      if (style1 == MessageBox.MessageBoxStyleFlag.BTN_OK)
                      {
                          ShowBlessSaleMessage();
                      }
                  });
                }
                else if (runeSave.RuneLvl > 1)
                {
                    MessageBox.Invoke(strLib[402], strLib[1118],
                       MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style1) =>
                      {
                          if (style1 == MessageBox.MessageBoxStyleFlag.BTN_OK)
                          { ShowBlessSaleMessage(); }
                      });
                }
                else
                {
                    ShowBlessSaleMessage();
                }
            });

            PetRune_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                {
                    ChoesRune();
                }
            });
            PetRune_CommToggle.SetEnable(() => !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainEquipment));
            PetRune_CommToggle.clickDisable = ((s) =>
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.MainEquipment)));
            });


            PetGem_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                {
                    ChoesGem();

                }
            });
            PetGem_CommToggle.SetEnable(() => !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.MainPetGem));
            PetGem_CommToggle.clickDisable = ((s) =>
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.MainPetGem)));
            });


            PetGemInscription_CommToggle.SetEnable(() => !GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.EfInscription));
            PetGemInscription_CommToggle.clickDisable = ((s) =>
            {
                TipsView.ShowTipsView(string.Format(GameDocument.Instance.StrLib[127], CommonTools.GetUnlockTip(EnumFunction.EfInscription)));
            });

            PetGemInscription_CommToggle.ChoesAction = ((it, isChoes) =>
            {
                if (isChoes)
                {
                    goldCurrencyBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.GemStone);
                    diamondCurrencyBar.SetType(MoneyType.Gold);
                    if (petGemInscriptionController == null)
                    {
                        petGemInscriptionController = CreateChildController<PetGemInscriptionController>(AssetList.PetGemInscriptionController, PetGemInscriptionNode.transform);
                    }
                    PetRuneNode.SetActive(false);
                    PetGemNode.SetActive(false);
                    PetGemInscriptionNode.SetActive(true);
                }
            });
            MatrialsToggle_SimpleToggle.ChoesIt();
            RairtyToggleGroup.CommonInit();
            RairtyToggleGroup.ChoesChange += RairtyToggleGroup_ChoesChange;
            MatrialsToggle_SimpleToggle.ChoesAction += OnChoesMatrials;
            makeBtn_ButtonEx.onClick.Add(OnMakeRune);
            onekeyBtn_ButtonEx.onClick.Add(OnOneKeyMakeRune);
        }

        private void OnOneKeyMakeRune()
        {
            var list = GameDocument.Instance.RuneManager.GetOneKeyMakeRune(out var consume);
            if (list.count > 0)
                GameDocument.Instance.UIManager.ShowUI<OneKeyRuneMakeView>().SetData(list, consume);
        }

        private void OnMakeRune()
        {
            GameDocument.Instance.UIManager.ShowUI<RuneMakeView>().SetData(runeSave);
        }

        private void OnChoesMatrials(object arg1, bool arg2)
        {
            isShowMatrials = arg2;
            UpdateRuneList();
        }

        private void RairtyToggleGroup_ChoesChange()
        {
            UpdateRuneList();
        }

        private void ShowSaleSucrMessage()
        {
            var it = manager.PetRuneWorthExpByRarity(manager.PetRuneBaseFindId(runeSave.RuneBookId).runerarity, runeSave.RuneLvl);
            var runCfg = manager.PetRuneBaseFindId(runeSave.RuneBookId);
            string runePriceByRarity = manager.GetRunePriceByRarity(runeSave, runCfg);
            var format = string.Format(strLib[it.tip], runePriceByRarity);
            //Debug.Log("count=>"+runePriceByRarity.Count());
            //Debug.Log(strLib[it.tip]);
            //Debug.Log("format=>"+format);
            MessageBox.Invoke(strLib[402], format,
                                 MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                                 {
                                     if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                                     {
                                         manager.PetRuneSale(runeSave.Id);
                                     }
                                 });
        }
        /// <summary>
        /// 显示符文祝福确认出售框
        /// </summary>
        private void ShowBlessSaleMessage()
        {
            if (runeSave.GetRuneBlessLvl() > 0)
            {

                MessageBox.Invoke(strLib[333], strLib[8883], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                {
                    if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        ShowSaleSucrMessage();
                    }
                });
            }
            else
            {
                ShowSaleSucrMessage();
            }
        }

        private void SetButtonText()
        {
            intensifyText.text = runeSave.GetRuneintensifyStr();
        }

        private void OnRuneLvUp(Rune rune)
        {
            runePropertyItem.LoadPackageRuneInfo(rune, rune.RuneLvl);
            runeSave = rune;
            SetButtonText();
        }


        /// <summary>
        /// 自动选择符文
        /// </summary>
        private void AutoSelectedRune()
        {
            if (runeSave != null)
            {
                int index = packageRuneItem.FindIndexEx((it) => it.rune.Id == runeSave.Id);
                if (index >= 0)
                {
                    int nowChoesIndex = Mathf.Min(manager.PetRuneInfo.Count - 1, index);
                    if (nowChoesIndex >= 0)
                    {
                        runeSave = manager.PetDescendingSortRunes[nowChoesIndex].rune;
                    }
                }
            }
        }

        private void Manager_AddPetRune(List<PetRuneInfo> obj)
        {
            AutoSelectedRune();
            LoadRune();
        }

        private void Manager_RemovePetRune(List<PetRuneInfo> obj)
        {
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<RuneIntensifyView>())
            {
                AutoSelectedRune();
                LoadRune();
            }
        }
        protected override void OnShow()
        {
            Init();
            RuneIntensifyView.CloseViewAction += OnRuneIntensify;
            manager.AddPetRune += Manager_AddPetRune;
            manager.RemovePetRune += Manager_RemovePetRune;
            manager.OnPetRuneLvlUp += OnRuneLvUp;

            PetRune_CommToggle.ChoesIt();
        }

        protected override void OnHide()
        {
            runeSave = null;
            GameDocument.Instance.PetGemManager.RestNewGet();
            CloesAllRedPoint();
            RuneIntensifyView.CloseViewAction -= OnRuneIntensify;
            manager.AddPetRune -= Manager_AddPetRune;
            manager.RemovePetRune -= Manager_RemovePetRune;
            manager.OnPetRuneLvlUp -= OnRuneLvUp;

        }
        /// <summary>
        /// 关闭符文背包时关闭所有的符文红点
        /// </summary>
        void CloesAllRedPoint()
        {
            foreach (var itemData in manager.PetRuneInfo)
                GameDocument.Instance.RedNoticeManager.SetNodeSateAndSaveDisk(RedTreeNodeName.RUNELIST_LEAF, false, itemData.rune.Id);
        }
        private void OnRuneIntensify()
        {
            LoadRune();
        }

        void Init()
        {
            goldCurrencyBar.SetType(MoneyType.Item, null, (int)ItemIDEnum.RuneStone);
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            if (runeItemScrollView_LoopListView.IsInited)
                runeItemScrollView_LoopListView.MovePanelToItemIndex(0, 0);
            RuneCount();
            LoadRune();
        }
        public void RuneCount()
        {
            runeCount.text = manager.PetRuneInfo.Count + "/" + GameDocument.Instance.GameConfig.petrunebaginit;
        }

        private void UpdateRuneList(PackageRuneItemData lastChoesRune = null)
        {
            currentPackageRuneItem = packageRuneItem.Where((s) =>
            {
                if (s == null)
                    return true;
                if (s.rune == null && isShowMatrials)
                {
                    return true;
                }
                var cfg = GameDocument.Instance.RuneManager.PetRuneBaseFindId(s.rune.RuneBookId);
                if (cfg == null)
                {
                    Debug.LogError($"未找到配置id：{s.rune.RuneBookId} 在PetRuneProperties");
                    return false;
                }
                if (RairtyToggleGroup.HasTargetRairty(cfg.runerarity))
                {
                    return true;
                }
                return false;
            }).ToList();

            int itemCount = currentPackageRuneItem.Count;
            if (itemCount < eachLineCount * lineCount)
            {
                for (int i = 0; i < (eachLineCount * lineCount - itemCount); i++)
                    currentPackageRuneItem.Add(null);
            }
            else
            {
                if (itemCount % eachLineCount != 0)
                {
                    for (int i = 0; i < (eachLineCount - itemCount % eachLineCount); i++)
                        currentPackageRuneItem.Add(null);
                }
            }
            if (itemCount > 0)//默认选中第一个
            {
                if (lastChoesRune == null)
                {
                    SetChoesItem(currentPackageRuneItem[0]);
                }
                else
                {
                    SetChoesItem(lastChoesRune);
                }
                runePropertyItem.gameObject.SetActive(true);
                notRune.gameObject.SetActive(false);
                buttonGroup.gameObject.SetActive(true);
            }
            else
            {
                runeSave = null;
                runePropertyItem.gameObject.SetActive(false);
                notRune.gameObject.SetActive(true);
                buttonGroup.gameObject.SetActive(false);
                makeBtn_ButtonEx.gameObject.SetActive(false);
                onekeyBtn_ButtonEx.gameObject.SetActive(false);
            }

            runeItemScrollView_LoopListView.UpdateList<PackageRuneItem.IPackageRuneItemDataContext, PackageRuneItem>(this, currentPackageRuneItem, (item) =>
            {
                if (item.itemData != null && item.itemData.isPitchOn)
                {
                    lastItem = item;
                }
                item.PackageRuneItemAction = OnClickItem;
            }, false);
        }

        private void LoadRune()
        {
            List<PetRuneInfo> runeList = manager.PetDescendingSortRunes;
            packageRuneItem.Clear();
            SetButton(false);
            PackageRuneItemData lastChoesRune = null;//是否有上次保存的符文
            for (int i = 0; i < runeList.Count; i++)
            {
                bool isPitchOn = runeSave != null ? runeList[i].rune.Id == runeSave.Id : false;
                PackageRuneItemData runeItem = new PackageRuneItemData()
                {
                    rune = runeList[i].rune,
                    isPitchOn = isPitchOn
                };
                if (isPitchOn)
                {
                    lastChoesRune = runeItem;
                }
                packageRuneItem.Add(runeItem);
            }

            UpdateRuneList(lastChoesRune);

            RuneCount();
        }
        PackageRuneItem lastItem;
        private void OnClickItem(PackageRuneItem item)
        {
            if (lastItem == item)
                return;
            SetChoesItem(item.itemData);
            item.UpdatePitch();
            if (lastItem != null)
                lastItem.UpdatePitch();
            lastItem = item;
        }

        private void RefreshMakeBtnState()
        {
            makeBtn_ButtonEx.gameObject.SetActive(true);
            onekeyBtn_ButtonEx.gameObject.SetActive(true);
            makeBtn_ButtonEx.interactable = runeSave != null && manager.CanMakeRune(runeSave.RuneBookId);
            onekeyBtn_ButtonEx.interactable = manager.CanOneKeyMakeRune();
        }

        void SetChoesItem(PackageRuneItem.IPackageRuneItemDataContext data)
        {
            runeSave = data.rune;
            GameDocument.Instance.RedNoticeManager.SetNodeSateAndSaveDisk(RedTreeNodeName.RUNELIST_LEAF, false, runeSave.Id);
            SetButton(true);

            if (pitchOn != null)
            {
                pitchOn.isPitchOn = false;
            }
            pitchOn = (PackageRuneItemData)data;
            pitchOn.isPitchOn = true;

            runePropertyItem.LoadPackageRuneInfo(data.rune, data.rune.RuneLvl);
            SetButtonText();
            var runeProperty = manager.PetRuneBaseFindId(data.rune.RuneBookId);

            if (runeProperty == null) { return; }
            RefreshMakeBtnState();


            //runeName.text = strLib[runeProperty.runename];
        }
        private void SetButton(bool isShow)
        {
            if (isShow)
            {
                buy_ButtonEx.gameObject.SetActive(isShow);
                intensify_ButtonEx.gameObject.SetActive(isShow);
            }
            else
            {
                buy_ButtonEx.gameObject.SetActive(isShow);
                intensify_ButtonEx.gameObject.SetActive(isShow);
            }
        }

        public void RevertUI()
        {
            if (runeSave != null)
            {
                runePropertyItem.LoadPackageRuneInfo(runeSave, runeSave.RuneLvl);
                SetButtonText();
            }
            else
            {
                LoadRune();
            }
        }
    }

    public class PackageRuneItemData : PackageRuneItem.IPackageRuneItemDataContext
    {
        public Rune rune { get; set; }
        public bool isPitchOn { get; set; }
    }
}