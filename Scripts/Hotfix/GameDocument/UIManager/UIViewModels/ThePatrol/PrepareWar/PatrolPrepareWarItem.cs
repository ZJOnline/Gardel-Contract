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

namespace ETHotfix
{
    public class PatrolPrepareWarItem : UIControllerBase
    {
        [UIFieldInit("Inbattle")]
        public GameObject Inbattle;
        [UIFieldInit("CommPetItem")]
        public CommPetItem PetItemImage;
        [UIFieldInit("PrepareWarItem")]
        public Image PrepareWarItemBg;
        [UIFieldInit("Add")]
        public Image AddImage;
        [UIFieldInit("Lock")]
        public Image LockImage;
        [UIFieldInit("PrepareWarItem")]
        public Button PrepareWarItemBtn;
        [UIFieldInit("ForeignAid")]
        public GameObject ForeignAid;

        [UIFieldInit("LockText")]
        public Text LockText;

        [UIFieldInit("ResonanceFlag")]
        public UnityEngine.GameObject ResonanceFlag;

        public Action<PatrolPrepareWarItem, int> OnClickAction;

        public delegate void OnItemDragHandle(BaseEventData eventData, PatrolPrepareWarItem sender);
        public event OnItemDragHandle OnItemDrag;

        public delegate void OnItemEndDragHandle(BaseEventData eventData, PatrolPrepareWarItem sender);
        public event OnItemEndDragHandle OnItemEndDrag;

        public delegate void OnItemBeginDragHandle(BaseEventData eventData, PatrolPrepareWarItem sender);
        public event OnItemBeginDragHandle OnItemBeginDrag;

        EventTrigger.Entry entryDrag;
        EventTrigger.Entry entryEndDrag;
        EventTrigger.Entry entryBeginDrag;

        public int CurPos;
        public string CurpetIdx;
        public bool IsOpen;
        public PetInfo petInfo;
        private PrepareWarManager mgr;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.PrepareWarManager;
            PrepareWarItemBtn.onClick.Add(() => { OnClickAction?.Invoke(this, CurPos); });
        }

        public void SetData(string petIdx, int LockSum)
        {
            petInfo = null;
            CurpetIdx = petIdx;
            LockImage.gameObject.SetActive(CurPos > LockSum);
            IsOpen = CurPos <= LockSum;
            ForeignAid.SetActive(mgr.HelpPetInfos != null && mgr.HelpPetInfos.FirstOrDefault((it) => it.petProto.Id == petIdx) != null);
            //已解锁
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
                LockStatus();
            }
        }
        private IEnumerator LoadUnLockEffect()
        {
            var effect = CreateUIEffect(UIEffectloader.ui_chongwu_shuliangjiesuo, gameObject.transform);
            yield return new WaitForSeconds(1f);
            ReleaseUIEffect(effect);
            LockImage.gameObject.SetActive(false);
            Init();
        }
        private void LockStatus()
        {
            Inbattle.gameObject.SetActive(false);
            PetItemImage.gameObject.SetActive(false);
            LockImage.gameObject.SetActive(true);
            AddImage.gameObject.SetActive(false);
            var config = GameDocument.Instance.PrepareWarManager.FindTeamPositionConfigById(CurPos);
            if (config != null)
            {
                LockText.text = string.Format(GameDocument.Instance.StrLib[127], config.unlocklv);
            }

        }
        public void SetResonanceFlag()
        {
            ResonanceFlag.SetActive(false);
            if (petInfo != null)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<PatrolPrepareWarView>();
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    ResonanceFlag.SetActive(VibrationManager.Ins.IsPetTeamResonance(view.ResonanceList, petInfo));
                }
            }

        }
        private void Init()
        {
            petInfo = GameDocument.Instance.PrepareWarManager.FindPetInfoInTeam(CurpetIdx);
            if (petInfo != null)
            {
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
                PetItemImage.SetPet(petInfo);
                PetItemImage.gameObject.SetActive(true);
                AddImage.gameObject.SetActive(false);
            }
            else
            {
                Inbattle.gameObject.SetActive(false);
                PetItemImage.gameObject.SetActive(false);
                AddImage.gameObject.SetActive(false);
            }

        }

        public void SetShowData(string petIdx)
        {
            CurpetIdx = petIdx;
            Inbattle.gameObject.SetActive(false);
            PetItemImage.gameObject.SetActive(false);
            LockImage.gameObject.SetActive(false);
            AddImage.gameObject.SetActive(false);
            Init();
        }
        public void InitPos(int Pos)
        {
            CurPos = Pos;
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
    }
}
