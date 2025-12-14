using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using System;
using ETHotfix.Proto;
using System.Linq;
using ETHotfix.UI;

namespace ETHotfix
{
    public class PrepareWarItem : UIControllerBase, IHeedCallUI
    {
        [UIFieldInit("Fallen")]
        public GameObject Fallen;
        [UIFieldInit("Inbattle")]
        public GameObject Inbattle;
        [UIFieldInit("CommPetItem")]
        public GameObject PetItemImage;
        [UIFieldInit("PrepareWarItem")]
        public Image PrepareWarItemBg;
        [UIFieldInit("Add")]
        public Image AddImage;
        [UIFieldInit("Lock")]
        public Image LockImage;
        [UIFieldInit("PrepareWarItem")]
        public Button PrepareWarItemBtn;
        [UIFieldInit("ArenaLock")]
        public GameObject ArenaLockGo;
        [UIFieldInit("bloodValue")]
        public Image bloodValue;
        [UIFieldInit("bloodValueDi")]
        public Image bloodValueDi;
        [UIFieldInit("LockText")]
        public Text LockText;
        [UIFieldInit("TheWarStrength")]
        public UnityEngine.GameObject TheWarStrength;
        [UIFieldInit("TheWarStrengthText")]
        public UnityEngine.UI.Text TheWarStrengthText;

        [UIFieldInit("ResonanceFlag")]
        public UnityEngine.GameObject ResonanceFlag;

        public Action<PrepareWarItem, int> OnClickAction;

        public delegate void OnItemDragHandle(BaseEventData eventData, PrepareWarItem sender);
        public event OnItemDragHandle OnItemDrag;

        public delegate void OnItemEndDragHandle(BaseEventData eventData, PrepareWarItem sender);
        public event OnItemEndDragHandle OnItemEndDrag;

        public delegate void OnItemBeginDragHandle(BaseEventData eventData, PrepareWarItem sender);
        public event OnItemBeginDragHandle OnItemBeginDrag;

        EventTrigger.Entry entryDrag;
        EventTrigger.Entry entryEndDrag;
        EventTrigger.Entry entryBeginDrag;

        public int CurPos;
        public string CurpetIdx;
        public bool IsOpen;
        public IPetDisplay petInfo;

        public TheWarTeamData.TeamSlot teamSlot;
        private TeamTypeEnum viewEnum;
        private CommPetItem commPetItem;
        private bool ArenaLockState;

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.LittleFireDragonDownBattle };

        public IPointerClickHandler InterableUI => PrepareWarItemBtn;

        protected override void OnAwake()
        {
            PrepareWarItemBtn.onClick.Add(() => { OnClickAction?.Invoke(this, CurPos); });
        }

        public void SetData(string petIdx, int LockSum, TeamTypeEnum viewenum)
        {
            viewEnum = viewenum;
            petInfo = null;
            CurpetIdx = petIdx;
            LockImage.gameObject.SetActive(CurPos > LockSum);
            IsOpen = CurPos <= LockSum;
            ArenaLockGo.gameObject.SetActive(false);
            //已解锁
            if (IsOpen)
            {
                if (GameDocument.Instance.PrepareWarManager.UnLockPos.Contains(CurPos))
                {
                    GameDocument.Instance.PrepareWarManager.UnLockPos.Remove(CurPos);
                    LockStatus(viewenum != TeamTypeEnum.TteEpisode);
                    StartCoroutine(LoadUnLockEffect());
                }
                else
                {
                    Init();
                }

            }
            else
            {
                LockStatus(viewenum != TeamTypeEnum.TteEpisode);
            }
        }


        public void SetTheWarTeamSlotData(TheWarTeamData.TeamSlot theWarTeam, bool isOpen)
        {
            viewEnum = TeamTypeEnum.TteTheWar;
            ArenaLockState = false;
            if (theWarTeam != null)
            {
                teamSlot = theWarTeam;
                LockImage.gameObject.SetActive(theWarTeam.IsLocked);
                IsOpen = isOpen;
                ArenaLockGo.gameObject.SetActive(false);
                petInfo = theWarTeam.GetPetInfo()?.ToDisplayData();

                CurpetIdx = theWarTeam.PetIdx.ToString();
                if (IsOpen)
                {
                    if (GameDocument.Instance.PrepareWarManager.UnLockPos.Contains(CurPos))
                    {
                        GameDocument.Instance.PrepareWarManager.UnLockPos.Remove(CurPos);
                        LockStatus();
                        StartCoroutine(LoadUnLockEffect());
                    }
                    else
                    {
                        Init();
                    }
                }
                else
                {
                    LockStatus(false);

                }
            }
            else
            {
                LockStatus(false);

            }

        }
        public void SetTheWarPetData(string sidx)
        {
            long idx = 0;
            CurpetIdx = sidx;
            long.TryParse(sidx, out idx);
            petInfo = GameDocument.Instance.TheWarManager.Environment.PlayerPetPool.GetPetInfoByIdx(idx)?.ToDisplayData();
            Init();
        }
        public void SetArenaLock()
        {
            ArenaLockState = true;
            if (ArenaLockState)
            {
                ArenaLockGo.gameObject.SetActive(LockImage.gameObject.activeSelf == false && ArenaLockState);
            }
        }

        public void SetArenaLockFalse()
        {

            ArenaLockGo.gameObject.SetActive(false);
            ArenaLockState = false;
        }
        private IEnumerator LoadUnLockEffect()
        {
            var effect = CreateUIEffect(UIEffectloader.ui_chongwu_shuliangjiesuo, gameObject.transform);
            yield return new WaitForSeconds(1f);
            ReleaseUIEffect(effect);
            LockImage.gameObject.SetActive(false);
            Init();
            if (GameDocument.Instance.UIManager.GetUIViewModel<PrepareWar>().CurViewEnum == TeamTypeEnum.TteArena)
            {
                if (ArenaLockState)
                {
                    ArenaLockGo.gameObject.SetActive(LockImage.gameObject.activeSelf == false && ArenaLockState);
                }
            }
        }
        private void LockStatus(bool flag = true)
        {
            bloodValueDi.gameObject.SetActive(false);
            bloodValue.gameObject.SetActive(false);
            Fallen.gameObject.SetActive(false);
            Inbattle.gameObject.SetActive(false);
            PetItemImage.gameObject.SetActive(false);
            LockImage.gameObject.SetActive(true);
            AddImage.gameObject.SetActive(false);
            TheWarStrength.SetActive(false);
            ArenaLockGo.gameObject.SetActive(false);
            //if (viewEnum == TeamTypeEnum.TteTheWar)
            //{
            //    LockText.text = teamSlot.SlotAddition;
            //}
            //else
            {
                var config = GameDocument.Instance.PrepareWarManager.FindTeamPositionConfigById(CurPos);
                if (flag && config != null)
                {
                    LockText.text = string.Format(GameDocument.Instance.StrLib[127], config.unlocklv);
                }
                else
                {
                    LockImage.gameObject.SetActive(false);
                    ArenaLockGo.gameObject.SetActive(true);
                    LockText.text = string.Empty;
                }
            }
        }

        public void SetResonanceFlag(List<IBasePet> resonanceList = null)
        {
            ResonanceFlag.SetActive(false);
            if (petInfo != null)
            {
                if(resonanceList == null)
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<PrepareWar>();
                    if (view != null && view.UIState == EnumViewState.Shown)
                    {
                        ResonanceFlag.SetActive(view.ResonanceList.FirstOrDefault((s) => (s.Id == petInfo.Id && s.Rarity <= petInfo.Rarity)) != null);
                    }
                }
                else
                {
                    ResonanceFlag.SetActive(resonanceList.FirstOrDefault((s) => (s.Id == petInfo.Id && s.Rarity <= petInfo.Rarity)) != null);
                }
            }

        }


        private async void Init()
        {
            if ( viewEnum == TeamTypeEnum.TteEpisode)
            {
                petInfo = GameDocument.Instance.MainLineEpisodeManager.FindPetInfoByIdx(CurpetIdx);
            } else if (viewEnum != TeamTypeEnum.TteTheWar)
            {
                petInfo = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(CurpetIdx);
            }
            bloodValueDi.gameObject.SetActive(false);
            if (petInfo != null)
            {
                if (commPetItem == null)
                {
                    commPetItem = CreateChildController<CommPetItem>(PrepareWarItem.AssetList.CommPetItem, PetItemImage.transform);
                    commPetItem.gameObject.transform.SetSiblingIndex(0);
                }
                entryDrag = PrepareWarItemBg.AddListener(EventTriggerType.Drag, (eventData) =>
                 {
                     if (petInfo != null)
                         OnItemDrag?.Invoke(eventData, this);
                 });
                entryEndDrag = PrepareWarItemBg.AddListener(EventTriggerType.EndDrag, (eventData) =>
                 {
                     if (petInfo != null)
                         OnItemEndDrag?.Invoke(eventData, this);
                 });
                entryBeginDrag = PrepareWarItemBg.AddListener(EventTriggerType.BeginDrag, (eventData) =>
                {
                    if (petInfo != null)
                        OnItemBeginDrag?.Invoke(eventData, this);
                });
                commPetItem.SetPet(petInfo);
                //if (viewEnum == TeamTypeEnum.TteMistForest)
                //{
                //    commPetItem.petLevel.text = CommonTools.GetLvlString(GameDocument.Instance.MistBattleManager.GetMistFixLevel());
                //}
                Fallen.gameObject.SetActive(false);
                PetItemImage.gameObject.transform.parent.gameObject.SetActive(true);
                PetItemImage.gameObject.SetActive(true);
                AddImage.gameObject.SetActive(false);
                bloodValue.gameObject.SetActive(viewEnum == TeamTypeEnum.TteCourageTrial ||
                    viewEnum == TeamTypeEnum.TteForeignInvasion || viewEnum == TeamTypeEnum.TteTheWar);
                bloodValueDi.gameObject.SetActive(viewEnum == TeamTypeEnum.TteCourageTrial ||
                    viewEnum == TeamTypeEnum.TteForeignInvasion || viewEnum == TeamTypeEnum.TteTheWar);
                TheWarStrength.SetActive(false);
                //if (petInfo is TheWarUtils.TheWarPetDisplay info)
                //{
                //    //TheWarStrengthText.text = info.Stamina.ToString();
                //}
                if (viewEnum == TeamTypeEnum.TteCourageTrial)
                {
                    var remainPet = GameDocument.Instance.CourageTrialManager.RemainPet.FirstOrDefault(s => s != null && s.PetId == petInfo.InsId);
                    if (remainPet != null)
                    {
                        Fallen.SetActive(remainPet.RemainHpRate <= 0);
                        bloodValue.fillAmount = remainPet.RemainHpRate /PropertyUtil.PROPERTY_RATE;
                    }
                    else
                    {
                        bloodValue.fillAmount = 1f;
                    }
                }
                else if (viewEnum == TeamTypeEnum.TteForeignInvasion)
                {
                    var remainPet = GameDocument.Instance.ForeignInvasionManager.BattlePets.FirstOrDefault(s => s != null && s.PetId == petInfo.InsId);
                    if (remainPet != null)
                    {
                        Fallen.SetActive(remainPet.RemainHpRate <= 0);
                        bloodValue.fillAmount = remainPet.RemainHpRate /PropertyUtil.PROPERTY_RATE;
                    }
                    else
                    {
                        bloodValue.fillAmount = 1f;
                    }
                }
                else if (viewEnum == TeamTypeEnum.TteTheWar)
                {
                    if (petInfo is TheWarUtils.TheWarPetDisplay a)
                    {
                        bloodValue.fillAmount = a.RawData.HPFactor /PropertyUtil.PROPERTY_RATE;
                    }
                }

                ArenaLockGo.gameObject.SetActive(ArenaLockState);
            }
            else
            {
                ArenaLockGo.gameObject.SetActive(ArenaLockState);
                bloodValue.gameObject.SetActive(false);
                Fallen.gameObject.SetActive(false);
                Inbattle.gameObject.SetActive(false);
                PetItemImage.gameObject.SetActive(false);
                AddImage.gameObject.SetActive(false);
                TheWarStrength.SetActive(false);
            }
            SetResonanceFlag();
        }

        public void SetShowData(string petIdx)
        {
            CurpetIdx = petIdx;
            Fallen.gameObject.SetActive(false);
            Inbattle.gameObject.SetActive(false);
            PetItemImage.gameObject.SetActive(false);
            LockImage.gameObject.SetActive(false);
            AddImage.gameObject.SetActive(false);
            Init();
        }
        public void InitPos(int Pos)
        {
            CurPos = Pos;
            Fallen.gameObject.SetActive(false);
            Inbattle.gameObject.SetActive(false);
            PetItemImage.gameObject.SetActive(false);
            LockImage.gameObject.SetActive(true);
            AddImage.gameObject.SetActive(false);
        }


        protected override void OnHide()
        {
            if (entryDrag != null)
                PrepareWarItemBg.RemoveListener(entryDrag);
            if (entryEndDrag != null)
                PrepareWarItemBg.RemoveListener(entryEndDrag);
            if (entryBeginDrag != null)
                PrepareWarItemBg.RemoveListener(entryBeginDrag);

        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {
            if (heedCallType == EnumHeedCallTypeFlag.LittleFireDragonDownBattle)
            {
                if (petInfo != null)
                {
                    return petInfo.Id == 1015;
                }
            }
            return false;
        }
    }
}
