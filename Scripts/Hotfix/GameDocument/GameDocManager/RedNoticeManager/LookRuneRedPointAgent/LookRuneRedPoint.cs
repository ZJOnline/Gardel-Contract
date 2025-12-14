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
    /// <summary>
    /// 查看类符文红点
    /// </summary>
    public class LookRuneRedPoint
    {
        public const string LookRunePetStr = "Pet_";
        /// <summary>
        /// 显示了红点的列表
        /// </summary>
        private static List<LookRuneRedPoint> redPointList = new List<LookRuneRedPoint>();
        public static List<LookRuneRedPoint> RedPointList => redPointList;
        public static List<LookRuneRedPoint> RedPointListToList => redPointList.ToList();
        public static void ClearRedPointList()
        {
            redPointList.Clear();
        }
        public bool RedState => IsValid && RedPointRuneList != null && (RedPointRuneList.Count > 0);
        /// <summary>
        /// 记录的当前红点状态
        /// </summary>
        public bool RecordCurrentState { private set; get; }

        /// <summary>
        /// 未装备，以及装备的宠物不在编队中的表示无效
        /// </summary>
        public bool IsValid { get => !string.IsNullOrEmpty(PetIdx) && IsInTeam; }
        public bool IsInTeam
        {
            get => isInTeam;
            private set
            {
                var last = IsInTeam;
                isInTeam = value;
                if (last != isInTeam)
                    UpdateRedPoint();
            }
        }
        public int Rarity => PetRuneInfo.petRuneConfig.runerarity;
        public int Type => PetRuneInfo.petRuneConfig.runetype;


        public string PetIdx => petRuneInfo.rune.RunePet;
        public PetRuneInfo PetRuneInfo { get => petRuneInfo; private set => petRuneInfo = value; }
        public string RuneId { get => runeId; private set => runeId = value; }
        public Vector2Int RarityTypeKey;

        public static GameManager.RedNoticeTool m_redNoticeTool;
        private string runeId;
        private PetRuneInfo petRuneInfo;
        PetLookRedPoint PetLookRedPoint;
        /// <summary>
        /// 决定是否有红点的列表 可以装备的符文，即比装备的符文品质高
        /// </summary>
        public List<PetRuneInfo> RedPointRuneList
        {
            get
            {
                int rarity = petRuneInfo.petRuneConfig.runerarity;
                int type = petRuneInfo.petRuneConfig.runetype;
                var key = new Vector2Int(rarity, type);

                if (NeedLookNewRuneDic.TryGetValue(key, out var list))
                {
                    return list;
                }
                return null;
            }
        }
        private Dictionary<Vector2Int, List<PetRuneInfo>> NeedLookNewRuneDic;

        private bool isInTeam;


        public LookRuneRedPoint(PetRuneInfo petRune, Dictionary<Vector2Int, List<PetRuneInfo>> needLookNewRuneList)
        {
            PetRuneInfo = petRune;
            runeId = petRune.rune.Id;
            NeedLookNewRuneDic = needLookNewRuneList;
            RarityTypeKey = new Vector2Int(Rarity, Type);
            InitPetTeam();
        }
        public void InitPetTeam()
        {
            var petIdx = PetRuneInfo.rune.RunePet;
            if (!string.IsNullOrEmpty(petIdx))
            {
                var pet = GameDocument.Instance.PetViewManager.FindPetInfoByIdx(petIdx);
                isInTeam = pet.petProto.IsInTeam();
            }
        }
        public void UpdatePetTeam(bool isInTeam)
        {
            IsInTeam = isInTeam;
        }

        public void SetPet(PetLookRedPoint pet)
        {
            PetLookRedPoint = pet;
        }
        private void UpdateRedState(bool redPointState)
        {
            if (redPointState)
            {
                if (!redPointList.Contains(this))
                {
                    redPointList.Add(this);
                }
                if (PetLookRedPoint != null && !PetLookRedPoint.RedPointState)
                {
                    PetLookRedPoint.SetRedPointState(true);
                }
            }
            else
            {
                if (redPointList.Contains(this))
                {
                    redPointList.Remove(this);
                }
            }
            if (RecordCurrentState != redPointState)
                m_redNoticeTool.SetNodeState(RedTreeNodeName.LOOKRUNE_LEAF, redPointState, RuneId);
            RecordCurrentState = redPointState;
        }

        public void CloseRedPoint()
        {
            UpdateRedState(false);
        }
        public bool UpdateRedPoint()
        {
            bool redState = RedState;
            UpdateRedState(RedState);
            return redState;
        }
        public void Dispose()
        {
            if (redPointList.Contains(this))
                redPointList.Remove(this);
        }
        #region base api
        public void ResetInfo()
        {
            var petRune = GameDocument.Instance.RuneManager.GetPetRuneByIdx(RuneId);
            PetRuneInfo = petRune;
        }
        #endregion
    }
}