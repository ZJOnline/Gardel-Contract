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
    [UIViewModel("PetGemSelectPetView", EnumUIType.Window)]
    public partial class PetGemSelectPetView : UIViewModelBase
    {
        public PetType fiterType = PetType.All;
        private List<IPetDisplay> petInfos;

        private PetGemInfo petGemInfo;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });

            foreach (var it in Toggle)
            {
                it.onValueChanged.Add((s) =>
                {
                    if (s)
                    {
                        PetToggle(it.gameObject.transform.GetSiblingIndex());
                    }
                });
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetViewManager.PetUpdate += PetUpdata;
        }

        private void PetUpdata()
        {
            RefreshAllView();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.PetViewManager.PetUpdate -= PetUpdata;
        }

        void PetToggle(int index)
        {
            fiterType = (PetType)index;
            RefreshAllView();
        }


        void RefreshAllView()
        {
            petInfos = GameDocument.Instance.PetViewManager.FindPetsByType((int)fiterType).Select(s => s.GetPetInfo() as IPetDisplay).ToList();

            PetScrollView_LoopListView.UpdateList<IPetDisplay, PetGemSelectPetItem>(this, petInfos, (item) =>
              {
                  item.action = ClickPet;
              });
        }

        private void ClickPet(IPetDisplay petDisplay)
        {
            if (petDisplay != null)
            {
                if (petDisplay.Level>=GameDocument.Instance.GameConfig.voidstoneunlocklvl)
                {

                    if (petDisplay.GemId.Equals(string.Empty))
                    {
                        GameDocument.Instance.UIManager.ShowUI<PetGemEquipmentView>().SetData(petDisplay.Name.SetNameByQuality(petDisplay.Rarity), petGemInfo, null, () =>
                        {
                            GameDocument.Instance.PetGemManager.PetGemEquip(petDisplay.InsId, petGemInfo.gem.Id);
                        });
                    }
                    else
                    {
                        var old = GameDocument.Instance.PetGemManager.PetGemInfoDic[petDisplay.GemId];

                        GameDocument.Instance.UIManager.ShowUI<PetGemEquipmentView>().SetData(petDisplay.Name.SetNameByQuality(petDisplay.Rarity), old, petGemInfo, () =>
                        {
                            GameDocument.Instance.PetGemManager.PetGemEquip(petDisplay.InsId, petGemInfo.gem.Id);
                        });
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[596]);
                }
            }
        }

        public void SetData(PetGemInfo info)
        {
            this.petGemInfo = info;
            fiterType = PetType.All;
            Toggle[0].isOn = true;
            RefreshAllView();
        }

    }
}
