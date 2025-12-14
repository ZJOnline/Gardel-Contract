using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using UnityEngine.UI;
using System.Linq;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("RoleInfo", EnumUIType.Window)]
    public partial class RoleInfo : UIViewModelBase
    {
        public RolePetItem TempItem;

        protected override void OnAwake()
        {

            foreach (var item in ToglleGroup_ToggleGroup.GetComponentsInChildren<Toggle>())
            {
                item.onValueChanged.AddListener(OnToggleValueChanged);
            }

            SetToggle(1);
            ModifyName_ButtonEx.onClick.Add(() => GameDocument.Instance.UIManager.ShowUI<ModifyName>());
            Avatar.OnClick += () => GameDocument.Instance.UIManager.ShowUI<ModifyAvatar>();

            Btn_Close.onClick.Add(() => { Hide(); });

            foreach (var item in RolePetItems_RolePetItem)
            {
                item.OnItemBeginDrag = Item_OnItemBeginDrag;
                item.OnItemDrag = Item_OnItemDrag;
                item.OnItemEndDrag = Item_OnItemEndDrag;
            }
        }

        /// <summary>
        /// 初始选择标签idx(1个人信息,2擂台信息，3设置)
        /// </summary>
        /// <param name="idx"></param>
        public void SetToggle(int idx)
        {
            switch (idx)
            {
                case 2:
                    ContestToggle_Toggle.isOn = true;
                    break;
                case 3:
                    SettingPage_Toggle.isOn = true;
                    break;
                default:
                    RolePage_Toggle.isOn = true;
                    break;
            }
            //OnToggleValueChanged(true);
        }
        private void Item_OnItemBeginDrag(UnityEngine.EventSystems.BaseEventData eventData, RolePetItem item)
        {
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                if (item.petInfo != null && TempItem == null)
                {
                    TempItem = CreateChildController<RolePetItem>(RolePetItem.AssetList.RolePetItem, GameDocument.Instance.UIManager.UIRootCanvas.transform);
                    TempItem.SetData(item.petInfo, item.Index);
                }
            }
        }

        private void Item_OnItemDrag(UnityEngine.EventSystems.BaseEventData eventData, RolePetItem item)
        {
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                Vector2 pos;
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(GameDocument.Instance.UIManager.UIRootCanvas.transform as RectTransform, Input.mousePosition, GameDocument.Instance.UIManager.UIRootCanvas.worldCamera, out pos))
                {
                    item.petItem.gameObject.SetActive(false);
                    if (TempItem != null)
                    {
                        TempItem.gameObject.transform.localPosition = pos;
                        TempItem.BgImage.raycastTarget = false;
                    }
                }

            }
        }

        private void Item_OnItemEndDrag(UnityEngine.EventSystems.BaseEventData eventData, RolePetItem item)
        {
            if (eventData is UnityEngine.EventSystems.PointerEventData pointer)
            {
                if (TempItem != null)
                {
                    TempItem.Dispose();
                    TempItem = null;
                    if (null != pointer.pointerCurrentRaycast.gameObject)
                    {
                        bool flag = false;
                        foreach (var rolePetItem in RolePetItems_RolePetItem)
                        {
                            if (rolePetItem.gameObject == pointer.pointerCurrentRaycast.gameObject && item.gameObject != pointer.pointerCurrentRaycast.gameObject)
                            {
                                flag = true;
                                PetInfo temppet = rolePetItem.petInfo;
                                int pos = rolePetItem.Index;
                                rolePetItem.SetData(item.petInfo, item.Index);
                                item.SetData(temppet, pos);
                                GameDocument.Instance.PlayerManager.SetPetZonePos(rolePetItem.Index, item.Index);
                                break;
                            }
                        }
                        if (flag == false)
                        {
                            item.petItem.gameObject.SetActive(true);
                        }
                    }
                    else
                    { item.petItem.gameObject.SetActive(true); }

                }
            }

        }

        private void OnToggleValueChanged(bool isOn)
        {
            if (isOn)
            {
                if (RolePage_Toggle.isOn)
                    Title_LocalizationText.text = GameDocument.Instance.StrLib[300];
                if (SettingPage_Toggle.isOn)
                    Title_LocalizationText.text = GameDocument.Instance.StrLib[410];
                if (ContestToggle_Toggle.isOn)
                {
                    ContestNode.SetData(GameDocument.Instance.PlayerManager.PlayerId);
                }
            }
        }
        protected override void OnShow()
        {
            RolePage_Toggle.isOn = true;
            var playerManager = GameDocument.Instance.PlayerManager;
           // playerManager.OnPetZoneUpdate += PlayerManager_OnPetZoneUpdate;
            playerManager.OnAvatarUpdate += PlayerManager_OnAvatarUpdate;
            playerManager.OnBorderUpdate += PlayerManager_OnAvatarUpdate;
            playerManager.OnNameUpdate += PlayerManager_OnNameUpdate;
            playerManager.OnOnTotalAbilityUpdate += PlayerManager_OnOnTotalAbilityUpdate;
            lv.text = $"{playerManager.PlayerLv}";
            Id.text = playerManager.PlayerShortId.ToString();
            Exp.value = playerManager.CurExp * 1.0f / playerManager.NextLevelExp;
            ExpText_Text.text = $"{playerManager.CurExp}/{ playerManager.NextLevelExp}";
            Vip_Text.text = $"{playerManager.VipLevel}";
            TitleIdentifyControl_TitleIdentifyControl.SetTitle(playerManager.PlayerTitle);
            SexController_SexController.SetSex(playerManager.Sex);
           // PlayerManager_OnPetZoneUpdate();
            PlayerManager_OnAvatarUpdate();
            PlayerManager_OnNameUpdate();
            PlayerManager_OnOnTotalAbilityUpdate();
            ShowPreparePet();
        }

        private void ShowPreparePet()
        {
            var teamInfo = GameDocument.Instance.PrepareWarManager.AllTeams[Proto.TeamNumEnum.TneTeam1];
            PetNode_UIControlPool.gameObject.SetActive(teamInfo != null);
            List<IPetDisplay> petDisplays = new List<IPetDisplay>();
            if (teamInfo!=null)
            {
                foreach (var item in teamInfo.PetMap)
                {
                    if (item!=null)
                    {
                       var petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(item.PetIdx);
                        if (petInfo!=null)
                        {
                            petDisplays.Add(petInfo);
                        }
                    }
                }
            }
            for (int i = petDisplays.Count; i <=(int)TeamPetPositionEnum.TppePosition15; i++)
            {
                petDisplays.Add(null);
            }
            PetNode_UIControlPool.UpdateList<IPetDisplay, MainLinePassTeamPetItem>(petDisplays);
            BattlePower_Text.text = GameDocument.Instance.PrepareWarManager.GetSelfAbility(BattleSubTypeEnum.BsteMainLineCheckPoint,Proto.TeamNumEnum.TneTeam1).ToKMString();
        }

        private void PlayerManager_OnOnTotalAbilityUpdate()
        {
            //BattlePower_Text.text = GameDocument.Instance.PlayerManager.TotalAbility.ToKMString();
        }

        private void PlayerManager_OnNameUpdate()
        {
            Name_Text.text = GameDocument.Instance.PlayerManager.PlayerName;
        }
        private void PlayerManager_OnAvatarUpdate()
        {
            Avatar.SetSelfData();
        }

        protected override void OnHide()
        {
            if (TempItem != null)
            {
                TempItem.Dispose();
            }
           //GameDocument.Instance.PlayerManager.OnPetZoneUpdate -= PlayerManager_OnPetZoneUpdate;
            GameDocument.Instance.PlayerManager.OnAvatarUpdate -= PlayerManager_OnAvatarUpdate;
            GameDocument.Instance.PlayerManager.OnBorderUpdate -= PlayerManager_OnAvatarUpdate;
            GameDocument.Instance.PlayerManager.OnNameUpdate -= PlayerManager_OnNameUpdate;
            GameDocument.Instance.PlayerManager.OnOnTotalAbilityUpdate -= PlayerManager_OnOnTotalAbilityUpdate;
        }
        private void PlayerManager_OnPetZoneUpdate()
        {
            var petManager = GameDocument.Instance.PetViewManager;
            var playerManager = GameDocument.Instance.PlayerManager;
            for (int i = 0; i < RolePetItems_RolePetItem.Count; i++)
            {
                var petzone = playerManager.PetZone.FirstOrDefault(s => s.Position == i);
                if (petzone != null)
                {
                    PetInfo pet = null;
                    if (petManager.PetDataInfoDic.TryGetValue(petzone.LinkPetIdx, out pet))
                        RolePetItems_RolePetItem[i].SetData(pet, i);
                }
                else
                {
                    RolePetItems_RolePetItem[i].SetData(null, i);
                }
            }
        }
    }
}

