using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using SuperScrollView;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    [UIViewModel("TransferPanel", EnumUIType.Page)]
    public partial class TransferPanel : UIViewModelBase
    {
        public enum ViewState
        {
            /// <summary>
            /// 没有做任何操作的情况
            /// </summary>
            Nomal,
            /// <summary>
            /// 将要转化
            /// </summary>
            WillTransfer,
            /// <summary>
            /// 保存中
            /// </summary>
            Save
        }
        AncientCallManager manager;
        PetViewManager petViewManager;
        List<PetInfo> pets = new List<PetInfo>();
        PetInfo petInfo;
        ViewState state = ViewState.Nomal;
        public int choesType = 0;
        private AncientPetItem lastAncientPetItem;
        private AncientPetItem currentSelectPetItem;
        private string choePetID;
        List<string> optionDatas = new List<string>();
        public ETHotfix.TransferPanel.ViewState State
        {
            get { return state; }
            set
            {
                if (value >= 0)
                {
                    state = value;
                    UpdateView();
                }
                else
                {
                    state = 0;
                    Hide();
                }
            }
        }
        protected override void OnAwake()
        {
            ancientContract.SetType(MoneyType.Item, null, (int)ItemIDEnum.AncientContract);
            ancientEssence.SetType(MoneyType.Item, null, (int)ItemIDEnum.AncientEssence);
            manager = GameDocument.Instance.AncientCallManager;
            petViewManager = GameDocument.Instance.PetViewManager;
            callBtn_ButtonEx.onClick.Add(() =>
            {
                manager.TryReqPetTransfer(petInfo);
            });
            saveBtn_ButtonEx.onClick.Add(() => manager.ReqEnsureTransfer(true));
            cancleSaveBtn_ButtonEx.onClick.Add(() => manager.ReqEnsureTransfer(false));
            Dropdown.OnClickItem += ChangeType;
            Dropdown.SetImg(true);
            back_ButtonEx.onClick.Add(() =>
            {
                Hide();
                //if (!string.IsNullOrEmpty(manager.CurrentTransfer.SrcPetIdx))
                //{
                //    State = ViewState.Save;
                //    gameObject.SetActive(false);
                //}
                //else
                //{
                //    State--;
                //}
            });

            foreach (int i in Enum.GetValues(typeof(PetType)))
            {
                optionDatas.Add(CommonTools.GetAncientCallTypeRes(i));
            }
        }
        protected override void OnShow()
        {
            currentSelectPetItem = null;
            zhuanhuaEffect.SetActive(false);
            manager.WillGetPetTransferAction += OnWillGetPetTransferAction;
            manager.HasGetPetTransferAction += OnHasGetPetTransferAction;
            GameDocument.Instance.PetViewManager.PetUpdateAction += OnPetUpdate;
            GameDocument.Instance.PetViewManager.PetTeamUpdate += Manager_PetTeamUpdate;

            if (!string.IsNullOrEmpty(manager.CurrentTransfer.SrcPetIdx))
            {
                petInfo = petViewManager.FindPetInfoByIdx(manager.CurrentTransfer.SrcPetIdx);
                myPetIcon_TransferModelItem.ShowUIModel(petInfo.petProto, petInfo.petProto.PetBookId);
                willGetpetIcon_TransferModelItem.ShowUIModel(petInfo.petProto, manager.CurrentTransfer.TargetPetCfgId);
                choePetID = petInfo.petProto.Id;
                State = ViewState.Save;
            }
            else
            {
                State = ViewState.Nomal;
                choePetID = "";
            }
            Dropdown.InitStr(optionDatas, choesType, false, DropBtnItem.AssetList.DropBtnItem3, false);
            UpdatePetList();
            if (petInfo != null)
            {
                PetScrollView_LoopListView.MovePanelToItemIndex(pets.FindIndexEx((it) => it.Id == petInfo.Id), 0);
            }
        }

        private void Manager_PetTeamUpdate(List<PetInfo> petInfos)
        {
            PetScrollView_LoopListView.RefreshAllShownItem();
        }

        private void UpdatePetList()
        {
            pets = manager.GetCanTranferPets(choesType).Select((it) => GameDocument.Instance.PetViewManager.FindPetInfoByIdx(it.InsId)).ToList();
            PetScrollView_LoopListView.UpdateList<PetInfo, AncientPetItem>(this, pets, (item) =>
            {
                item.ClickItem = OnClickItem;
                item.SetChoesIt(item.petInfo.petProto.Id == choePetID);
                if (item.petInfo.petProto.Id == choePetID)
                    SetChoesIt(item);
            });
        }

        private void OnHasGetPetTransferAction(bool ensure, int petCfg)
        {
            if (ensure)
            {
                State = ViewState.Nomal;
            }
            else
            {
                State = ViewState.WillTransfer;
            }
            StopEffect();
        }
        float transferTime = 1.16f;
        float modelShowTime = 1.2f;
        Coroutine coroutineEffect;
        private void OnWillGetPetTransferAction(int petCfg)
        {
            coroutineEffect = StartCoroutine(WaitPlayEffect(petCfg));
        }
        IEnumerator WaitPlayEffect(int petCfg)
        {
            State = ViewState.Save;
            zhuanhuaEffect.SetActive(false);
            willGetpetIcon_TransferModelItem.gameObject.SetActive(false);
            yield return 1;
            AudioManager.PlaySound(51);
            zhuanhuaEffect.SetActive(true);
            yield return new WaitForSeconds(transferTime);
            willGetpetIcon_TransferModelItem.gameObject.SetActive(true);
            willGetpetIcon_TransferModelItem.ShowUIModel(false);
            yield return new WaitForSeconds(modelShowTime - transferTime);
            willGetpetIcon_TransferModelItem.ShowUIModel(petInfo.petProto, petCfg);
        }

        private void ChoesIt(AncientPetItem obj)
        {
            State = ViewState.WillTransfer;
            petInfo = obj.petInfo;
            myPetIcon_TransferModelItem.ShowUIModel(petInfo.petProto, petInfo.petProto.PetBookId);
            zhuanhuaEffect.SetActive(false);
            List<int> consume = manager.GetTransferConsume(petInfo);
            consumeBar_ConsumeBar.SetCfgInfo(consume);
            choePetID = petInfo.petProto.Id;
            SetChoesIt(obj);
        }

        private void OnClickItem(AncientPetItem obj)
        {
            if (obj == lastAncientPetItem)
            {//重选为取消选中
                State = ViewState.Nomal;
                CancleLastChoes();
                return;
            }

            if (obj.petInfo.petProto.IsInTeam())
            {
                TerminateTeamMessageBox.Invoke(obj.petInfo.InsId, (s) =>
                {
                    if (s)
                    {
                        ChoesIt(obj);
                    }
                });
            }
            else
            {
                ChoesIt(obj);
            }

        }

        private void SetChoesIt(AncientPetItem obj)
        {
            if (obj == null)
            {
                CancleLastChoes();
                return;
            }
            if (lastAncientPetItem != null)
            {
                lastAncientPetItem.SetChoesIt(false);
            }
            lastAncientPetItem = obj;
            obj.SetChoesIt(true);
        }
        private void CancleLastChoes()
        {
            if (lastAncientPetItem != null)
            {
                lastAncientPetItem.SetChoesIt(false);
            }
            choePetID = "";
            lastAncientPetItem = null;
        }
        private void UpdateView()
        {
            switch (State)
            {
                case ViewState.Nomal:
                    PetChoes.gameObject.SetActive(true);
                    callBtn_ButtonEx.gameObject.SetActive(false);
                    save.gameObject.SetActive(false);
                    myPetIcon_TransferModelItem.ShowUIModel(false);
                    willGetpetIcon_TransferModelItem.ShowUIModel(false);
                    CancleLastChoes();
                    break;
                case ViewState.WillTransfer:
                    PetChoes.gameObject.SetActive(true);
                    callBtn_ButtonEx.gameObject.SetActive(true);
                    save.gameObject.SetActive(false);

                    //myPetIcon_TransferModelItem.ShowUIModel(false);
                    willGetpetIcon_TransferModelItem.ShowUIModel(false);
                    break;
                case ViewState.Save:
                    PetChoes.gameObject.SetActive(false);
                    callBtn_ButtonEx.gameObject.SetActive(false);
                    save.gameObject.SetActive(true);
                    myPetIcon_TransferModelItem.ShowUIModel(true);
                    willGetpetIcon_TransferModelItem.ShowUIModel(true);
                    break;
            }
        }

        void ChangeType(DropBtnItem item)
        {
            choesType = item.Index;
            UpdatePetList();
        }
        private void OnPetUpdate(List<string> petId)
        {
            UpdatePetList();
        }
        protected override void OnHide()
        {
            manager.WillGetPetTransferAction -= OnWillGetPetTransferAction;
            manager.HasGetPetTransferAction -= OnHasGetPetTransferAction;
            GameDocument.Instance.PetViewManager.PetUpdateAction -= OnPetUpdate;
            GameDocument.Instance.PetViewManager.PetTeamUpdate -= Manager_PetTeamUpdate;
            StopEffect();
        }
        public void StopEffect()
        {
            if (coroutineEffect != null)
            {
                StopCoroutine(coroutineEffect);
            }
            zhuanhuaEffect.SetActive(false);
            willGetpetIcon_TransferModelItem.gameObject.SetActive(true);
            UpdateView();
        }


    }
}