using ETHotfix.GameManager;
using ETHotfix.PetUtils;
using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ETHotfix
{
    public class PetLookRedPoint
    {
        public static GameManager.RedNoticeTool m_redNoticeTool;

        public const string LookRunePetStr = "Pet_";

        public List<LookRuneRedPoint> RuneRedPoints = new List<LookRuneRedPoint>();
        private PetInfo petInfo;
        public bool IsInTeam => petInfo.petProto.IsInTeam();

        public bool RedPointState { get => redPointState; private set => redPointState = value; }

        private bool redPointState;
        public PetLookRedPoint(PetInfo pet)
        {
            petInfo = pet;
        }
        public void EquipOneRune(LookRuneRedPoint runePoint)
        {
            RuneRedPoints.Add(runePoint);
            runePoint.SetPet(this);
            runePoint.UpdatePetTeam(IsInTeam);
        }
        public void UnEquipOneRune(LookRuneRedPoint runePoint)
        {
            RuneRedPoints.Remove(runePoint);
            if (IsInTeam)
            {
                runePoint.CloseRedPoint();
            }
            runePoint.SetPet(null);
        }
        /// <summary>
        /// 会改变符文红点状态,更新子符文
        /// </summary>
        /// <param name="updateChildren"></param>
        public void UpdateRuneRedListPointState()
        {
            bool isRedPoint = false;
            foreach (var item in RuneRedPoints)
            {
                if (item.UpdateRedPoint())
                {
                    isRedPoint = true;
                }
            }
            if (redPointState != isRedPoint)
            {
                SetRedPointState(isRedPoint);
            }
        }
        /// <summary>
        /// 不会改变符文红点状态,根据新宠物红点更新宠物红点
        /// </summary>
        public void UpdatePetStateByRuneState()
        {
            bool isRedPoint = false;
            foreach (var item in RuneRedPoints)
            {
                if (item.RecordCurrentState)
                {
                    isRedPoint = true;
                    break;
                }
            }
            if (redPointState != isRedPoint)
            {
                SetRedPointState(isRedPoint);
            }
        }
        public void SetRedPointState(bool redPointState)
        {
            this.redPointState = redPointState;
            m_redNoticeTool.SetNodeState(RedTreeNodeName.LOOKRUNE_LEAF, redPointState, LookRunePetStr + petInfo.InsId);
        }
        public void RemovePet()
        {
            CloseRedPoint();
            foreach (var item in RuneRedPoints)
            {
                item.CloseRedPoint();
            }
            RuneRedPoints.Clear();
        }
        public void CloseRedPoint()
        {
            SetRedPointState(false);
        }
        public void UpdateTeamState()
        {
            bool isInTeam = IsInTeam;
            foreach (var item in RuneRedPoints)
            {
                item.UpdatePetTeam(isInTeam);
            }
            UpdatePetStateByRuneState();
        }
    }
}