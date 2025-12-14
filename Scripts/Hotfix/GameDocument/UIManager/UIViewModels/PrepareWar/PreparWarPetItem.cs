using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ETModel;
using System.Linq;
using ETHotfix.UI;
using GameClass.UI;

namespace ETHotfix
{
  
    public class PreparWarPetItem : UIControllerBase, ILoopListItem<IPetDisplay>, IHeedCallUI
    {
        [UIFieldInit("blood")]
        public Image blood;

        [UIFieldInit("bloodValue")]
        public Image bloodValue;

        [UIFieldInit("Fallen")]
        public Image FallenImage;

        [UIFieldInit("Inbattle")]
        public Image InbattleImage;

        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItem;

        [UIFieldInit("PetItem")]
        public Image PetItemBg;

        [UIFieldInit("PetItem")]
        public ButtonEx PetItemBtn;

        [UIFieldInit("InbattleOther")]
        public LocalizationImage InbattleOther;

        [UIFieldInit("StaminaNode")]
        public UnityEngine.GameObject StaminaNode;

        [UIFieldInit("staminaValue")]
        public UnityEngine.UI.Text staminaValue;

        [UIFieldInit("PetNode")]
        public UnityEngine.GameObject PetNode;

        [UIFieldInit("theResident")]
        public UnityEngine.UI.Image theResident;


        public IPetDisplay pet;
        private EventTrigger.Entry entryDrag;

        public EventTrigger.Entry entryEndDrag;

        private EventTrigger.Entry entryBeginDrag;

        public delegate void OnItemDragHandle(BaseEventData eventData, PreparWarPetItem sender);
        public OnItemDragHandle OnItemDrag;

        public delegate void OnItemEndDragHandle(BaseEventData eventData, PreparWarPetItem sender);
        public OnItemEndDragHandle OnItemEndDrag;

        public delegate void OnItemBeginDragHandle(BaseEventData eventData, PreparWarPetItem sender);
        public OnItemBeginDragHandle OnItemBeginDrag;

        public Action<PreparWarPetItem> action;

        public Action<PreparWarPetItem> Longaction;

        private bool Inbattle;
        public bool InbattleOtherflag;

        private CommPetItem TheWarPetItem;
        protected override void OnAwake()
        {
            PetItemBtn.onClick.Add(() =>
           {
               var page = GameDocument.Instance.UIManager.GetUIViewModel<PrepareWar>();
               if (page != null && page.CurViewEnum == TeamTypeEnum.TteCourageTrial)
               {
                   var remainPet = GameDocument.Instance.CourageTrialManager.RemainPet.FirstOrDefault(s => s != null && pet != null && s.PetId == pet.InsId);
                   if (remainPet != null && remainPet.RemainHpRate > 0 || remainPet == null)
                   {
                       if (pet != null)
                       {
                           action?.Invoke(this);
                       }
                   }
               }
               else if (page != null && page.CurViewEnum == TeamTypeEnum.TteForeignInvasion)
               {
                   var remainPet = GameDocument.Instance.ForeignInvasionManager.BattlePets.FirstOrDefault(s => s != null && pet != null && s.PetId == pet.InsId);
                   if (remainPet != null && remainPet.RemainHpRate > 0 || remainPet == null)
                   {
                       if (pet != null)
                       {
                           action?.Invoke(this);
                       }
                   }
               }
               else
               {
                   if (pet != null)
                   {
                       action?.Invoke(this);
                   }
               }

           });
            PetItemBtn.longOnClick.Add(() =>
            {
                if (pet != null)
                {
                    Longaction?.Invoke(this);
                }
            });

        }

        private TeamTypeEnum TeamTypeEnum;
        private TeamNumEnum TeamNum;
        private IPrepareWar hostView;
        public void SetParameter(IPrepareWar prepareWar, params object[] objs)
        {
            hostView = prepareWar;
            if (hostView.viewType == PrepareWarType.PreparWar&&objs.Count()==2)
            {
                TeamNum =(TeamNumEnum)objs[1];
                TeamTypeEnum = (TeamTypeEnum)objs[0];
            }
            InBattle(pet);
        }
        public void SetData(IPetDisplay data)
        {
            if (data != null)
            {
                InbattleOther.gameObject.transform.parent.gameObject.SetActive(false);
                pet = data;
                //if (pet is TheWarUtils.TheWarPetDisplay theWarPetInfo)
                //{
                //    PetItem.gameObject.SetActive(false);
                //    if (TheWarPetItem == null)
                //    {
                //        TheWarPetItem = CreateChildController<CommPetItem>(PrepareWarItem.AssetList.CommPetItemTheWarSkin, PetNode.transform);
                //    }
                //    TheWarPetItem.gameObject.SetActive(true);
                //    TheWarPetItem.SetPet(data, true);
                //}
                //else
                //{
                if (TheWarPetItem != null)
                {
                    TheWarPetItem.gameObject.SetActive(false);
                }
                PetItem.gameObject.SetActive(true);
                PetItem.SetPet(data, true);
                //}

                if (data != null)
                {
                    //Name.text = GameDocument.Instance.StrLib[data.petConfig.petname];
                }
                FallenImage.gameObject.SetActive(false);
                InbattleImage.gameObject.SetActive(false);
                theResident.gameObject.SetActive(false);
                Inbattle = false;
                blood.gameObject.SetActive(false);
                StaminaNode.gameObject.SetActive(false);
            }
        }

        public void InBattle(IPetDisplay data)
        {
            if (hostView.viewType == PrepareWarType.PreparWar)
            {
                switch (TeamTypeEnum)
                {
                    case TeamTypeEnum.TteCourageTrial:
                        {
                            blood.gameObject.SetActive(TeamTypeEnum == TeamTypeEnum.TteCourageTrial);
                            var remainPet = GameDocument.Instance.CourageTrialManager.RemainPet.FirstOrDefault(s => s != null && pet != null && s.PetId == pet.InsId);
                            if (remainPet != null)
                            {
                                FallenImage.gameObject.SetActive(remainPet.RemainHpRate <= 0);
                                bloodValue.fillAmount = remainPet.RemainHpRate / PropertyUtil.PROPERTY_RATE;
                            }
                            else
                            {
                                bloodValue.fillAmount = 1f;
                            }
                            Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                            InbattleImage.gameObject.SetActive(Inbattle);
                            InbattleOtherflag = false;
                        }
                        break;
                    case TeamTypeEnum.TteMine:
                        {
                            bool inbattle1 = data.IsPrepare((int)TeamNumEnum.TneMine1) && (int)TeamNum != (int)TeamNumEnum.TneMine1;
                            bool inbattle2 = data.IsPrepare((int)TeamNumEnum.TneMine2) && (int)TeamNum != (int)TeamNumEnum.TneMine2;
                            bool inbattle3 = data.IsPrepare((int)TeamNumEnum.TneMine3) && (int)TeamNum != (int)TeamNumEnum.TneMine3;
                            InbattleOtherflag = inbattle1 || inbattle2 || inbattle3;
                            InbattleOther.gameObject.transform.parent.gameObject.SetActive(InbattleOtherflag);
                            if (inbattle1)
                            {
                                InbattleOther.SetSprite(UISpriteLoader.PrepareWar._beizhan_Team1, true);
                            }
                            else if (inbattle2)
                            {
                                InbattleOther.SetSprite(UISpriteLoader.PrepareWar._beizhan_Team2, true);
                            }
                            else if (inbattle3)
                            {
                                InbattleOther.SetSprite(UISpriteLoader.PrepareWar._beizhan_Team3, true);
                            }
                            InbattleImage.gameObject.SetActive(InbattleOtherflag);
                            Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                            InbattleImage.gameObject.SetActive(Inbattle);
                        }
                        break;
                    case TeamTypeEnum.TteArena:
                        {
                            var view = GameDocument.Instance.UIManager.GetUIViewModel<PrepareWar>();
                            if (view != null)
                            {
                                bool inbattle1 = false;
                                bool inbattle2 = false;
                                bool inbattle3 = false;
                                if (view.arenaTeamType == ArenaTeamEnum.Attack)
                                {
                                    inbattle1 = data.IsPrepare((int)TeamNumEnum.TneArenaAttack1) && (int)TeamNum != (int)TeamNumEnum.TneArenaAttack1;
                                    inbattle2 = data.IsPrepare((int)TeamNumEnum.TneArenaAttack2) && (int)TeamNum != (int)TeamNumEnum.TneArenaAttack2;
                                    inbattle3 = data.IsPrepare((int)TeamNumEnum.TneArenaAttack3) && (int)TeamNum != (int)TeamNumEnum.TneArenaAttack3;
                                }
                                else
                                {
                                    inbattle1 = data.IsPrepare((int)TeamNumEnum.TneArenaDefense1) && (int)TeamNum != (int)TeamNumEnum.TneArenaDefense1;
                                    inbattle2 = data.IsPrepare((int)TeamNumEnum.TneArenaDefense2) && (int)TeamNum != (int)TeamNumEnum.TneArenaDefense2;
                                    inbattle3 = data.IsPrepare((int)TeamNumEnum.TneArenaDefense3) && (int)TeamNum != (int)TeamNumEnum.TneArenaDefense3;
                                }
                                InbattleOtherflag = inbattle1 || inbattle2 || inbattle3;
                                InbattleOther.gameObject.transform.parent.gameObject.SetActive(InbattleOtherflag);
                                if (inbattle1)
                                {
                                    InbattleOther.SetSprite(UISpriteLoader.PrepareWar._beizhan_Team1, true);
                                }
                                else if (inbattle2)
                                {
                                    InbattleOther.SetSprite(UISpriteLoader.PrepareWar._beizhan_Team2, true);
                                }
                                else if (inbattle3)
                                {
                                    InbattleOther.SetSprite(UISpriteLoader.PrepareWar._beizhan_Team3, true);
                                }
                                InbattleImage.gameObject.SetActive(inbattle1 || inbattle2 || inbattle3);
                                // Inbattle = data.IsPrepare((int)page.CurTeamInfo.TeamNum);
                                Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                                InbattleImage.gameObject.SetActive(Inbattle);

                            }
                        }
                        break;
                    case TeamTypeEnum.TteTheWar:
                        {
                            //int teamIndex = CalcPetInTeamIndex((int)page.CurTheWarTeamInfo.TeamType, pet);
                            //InbattleOtherflag = teamIndex != -1;
                            //InbattleOther.gameObject.transform.parent.gameObject.SetActive(InbattleOtherflag);
                            //var iconName = GetIconByTeamIndex(teamIndex);
                            //InbattleOther.SetSprite(iconName, true);
                            //InbattleImage.gameObject.SetActive(InbattleOtherflag);
                            Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                            InbattleImage.gameObject.SetActive(Inbattle);
                            if (data is TheWarUtils.TheWarPetDisplay a)
                            {
                                theResident.gameObject.SetActive(a.RawData.IsResident);
                                blood.gameObject.SetActive(true);
                                FallenImage.gameObject.SetActive(a.RawData.HPFactor <= 0);
                                bloodValue.fillAmount = a.RawData.HPFactor / PropertyUtil.PROPERTY_RATE;
                            }
                        }
                        break;
                    case TeamTypeEnum.TteForeignInvasion:
                        {
                            blood.gameObject.SetActive(TeamTypeEnum == TeamTypeEnum.TteForeignInvasion);
                            var remainPet = GameDocument.Instance.ForeignInvasionManager.BattlePets.FirstOrDefault(s => s != null && pet != null && s.PetId == pet.InsId);
                            if (remainPet != null)
                            {
                                FallenImage.gameObject.SetActive(remainPet.RemainHpRate <= 0);
                                bloodValue.fillAmount = remainPet.RemainHpRate / PropertyUtil.PROPERTY_RATE;
                            }
                            else
                            {
                                bloodValue.fillAmount = 1f;
                            }
                            Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                            InbattleImage.gameObject.SetActive(Inbattle);
                        }
                        break;
                    default:
                        Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                        InbattleImage.gameObject.SetActive(Inbattle);
                        InbattleOtherflag = false;
                        //if (TeamTypeEnum == TeamTypeEnum.TteMistForest)
                        //{
                        //    PetItem.petLevel.text = CommonTools.GetLvlString(GameDocument.Instance.MistBattleManager.GetMistFixLevel());
                        //}
                        break;
                }
            }
            else
            {
                Inbattle = hostView.InbattlePetIdList.Contains(pet.InsId);
                InbattleImage.gameObject.SetActive(Inbattle);
                InbattleOtherflag = false;
            }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetCanSetToTeam, EnumHeedCallTypeFlag.PrepareWar_FirstPet, EnumHeedCallTypeFlag.FlameWitchToTeam };

        public IPointerClickHandler InterableUI => PetItemBtn;
        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.PetCanSetToTeam)
            {
                return !Inbattle;
            }
            if (heedCallType == EnumHeedCallTypeFlag.PrepareWar_FirstPet)
            {
                var page = GameDocument.Instance.UIManager.GetUIViewModel<PrepareWar>();

                return page.GetPetIndexInSelectPetList(pet) == 0;
            }
            if (heedCallType == EnumHeedCallTypeFlag.FlameWitchToTeam)
            {
                if (pet != null)
                {
                    return !Inbattle && pet.Id == 4023;
                }
            }

            return false;
        }

        protected override void OnDispose()
        {
            if (TheWarPetItem != null)
            {
                TheWarPetItem.Dispose();
                TheWarPetItem = null;
            }
        }

        public int CalcPetInTeamIndex(int currentTeam, IPetDisplay pet)
        {
            int enumValue = (int)ETModel.Proto.WarTeamType.WttAttackTeam;
            if (pet.IsPrepare(enumValue) && currentTeam != enumValue)
            {
                return enumValue;
            }
            //enumValue = (int)ETModel.Proto.WarTeamType.WttDefenseTeam1;
            //if (pet.IsPrepare(enumValue) && currentTeam != enumValue)
            //{
            //    return enumValue;
            //}
            //enumValue = (int)ETModel.Proto.WarTeamType.WttDefenseTeam2;
            //if (pet.IsPrepare(enumValue) && currentTeam != enumValue)
            //{
            //    return enumValue;
            //}
            //enumValue = (int)ETModel.Proto.WarTeamType.WttDefenseTeam3;
            //if (pet.IsPrepare(enumValue) && currentTeam != enumValue)
            //{
            //    return enumValue;
            //}

            return -1;
        }

        public string GetIconByTeamIndex(int index)
        {
            if (index == 1)
            {
                return UISpriteLoader.PrepareWar._beizhan_Team1;
            }
            else if (index == 2)
            {
                return UISpriteLoader.PrepareWar._beizhan_Team2;
            }
            else if (index == 3)
            {
                return UISpriteLoader.PrepareWar._beizhan_Team3;
            }
            else if (index == 4)
            { return UISpriteLoader.PrepareWar._beizhan_Team3; }
            return string.Empty;
        }
    }
}
