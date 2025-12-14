using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.Proto;
using ETHotfix.GameManager;
using UnityEngine.UI;
using Excel;
using System.Linq;
using System.Text;
using ETHotfix.PetUtils;
using ETModel;

namespace ETHotfix
{
    public class PetGemPropertyItem : UIControllerBase
    {
        [UIFieldInit("PetGemName")]
        public GameClass.UI.LocalizationText PetGemName;
        [UIFieldInit("lv")]
        public GameClass.UI.LocalizationText lv;
        [UIFieldInit("propertyName")]
        public GameClass.UI.LocalizationText propertyName_LocalizationText;
        [UIFieldInit("propertyName")]
        public ETHotfix.PetGemPropertyNameNumber propertyName_PetGemPropertyNameNumber;
        [UIFieldInit("propertyName")]
        public UnityEngine.UI.ContentSizeFitter propertyName_ContentSizeFitter;
        [UIFieldInit("propertyNumbe")]
        public GameClass.UI.LocalizationText propertyNumbe_LocalizationText;
        [UIFieldInit("propertyNumbe")]
        public UnityEngine.UI.ContentSizeFitter propertyNumbe_ContentSizeFitter;
        [UIFieldInit("suitName")]
        public GameClass.UI.LocalizationText suitName_LocalizationText;
        [UIFieldInit("suitName")]
        public UnityEngine.UI.ContentSizeFitter suitName_ContentSizeFitter;
        [UIFieldInit("PetGemProperty")]
        public UnityEngine.UI.ScrollRect PetGemProperty;
        [UIFieldInit("jiantou")]
        public CImage jiantou_Image;
        [UIFieldInit("jiantou")]
        public DG.Tweening.DOTweenAnimation jiantou_DOTweenAnimation;
        [UIFieldInit("PropertyParent")]
        public UnityEngine.UI.VerticalLayoutGroup PropertyParent_VerticalLayoutGroup;
        [UIFieldInit("PropertyParent")]
        public UnityEngine.UI.LayoutElement PropertyParent_LayoutElement;
        [UIFieldInit("PropertyParent")]
        public ETHotfix.UIControlPool PropertyParent_UIControlPool;
        [UIFieldInit("lockToggle")]
        public CImage lockToggle_Image;
        [UIFieldInit("lockToggle")]
        public UnityEngine.UI.Toggle lockToggle_Toggle;
        [UIFieldInit("lockToggle")]
        public ToggleAudioPlayer lockToggle_ToggleAudioPlayer;
        [UIFieldInit("copyBtn")]
        public CImage copyBtn_Image;
        [UIFieldInit("copyBtn")]
        public ButtonEx copyBtn_ButtonEx;
        [UIFieldInit("intensifyLv")]
        public GameClass.UI.LocalizationText intensifyLv_LocalizationText;
        [UIFieldInit("intensifyLv")]
        public UnityEngine.UI.ContentSizeFitter intensifyLv_ContentSizeFitter;
        [UIFieldInit("QualityItem")]
        public ETHotfix.QualityItem QualityItem;
        [UIFieldInit("propertyNameNumber")]
        public List<GameClass.UI.LocalizationText> propertyNameNumber_LocalizationText;
        [UIFieldInit("propertyNameNumber")]
        public List<ETHotfix.PetGemPropertyNameNumber> propertyNameNumber_PetGemPropertyNameNumber;
        [UIFieldInit("propertyNameNumber")]
        public List<UnityEngine.UI.ContentSizeFitter> propertyNameNumber_ContentSizeFitter;
        [UIFieldInit("Newpropetyy")]
        public UnityEngine.UI.VerticalLayoutGroup Newpropetyy_VerticalLayoutGroup;
        [UIFieldInit("Newpropetyy")]
        public ETHotfix.UIControlPool Newpropetyy_UIControlPool;
        [UIFieldInit("UpLevelBtn")]
        public CImage UpLevelBtn_Image;
        [UIFieldInit("UpLevelBtn")]
        public ButtonEx UpLevelBtn_ButtonEx;
        [UIFieldInit("EquipBtn")]
        public CImage EquipBtn_Image;
        [UIFieldInit("EquipBtn")]
        public ButtonEx EquipBtn_ButtonEx;
        [UIFieldInit("SaleBtn")]
        public CImage SaleBtn_Image;
        [UIFieldInit("SaleBtn")]
        public ButtonEx SaleBtn_ButtonEx;
        [UIFieldInit("UpStartBtn")]
        public CImage UpStartBtn_Image;
        [UIFieldInit("UpStartBtn")]
        public ButtonEx UpStartBtn_ButtonEx;
        [UIFieldInit("PetLevelStar")]
        public ETHotfix.PetLevelStar PetLevelStar_PetLevelStar;
        [UIFieldInit("PetLevelStar")]
        public UnityEngine.UI.HorizontalLayoutGroup PetLevelStar_HorizontalLayoutGroup;
        [UIFieldInit("UnEquipBtn")]
        public CImage UnEquipBtn_Image;
        [UIFieldInit("UnEquipBtn")]
        public ButtonEx UnEquipBtn_ButtonEx;
        [UIFieldInit("comRedPoint1")]
        public RedPoint comRedPoint1;
        [UIFieldInit("comRedPoint2")]
        public RedPoint comRedPoint2;
        [UIFieldInit("OneKeyStartBtn")]
        public CImage OneKeyStartBtn_Image;
        [UIFieldInit("OneKeyStartBtn")]
        public ButtonEx OneKeyStartBtn_ButtonEx;
        [UIFieldInit("UpStartRed")]
        public CImage UpStartRed;
        [UIFieldInit("OnekeyRed")]
        public CImage OnekeyRed;
        [UIFieldInit("CaskBtn")]
        public CImage CaskBtn_Image;
        [UIFieldInit("CaskBtn")]
        public ButtonEx CaskBtn_ButtonEx;
        [UIFieldInit("InscriptionParent")]
        public UnityEngine.UI.VerticalLayoutGroup InscriptionParent_VerticalLayoutGroup;
        [UIFieldInit("InscriptionParent")]
        public UnityEngine.UI.LayoutElement InscriptionParent_LayoutElement;
        [UIFieldInit("InscriptionParent")]
        public ETHotfix.UIControlPool InscriptionParent_UIControlPool;
        [UIFieldInit("LockPropetyy")]
        public UnityEngine.UI.VerticalLayoutGroup LockPropetyy_VerticalLayoutGroup;
        [UIFieldInit("LockPropetyy")]
        public ETHotfix.UIControlPool LockPropetyy_UIControlPool;
        [UIFieldInit("resetBtn")]
        public CImage resetBtn_Image;
        [UIFieldInit("resetBtn")]
        public ButtonEx resetBtn_ButtonEx;
        [UIFieldInit("EquipPetItem")]
        public GameClass.UI.LocalizationText EquipPetItem_LocalizationText;
        [UIFieldInit("EquipPetItem")]
        public UnityEngine.UI.ContentSizeFitter EquipPetItem_ContentSizeFitter;
        [UIFieldInit("EquipPetItem")]
        public ETHotfix.EquipPetItem EquipPetItem_EquipPetItem;
        [UIFieldInit("intensifyText")]
        public Text intensifyText;


        private StrLib strLib;

        private Vector3 startPos;
        private PetGemInfo gemInfo;
        private bool isForge;//是否打造（非合成）
        protected override void OnAwake()
        {
            strLib = GameDocument.Instance.StrLib;
            if (PetGemProperty != null)
            {
                startPos = PetGemProperty.content.localPosition;
            }
            lockToggle_Toggle.onValueChanged.Add(OnLockToggle);
            copyBtn_ButtonEx.onClick.Add(OnCopy);

            EquipBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemSelectPetView>().SetData(gemInfo);

            });
            UpLevelBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemUpLevel>().SetData(gemInfo);
            });
            //SaleBtn_ButtonEx.gameObject.SetActive(false);   //之前的还原按钮隐藏掉

            SaleBtn_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemSellView>();

            });
            resetBtn_ButtonEx.onClick.Add(() =>
            {
                if (!string.IsNullOrEmpty(gemInfo.gem.GemPet)) //宝石被装备
                {
                    var oldPetInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(gemInfo.gem.GemPet);
                    if (oldPetInfo != null)
                    {
                        var tips = string.Format(GameDocument.Instance.StrLib[691], oldPetInfo.Name.SetNameByQuality(oldPetInfo.Rarity));
                        //todo zss
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], tips, MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
                        {
                            if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                            {
                                GameDocument.Instance.PetGemManager.PetGemUnEquip(gemInfo.gem.Id, () =>
                                {
                                    LoadPackagePetGemInfo(gemInfo);
                                    GameDocument.Instance.UIManager.ShowUI<PetGemResetView>().SetData(gemInfo);
                                });

                            }
                        });
                    }
                    else
                    {
                        GameDocument.Instance.PetGemManager.PetGemUnEquip(gemInfo.gem.Id, () =>
                        {
                            LoadPackagePetGemInfo(gemInfo);
                            GameDocument.Instance.UIManager.ShowUI<PetGemResetView>().SetData(gemInfo);
                        });
                    }
                }
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<PetGemResetView>().SetData(gemInfo);
                }
                //GameDocument.Instance.UIManager.ShowUI<PetGemSaleView>();
            });
            UpStartBtn_ButtonEx.onClick.Add(() =>
            {
                if (gemInfo.Star >= PetGemManager.MaxStar && gemInfo.Rarity >= PetGemManager.MaxRarity)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1246]);
                }
                else
                {
                    //GameDocument.Instance.UIManager.ShowUI<PetGemAdvancedView>().SetData(gemInfo);
                    if (!isForge)
                    {
                        GameDocument.Instance.UIManager.ShowUI<PetGemAdvancedNewView>().SetData(gemInfo);
                    }
                    else
                    {
                        GameDocument.Instance.UIManager.ShowUI<PetGemForgeView>().SetData(gemInfo);
                    }
                }

            });

            UnEquipBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.PetGemManager.PetGemUnEquip(gemInfo.Id, () =>
                 {
                     LoadPackagePetGemInfo(gemInfo);
                 });

            });

            OneKeyStartBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemOneKeyAdvancedView>();
            });

            CaskBtn_ButtonEx.onClick.Add(() =>
            {
                //打开铸刻界面
                GameDocument.Instance.UIManager.ShowUI<PetGemInscriptionEquipView>().SetData(gemInfo);
            });
        }

        private void OnCopy()
        {
            //GameDocument.Instance.UIManager.ShowUI<PetGemInscriptionEquipView>().SetData(gemInfo);
            var InscriptTip = string.Empty;

            for (int i = 0; i < gemInfo.InscriptionSlots.Count; i++)
            {
                if (gemInfo.InscriptionSlots[i].IsOpen)
                {
                    InscriptionInfo info = null;
                    if (!string.IsNullOrEmpty(gemInfo.InscriptionSlots[i].InsId))
                    {
                        GameDocument.Instance.PetGemInscriptionManager.EquippedInfo.TryGetValue(gemInfo.InscriptionSlots[i].InsId, out info);
                    }
                    var cfgId = info != null ? info.CfgId : 0;
                    InscriptTip += $"{gemInfo.InscriptionSlots[i].Index},{cfgId}|";
                }
            }
            InscriptTip = InscriptTip.TrimEnd('|');
            GameDocument.Instance.ChatManager.SetCopy(2, gemInfo.Name, CommonTools.GetQualityColorStr(gemInfo.petGemConfig.rarity_hight), $"{gemInfo.petGemConfig.id}-{InscriptTip}");

            TipsView.ShowTipsView(strLib[922]);
        }

        private void OnLockToggle(bool arg0)
        {
            GameDocument.Instance.PetGemManager.PetGemLockStatus(gemInfo.gem.Id, arg0 ? 1 : 0);
        }
        protected override void OnShow()
        {
            GameDocument.Instance.PetGemManager.PetGemLockChange += PetGemManager_PetGemLockChange;
            GameDocument.Instance.PetGemManager.OnPetGemEquip += PetGemManager_OnPetGemEquip;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
            OnekeyRed.gameObject.SetActive(GameDocument.Instance.PetGemManager.OneKeyStartFlage());
        }

        private void PetGemManager_OnPetGemUpDate()
        {
            OnekeyRed.gameObject.SetActive(GameDocument.Instance.PetGemManager.OneKeyStartFlage());
            LoadPackagePetGemInfo(gemInfo);
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {
            LoadPackagePetGemInfo(gemInfo);
        }

        private void PetGemManager_OnPetGemEquip(string arg1, string arg2)
        {
            LoadPackagePetGemInfo(gemInfo);
        }

        private void PetGemManager_PetGemLockChange(int obj)
        {
            lockToggle_Toggle.isOn = obj == 1;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetGemManager.PetGemLockChange -= PetGemManager_PetGemLockChange;
            GameDocument.Instance.PetGemManager.OnPetGemEquip -= PetGemManager_OnPetGemEquip;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate -= PetGemManager_OnPetGemUpDate;

        }

        public void LoadPackagePetGemInfo(PetGemInfo petGemInfo)
        {
            if (petGemInfo != null && petGemInfo.petGemConfig != null)
            {
                EquipPetItem_EquipPetItem.SetPetIdx(petGemInfo.GemPet);
                gemInfo = petGemInfo;
                if (GameDocument.Instance.UIManager.IsUIViewShowing<PetGemForgeView>())
                {
                    GameDocument.Instance.UIManager.GetUIViewModel<PetGemForgeView>().SetData(gemInfo);
                }
                PetLevelStar_PetLevelStar.SetStar(petGemInfo.petGemConfig.star);
                QualityItem.SetInfo(petGemInfo.Icon, petGemInfo.petGemConfig.rarity_hight);
                PetGemName.text = petGemInfo.Name.SetNameByQuality(petGemInfo.petGemConfig.rarity_hight);
                intensifyLv_LocalizationText.text = strLib[petGemInfo.petGemConfig.lv >= petGemInfo.petGemConfig.maxlv ? 656 : 656];
                lv.text = $"{petGemInfo.petGemConfig.lv}/{petGemInfo.petGemConfig.maxlv}";
                var allbaseproperties = petGemInfo.petGemConfig.baseproperties.GetPetPropertyData();
                for (int i = 0; i < propertyNameNumber_PetGemPropertyNameNumber.Count; i++)
                {
                    propertyNameNumber_PetGemPropertyNameNumber[i].gameObject.SetActive(i < allbaseproperties.Count && allbaseproperties[i].Number > 0);
                    if (i < allbaseproperties.Count)
                    {
                        propertyNameNumber_PetGemPropertyNameNumber[i].SetData(allbaseproperties[i]);
                    }
                }
                var advanceproperties = petGemInfo.AdvancesConfig.advanceproperties.GetPetPropertyData();
                PropertyParent_UIControlPool.UpdateList<PetPropertyData, PetGemPropertyNameNumber>(advanceproperties);
                var a = GameDocument.Instance.PetGemManager.GetRarityGemType(petGemInfo.petGemConfig);
                Newpropetyy_UIControlPool.UpdateList<PetGemConfig, PetGemLockProperty>(a);
                lockToggle_Toggle.isOn = petGemInfo.gem.GemLockStatus == 1;

                EquipBtn_ButtonEx.gameObject.SetActive(false);
                UnEquipBtn_ButtonEx.gameObject.SetActive(false);
                resetBtn_ButtonEx.gameObject.SetActive(petGemInfo.Level > PetGemManager.InitLevel);
                //EquipBtn_ButtonEx.gameObject.SetActive(string.IsNullOrEmpty(petGemInfo.GemPet));
                //UnEquipBtn_ButtonEx.gameObject.SetActive(!string.IsNullOrEmpty(petGemInfo.GemPet));
                //UpStartBtn_ButtonEx.gameObject.SetActive(!(petGemInfo.Star >= PetGemManager.MaxStar && petGemInfo.Rarity >= PetGemManager.MaxRarity));
                if (GameDocument.Instance.PetGemManager.RedStatusDis.ContainsKey(petGemInfo.Id))
                {
                    UpStartRed.gameObject.SetActive(GameDocument.Instance.PetGemManager.RedStatusDis[petGemInfo.Id]);
                }
                else
                {
                    UpStartRed.gameObject.SetActive(false);
                }

                if (petGemInfo.petGemConfig.rarity_hight >= 7)
                {
                    intensifyText.text = GameDocument.Instance.StrLib[4521];
                    isForge = true;
                }
                else
                {
                    intensifyText.text = GameDocument.Instance.StrLib[1443];
                    isForge = false;
                }

            }
            //铭文
            if (petGemInfo != null && petGemInfo.InscriptionSlots != null)
            {
                var list_open = petGemInfo.InscriptionSlots.Where(s => s.IsOpen).ToList();
                InscriptionParent_UIControlPool.UpdateList<InscriptionSlot, PetGemInscriptionProperty>(list_open);
                var list_lock = petGemInfo.InscriptionSlots.Where(s => !s.IsOpen).ToList();
                LockPropetyy_UIControlPool.UpdateList<InscriptionSlot, PetGemInscriptionLock>(list_lock);
            }
        }

    }
}