using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("PetGemAttributeTip", EnumUIType.Window)]
    public partial class PetGemAttributeTip : UIViewModelBase
    {
        private int popupFrame;
        private PetGemInfo GemInfo;
        private PetInfo info;
        protected override void OnAwake()
        {
            //Mask.EnableRaycast = false;
            // Mask.Visible = false;

            Btn_advanced_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemAdvancedNewView>().SetData(GemInfo);
                Hide();
            });
            Btn_refine_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PetGemUpLevel>().SetData(GemInfo);
                Hide();
            });
            Btn_replace_ButtonEx.onClick.Add(() =>
            {
                if (info != null)
                {
                    //var findInfo = GameDocument.Instance.PetGemManager.FindPetGemInfoByPetId(info.InsId);
                    if (string.IsNullOrEmpty(info.GemId) || isEquip == false)
                    {
                        GameDocument.Instance.UIManager.ShowUI<PetSelectPetGemView>().SetData(info);
                        Hide();


                    }
                    else
                    {
                        GameDocument.Instance.PetGemManager.PetGemEquip(info.InsId, GemInfo.Id, () =>
                         {
                             Hide();
                             var view = GameDocument.Instance.UIManager.GetUIViewModel<PetSelectPetGemView>();
                             if (view != null)
                             {
                                 view.Hide();
                             }
                         });
                    }
                }
            });

            Btn_Equip_ButtonEx.onClick.Add(() =>
            {
                if (GemInfo != null && info != null)
                {
                    if (!GemInfo.gem.GemPet.Equals(string.Empty))
                    {
                        GameDocument.Instance.UIManager.ShowUI<PetGemEquipmentView>().SetData(GemInfo.gem.GemPet, info.Name.SetNameByQuality(info.Rarity), GemInfo, () =>
                           {
                               GameDocument.Instance.PetGemManager.PetGemEquip(info.InsId, GemInfo.Id, () =>
                            {
                                Hide();
                                var view = GameDocument.Instance.UIManager.GetUIViewModel<PetSelectPetGemView>();
                                if (view != null)
                                {
                                    view.Hide();
                                }
                            });
                           });
                    }
                    else
                    {
                        GameDocument.Instance.PetGemManager.PetGemEquip(info.InsId, GemInfo.Id, () =>
                        {
                            Hide();
                            var view = GameDocument.Instance.UIManager.GetUIViewModel<PetSelectPetGemView>();
                            if (view != null)
                            {
                                view.Hide();
                            }
                        });
                    }
                }
                Hide();
            });


            Btn_UnEquip_ButtonEx.onClick.Add(() =>
            {
                if (GemInfo != null)
                {
                    GameDocument.Instance.PetGemManager.PetGemUnEquip(GemInfo.Id, () =>
                    {
                        Hide();
                    });
                }
            });
            copyBtn_ButtonEx.onClick.Add(() =>
            {
                if (GemInfo != null)
                {
                    var InscriptTip = string.Empty;
                    for (int i = 0; i < GemInfo.InscriptionSlots.Count; i++)
                    {
                        if (GemInfo.InscriptionSlots[i].IsOpen)
                        {
                            InscriptionInfo info = null;
                            if (!string.IsNullOrEmpty(GemInfo.InscriptionSlots[i].InsId))
                            {
                                GameDocument.Instance.PetGemInscriptionManager.EquippedInfo.TryGetValue(GemInfo.InscriptionSlots[i].InsId, out info);
                            }
                            var cfgId = info != null ? info.CfgId : 0;
                            InscriptTip += $"{GemInfo.InscriptionSlots[i].Index},{cfgId}|";
                        }
                    }
                    InscriptTip = InscriptTip.TrimEnd('|');
                    GameDocument.Instance.ChatManager.SetCopy(2, GemInfo.Name, CommonTools.GetQualityColorStr(GemInfo.petGemConfig.rarity_hight), $"{GemInfo.petGemConfig.id}-{InscriptTip}");
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[922]);
                }
            });
        }

        protected override void OnShow()
        {
            popupFrame = Time.frameCount;
        }

        protected override async ETTask OnWillHide() { }
        protected override void OnWillShow() { }

        private bool isEquip;
        public void SetData(PetInfo petInfo, PetGemInfo petGem, bool isEquip)
        {
            info = petInfo;
            init(petGem);
            Btn_Equip_ButtonEx.gameObject.SetActive(string.IsNullOrEmpty(petInfo.GemId));

            if (isEquip == true)
            {
                if (!string.IsNullOrEmpty(petInfo.GemId))
                {
                    if (petInfo.GemId.Equals(petGem.Id))
                    {
                        Btn_UnEquip_ButtonEx.gameObject.SetActive(true);
                        Btn_replace_ButtonEx.gameObject.SetActive(false);
                    }
                    else
                    {
                        Btn_replace_ButtonEx.gameObject.SetActive(true);
                        Btn_UnEquip_ButtonEx.gameObject.SetActive(false);
                    }
                }
                else
                {
                    Btn_UnEquip_ButtonEx.gameObject.SetActive(false);
                    Btn_replace_ButtonEx.gameObject.SetActive(false);
                }
            }
            else
            {
                Btn_replace_ButtonEx.gameObject.SetActive(!string.IsNullOrEmpty(petInfo.GemId));
                Btn_UnEquip_ButtonEx.gameObject.SetActive(false);
            }

            BtnGrid.gameObject.SetActive(true);
            copyBtn_ButtonEx.gameObject.SetActive(true);
            lockToggle_Toggle.gameObject.SetActive(true);
            this.isEquip = isEquip;
        }
        public void SetData(PetGemInfo petGem, bool isShare = true)
        {
            init(petGem);
            BtnGrid.gameObject.SetActive(false);

            copyBtn_ButtonEx.gameObject.SetActive(isShare);
            lockToggle_Toggle.gameObject.SetActive(isShare);
        }

        public void SetData(PetGemInfo petGem, string[] Inscription)
        {
            init(petGem);
            BtnGrid.gameObject.SetActive(false);
            copyBtn_ButtonEx.gameObject.SetActive(false);
            lockToggle_Toggle.gameObject.SetActive(false);
            var infos = Inscription.Where(s=>!string.IsNullOrEmpty(s)).ToList();
            if (infos.Count > 0)
            {
                PetGemProperty_PetGemInfoItem.ShowShareInfo(infos);
            }
        }

        private void init(PetGemInfo petGem)
        {
            GemInfo = petGem;
            if (petGem != null)
            {
                CurPetGemItem.SetData(petGem);
                CurName.text = petGem.Name.SetNameByQuality(petGem.petGemConfig.rarity_hight);
                lv.text = $"{petGem.petGemConfig.lv}/{petGem.petGemConfig.maxlv}";
                lockToggle_Toggle.isOn = petGem.gem.GemLockStatus == 1;
                PetGemProperty_PetGemInfoItem.SetData(petGem);
                tips_LocalizationText.gameObject.SetActive(string.IsNullOrEmpty(petGem.GemPet));
                EquipPetItem_EquipPetItem.SetPetIdx(petGem.GemPet);
            }
            var pos = GameDocument.Instance.UIManager.ScreenToWorldPos(Input.mousePosition);
            Bg_Image.transform.position = pos;
            FloatTipView.ClampToScreenRect(VisualRoot, Bg_Image.rectTransform);

            Btn_advanced_ButtonEx.interactable = !(petGem.Star >= PetGemManager.MaxStar && petGem.Rarity >= PetGemManager.MaxRarity);
            Btn_refine_ButtonEx.interactable = petGem.Level < petGem.petGemConfig.maxlv;
        }
    }
}
