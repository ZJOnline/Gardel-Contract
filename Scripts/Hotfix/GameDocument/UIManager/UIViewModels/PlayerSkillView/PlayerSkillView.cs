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

namespace ETHotfix
{
    [UIViewModel("PlayerSkillView", EnumUIType.Window)]
    public partial class PlayerSkillView : UIViewModelBase
    {
        public const int MaxSkillIndex = 1;

        TeamNumEnum teamNum;
        List<ArtifactObject> cfgs;
        List<ISkillViewData> skillViewDatas = new List<ISkillViewData>();
        List<ISkillViewNewData> skillViewNewDatas = new List<ISkillViewNewData>();
        public TeamTypeEnum teamTypeEnum { get; private set; }
        public BattleSubTypeEnum battleSubType { get; private set; }
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            cfgs = GameDocument.Instance.ArtifactManager.GetAllArtifact();
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void UpdateView()
        {
            SkillScrollView_LoopListView.UpdateList<ISkillViewNewData, PlayerSkillItem>(this, skillViewNewDatas, (it) => it.EquipAction = OnEquip);
        }

        private void OnEquip(ISkillViewNewData skillViewData, bool obj)
        {
            bool isSucess = false;
            if (obj)
            {
                isSucess = skillViewData.AutoEquipSkill();
                if (isSucess)
                {
                    UpdateView();
                }
            }
            else
            {
                isSucess = skillViewData.AutoUnEquipSkill();
                if (isSucess)
                {
                    UpdateView();
                }
            }


        }

        public void SetData(List<PrepareSkillSlot> skillSlots, TeamTypeEnum team, BattleSubTypeEnum battleType)
        {
            teamTypeEnum = team;
            battleSubType = battleType;
            skillViewDatas.Clear();
            skillViewNewDatas.Clear();
            foreach (var it in cfgs)
            {
                NewSkillData skillData = new NewSkillData();
                skillData.Init(it.SkillInfo.SkillID, it.Id, skillSlots);
                skillViewNewDatas.Add(skillData);
            }
            skillViewNewDatas = skillViewNewDatas.OrderByDescending(s => s.IsActived).ToList();
            UpdateView();
        }

        public void SetData(TeamNumEnum teamNum)
        {
            skillViewDatas.Clear();
            this.teamNum = teamNum;
            foreach (var it in cfgs)
            {
                NoramSkillData skillData = new NoramSkillData();
                skillData.Init(it.SkillInfo.SkillID, it.Id, teamNum);
                skillViewDatas.Add(skillData);
            }
            UpdateView();
        }
        public void SetWarData(TheWarTeamData data)
        {
            skillViewDatas.Clear();
            foreach (var it in cfgs)
            {
                WarSkillData skillData = new WarSkillData();
                skillData.Init(it.SkillInfo.SkillID, it.Id, data);
                skillViewDatas.Add(skillData);
            }
            UpdateView();
        }
    }
    public interface ISkillViewData
    {
        int SkillId { get; set; }
        int ArtifactId { get; set; }
        ETTask<bool> AutoEquipSkill();
        ETTask<bool> AutoUnEquipSkill();
        object data { get; set; }
        /// <summary>
        /// -1表示未装备
        /// </summary>
        int GetSkillSlotId();
        /// <summary> 获取指定位置的技能ID,未装备技能返回0 </summary>
        /// <para>slotIndex 范围[0-1]</para>
        /// <returns></returns>
        int GetSkillIdBySlotId(int index);
        void Init(int skillId, int artifactId, object data);

    }
    public class NoramSkillData : ISkillViewData
    {
        public int SkillId { get; set; }
        public object data { get; set; }
        TeamNumEnum teamNum => (TeamNumEnum)data;
        TeamInfo TeamInfoData
        {
            get
            {
                if (GameDocument.Instance.PrepareWarManager.AllTeams.ContainsKey(teamNum))
                    return GameDocument.Instance.PrepareWarManager.AllTeams[teamNum];
                return null;
            }
        }

        public int ArtifactId { get; set; }

        public async ETTask<bool> AutoEquipSkill()
        {
            for (int i = 0; i <= PlayerSkillView.MaxSkillIndex; i++)
            {
                if (GetSkillIdBySlotId(i) == 0)
                {
                    return await GameDocument.Instance.PrepareWarManager.CSUpdateTeamSkill(TeamInfoData.TeamNum, SkillId, TeamSkillState.TssEquip, (TeamSkillPositionEnum)(i + 1));
                }
            }
            return false;
        }

        public async ETTask<bool> AutoUnEquipSkill()
        {
            return await GameDocument.Instance.PrepareWarManager.CSUpdateTeamSkill(TeamInfoData.TeamNum, SkillId, TeamSkillState.TssUnLoad, (TeamSkillPositionEnum)(GetSkillSlotId() + 1));
        }

        public void Init(int skillId, int artifactId, object data)
        {
            this.SkillId = skillId;
            this.data = data;
            this.ArtifactId = artifactId;
        }

        public int GetSkillIdBySlotId(int slotIndex)
        {
            switch (slotIndex)
            {
                case 0:
                    return TeamInfoData.LinkSkillId1;
                case 1:
                    return TeamInfoData.LinkSkillId2;
            }
            return 0;
        }

        public int GetSkillSlotId()
        {
            for (int i = 0; i <= PlayerSkillView.MaxSkillIndex; i++)
            {
                if (GetSkillIdBySlotId(i) == SkillId)
                {
                    return i;
                }
            }
            return -1;
        }
    }
    public class WarSkillData : ISkillViewData
    {
        public int SkillId { get; set; }
        public int ArtifactId { get; set; }
        public object data { get; set; }
        TheWarTeamData team => (TheWarTeamData)data;
        Dictionary<int, TheWarTeamData.TeamSkill> newSkillInfo = new Dictionary<int, TheWarTeamData.TeamSkill>();

        public async ETTask<bool> AutoEquipSkill()
        {
            newSkillInfo.Clear();
            bool isFindIt = false;
            for (int i = 0; i <= PlayerSkillView.MaxSkillIndex; i++)
            {
                int id = GetSkillIdBySlotId(i);
                if (id == 0)
                {
                    if (!isFindIt)
                    {
                        isFindIt = true;
                        id = SkillId;
                    }
                    else
                    {
                        continue;
                    }
                }
                newSkillInfo.Add(i, new TheWarTeamData.TeamSkill(id, GameDocument.Instance.PlayerManager.GetSkillLvl(id)));
            }
            return await team.UpdatePetTeam(newSkillInfo);
        }

        public async ETTask<bool> AutoUnEquipSkill()
        {
            newSkillInfo.Clear();
            for (int i = 0; i <= PlayerSkillView.MaxSkillIndex; i++)
            {
                int id = GetSkillIdBySlotId(i);
                if (id == SkillId || id == 0)
                {
                    //newSkillInfo.Add(i, new TheWarTeamData.TeamSkill(0, 0));
                    continue;
                }
                else
                {
                    newSkillInfo.Add(i, new TheWarTeamData.TeamSkill(id, GameDocument.Instance.PlayerManager.GetSkillLvl(id)));
                }
            }
            return await team.UpdatePetTeam(newSkillInfo);
        }

        public void Init(int skillId, int artifactId, object data)
        {
            this.SkillId = skillId;
            this.data = data;
            this.ArtifactId = artifactId;
        }

        public int GetSkillIdBySlotId(int slotIndex)
        {
            return team.GetOnlySkillIdBySlotId(slotIndex);
        }

        public int GetSkillSlotId()
        {
            for (int i = 0; i <= PlayerSkillView.MaxSkillIndex; i++)
            {
                if (GetSkillIdBySlotId(i) == SkillId)
                {
                    return i;
                }
            }
            return -1;
        }


    }

    public interface ISkillViewNewData
    {
        int SkillId { get; set; }
        int ArtifactId { get; set; }
        List<PrepareSkillSlot> PrepareSkillSlots { get; set; }
        bool AutoEquipSkill();
        bool AutoUnEquipSkill();
        /// <summary>
        /// -1表示未装备
        /// </summary>
        int GetSkillSlotId();
        /// <summary> 获取指定位置的技能ID,未装备技能返回0 </summary>
        /// <para>slotIndex 范围[0-1]</para>
        /// <returns></returns>
        int GetSkillIdBySlotId(int index);
        void Init(int skillId, int artifactId, List<PrepareSkillSlot> prepareSkillSlots);
        bool IsActived { get; }
    }

    public class NewSkillData : ISkillViewNewData
    {
        public int SkillId { get; set; }
        public int ArtifactId { get; set; }
        public List<PrepareSkillSlot> PrepareSkillSlots { get; set; }

        public bool IsActived
        {
            get
            {
                var artifact = GameDocument.Instance.ArtifactManager.GetArtifact(ArtifactId);
                if (artifact != null)
                {
                    return !artifact.IsLocked;
                }

                return false;
            }
        }

        public bool AutoEquipSkill()
        {
            foreach (var item in PrepareSkillSlots)
            {
                if (item != null && item.SkillId == 0)
                {
                    item.SkillId = SkillId;
                    return true;
                }
            }
            return false;
        }

        public bool AutoUnEquipSkill()
        {
            foreach (var item in PrepareSkillSlots)
            {
                if (item != null && item.SkillId == SkillId)
                {
                    item.SkillId = 0;
                    return true;
                }
            }
            return false;
        }

        public int GetSkillIdBySlotId(int index)
        {
            foreach (var item in PrepareSkillSlots)
            {
                if (item != null && item.SlotId == index)
                {
                    return item.SkillId;
                }
            }
            return 0;
        }

        public int GetSkillSlotId()
        {
            foreach (var item in PrepareSkillSlots)
            {
                if (item != null && item.SkillId == SkillId)
                {
                    return item.SlotId;
                }
            }
            return 0;
        }

        public void Init(int skillId, int artifactId, List<PrepareSkillSlot> prepareSkillSlots)
        {
            this.SkillId = skillId;
            this.ArtifactId = artifactId;
            PrepareSkillSlots = prepareSkillSlots;
        }
    }
}
