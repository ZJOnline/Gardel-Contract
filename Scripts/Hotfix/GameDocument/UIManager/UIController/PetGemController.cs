using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using System.Linq;
using GameClass.UI;

namespace ETHotfix
{
    public class PetGemController : UIControllerBase, IRevertableUI
    {
        [UIFieldInit("Toggle")]
        public List<UnityEngine.UI.Toggle> Toggle;
        [UIFieldInit("PetGemItemScrollView")]
        public UnityEngine.UI.ScrollRect PetGemItemScrollView_ScrollRect;
        [UIFieldInit("PetGemItemScrollView")]
        public SuperScrollView.LoopListView PetGemItemScrollView_LoopListView;
        [UIFieldInit("gemPropertyItem")]
        public ETHotfix.PetGemPropertyItem gemPropertyItem;
        [UIFieldInit("NoItemTip")]
        public ETHotfix.NoItemTip NoItemTip;
        [UIFieldInit("Capacity")]
        public UnityEngine.UI.Text Capacity;


        public int fiterType = 0;
        private Toggle lastClickToggle;
        public event Action<PetGemInfo> OnSelectItemChanged;

        private PackagePetGemItem _preSelectPackagePetGemItemView;

        List<PetGemInfo> PetGemlist = new List<PetGemInfo>();
        private PetGemInfo _selectedPetGemInfo;
        private PetGemInfo SelectedPetGemItem
        {
            set
            {
                _selectedPetGemInfo = value;
                gemPropertyItem.LoadPackagePetGemInfo(_selectedPetGemInfo);
                // OnSelectItemChanged?.Invoke(_selectedPetGemInfo);
            }
            get { return _selectedPetGemInfo; }
        }
        protected override void OnAwake()
        {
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
        void PetToggle(int index)
        {
            lastClickToggle = Toggle[index];
            fiterType = index;
            PetGemManager_OnPetGemPackageInit();
        }


        private void addNullPetGemInfo()
        {
            if (PetGemlist.Count < 36)
            {
                for (int i = PetGemlist.Count; i < 36; i++)
                    PetGemlist.Add(null);
            }
            else
            {
                if (PetGemlist.Count % 36 != 0)
                {
                    var count = PetGemlist.Count;
                    for (int i = 0; i < (6 - count % 6); i++)
                        PetGemlist.Add(null);
                }
            }
        }
        protected override void OnShow()
        {
            if (lastClickToggle != null)
            {
                lastClickToggle.isOn = false;
            }
            Toggle[0].isOn = true;
            fiterType = 0;
            GameDocument.Instance.PetGemManager.OnPetGemPackageInit += PetGemManager_OnPetGemPackageInit;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate += PetGemManager_OnPetGemUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip += PetGemManager_OnPetGemUnEuip;
            GameDocument.Instance.PetGemManager.OnPetGemStarUpDate += PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemAdd += PetGemManager_OnPetGemAdd;
            GameDocument.Instance.PlayerManager.OnMoneyUpdate += PlayerManager_OnMoneyUpdate;
            GameDocument.Instance.PetGemManager.OnPetGemRemove += PetGemManager_OnPetGemRemove;
            //GameDocument.Instance.PetGemManager.TryPetGemBagInit();
            PetGemManager_OnPetGemPackageInit();
        }

        


        private void PetGemManager_OnPetGemRemove(List<PetGemInfo> obj)
        {
            PetGemManager_OnPetGemPackageInit();
        }

        private void PlayerManager_OnMoneyUpdate(MoneyType moneyType, long num, long oldNum)
        {
            if (moneyType == MoneyType.Gold)
            {
                if (_selectedPetGemInfo != null)
                {
                    gemPropertyItem.LoadPackagePetGemInfo(_selectedPetGemInfo);
                }
            }
        }

        private void PetGemManager_OnPetGemAdd(List<PetGemInfo> obj)
        {
            PetGemManager_OnPetGemPackageInit();
        }

        private void PetGemManager_OnPetGemSaleUpDate()
        {
            
        }

        private void PetGemManager_OnPetGemStarUpDate()
        {
            PetGemManager_OnPetGemPackageInit();
        }

        private void PetGemManager_OnPetGemUnEuip(string arg1, string arg2)
        {
            //PetGemItemScrollView_LoopListView.RefreshAllShownItem();
        }

        private void PetGemManager_OnPetGemUpDate()
        {
            // PetGemItemScrollView_LoopListView.RefreshAllShownItem();
        }

        private void PetGemManager_OnPetGemPackageInit()
        {
            PetGemlist.Clear();
            if (fiterType != 0)
            {
                PetGemlist.AddRange(GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort.Where(s => s.GemType == fiterType));
            }
            else
            {
                PetGemlist.AddRange(GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort);
            }
            Capacity.text = GameDocument.Instance.PetGemManager.PetGemInfoDescendingSort.Count.TargetColorByConComMax(GameDocument.Instance.GameConfig.petgembaginit);
            gemPropertyItem.gameObject.SetActive(PetGemlist.Count > 0);
            NoItemTip.gameObject.SetActive(PetGemlist.Count == 0);
            if (PetGemlist.Count > 0)
            {
                if (SelectedPetGemItem == null || SelectedPetGemItem != null && !PetGemlist.Contains(SelectedPetGemItem))
                {
                    SelectedPetGemItem = PetGemlist[0];
                }
                else
                {
                    SelectedPetGemItem = _selectedPetGemInfo;
                }
            }
            else
            {
                SelectedPetGemItem = null;
            }
            addNullPetGemInfo();
            PetGemItemScrollView_LoopListView.UpdateList<PetGemInfo, PackagePetGemItem>(this, PetGemlist, (item) =>
              {
                  item.PackagePetGemItemAction = clickItem;
                  item.OnRefreshSelection(SelectedPetGemItem);
              });
        }
        private void clickItem(PackagePetGemItem petGemInfo)
        {
            if (SelectedPetGemItem != petGemInfo.petGemInfo)
            {
                SelectedPetGemItem = petGemInfo.petGemInfo;
                if (_preSelectPackagePetGemItemView != null)
                {
                    _preSelectPackagePetGemItemView.OnRefreshSelection(SelectedPetGemItem);
                }
                petGemInfo.OnRefreshSelection(SelectedPetGemItem);
                petGemInfo.petGemInfo.isNewGet = false;
                GameDocument.Instance.RedNoticeManager.SetNodeStateFalse(RedTreeNodeName.PETGEMLISTITEM_LEAF, petGemInfo.petGemInfo.Id);
            }
            _preSelectPackagePetGemItemView = petGemInfo;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.PlayerManager.OnMoneyUpdate -= PlayerManager_OnMoneyUpdate;
            GameDocument.Instance.PetGemManager.OnPetGemPackageInit -= PetGemManager_OnPetGemPackageInit;
            GameDocument.Instance.PetGemManager.OnPetGemUpDate -= PetGemManager_OnPetGemUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemUnEuip -= PetGemManager_OnPetGemUnEuip;
            GameDocument.Instance.PetGemManager.OnPetGemStarUpDate -= PetGemManager_OnPetGemStarUpDate;
            GameDocument.Instance.PetGemManager.OnPetGemAdd -= PetGemManager_OnPetGemAdd;
            GameDocument.Instance.PetGemManager.OnPetGemRemove -= PetGemManager_OnPetGemRemove;
        }

        public void RevertUI()
        {
            if (_selectedPetGemInfo != null)
            {
                gemPropertyItem.LoadPackagePetGemInfo(_selectedPetGemInfo);
            }
        }
    }
}
