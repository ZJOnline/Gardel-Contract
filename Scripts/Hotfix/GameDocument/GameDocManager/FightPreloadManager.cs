using ETHotfix;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using System;
using System.Collections.Generic;
using System.Linq;

public class FightPreloadManager : GameDocManagerBase
{
    private ResourcesComponent _resourceComponent;
    private List<string> _preloadList = new List<string>();
    private float _preloadProgress = 0;
    protected override void OnInit()
    {
        base.OnInit();
        _resourceComponent = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
    }

    public override void Reset()
    {
    }

    public async ETTask StartPreload(FightStartData startData)
    {
        try
        {
            _preloadProgress = 0;
            List<string> lastPreloadList = _preloadList.ToList();
            Analyze(startData);
            List<string> loadList = _preloadList.ToList();
            foreach (var abName in lastPreloadList)
            {
                if (_preloadList.Contains(abName))
                {
                    if (loadList.Contains(abName))
                    {
                        loadList.Remove(abName);
                    }
                }
                else
                {
                    _resourceComponent.UnloadBundle(abName);
                }
            }
            await SetPreloadProgress(0.1f);

            int loadCount = loadList.Count;
            ETHotfix.Log.Debug("战斗预加载资源数量：" + loadCount);
            ETHotfix.Log.Msg(loadList);
            for (var i = 0; i < loadCount; i++)
            {
                _resourceComponent.LoadBundle(loadList[i]);
                if (i % 2 == 0)
                    await SetPreloadProgress(0.1f + ((float)i / loadCount) * 0.9f);
            }
            await SetPreloadProgress(1);

        }
        catch (Exception ex)
        {
            ETModel.Log.Debug(ex.ToString());
        }
        finally
        {
            await SetPreloadProgress(1);
        }
    }

    public float GetPreloadProgress()
    {
        return _preloadProgress;
    }

    private async ETTask SetPreloadProgress(float progress)
    {
        _preloadProgress = progress;
        await Awaiters.NextFrame;
    }

    private void Analyze(FightStartData startData)
    {
        _preloadList.Clear();
        FightMake fightMakeConfig = GameDocument.Instance.ExcelLoader.GetExcelData<FightMake>()["id"][startData.fightMakeId];
        AnalyzeMap(fightMakeConfig);
        AnalyzePets(startData, fightMakeConfig);
    }

    private void AnalyzeMap(FightMake fightMakeConfig)
    {
        AddMap(fightMakeConfig.mapid);
        FightMapConfig mapConfig = GameDocument.Instance.ExcelLoader.GetExcelData<FightMapConfig>()["id"][fightMakeConfig.mapid];
        Basement selfBaseConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Basement>()["id"][mapConfig.selfbasementid];
        Basement enemyBaseConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Basement>()["id"][mapConfig.enemybasementid];
        AddSpine(selfBaseConfig.spineid);
        AddSpine(enemyBaseConfig.spineid);
    }

    private void AnalyzePets(FightStartData startData, FightMake fightMakeConfig)
    {
        if (startData.virtualFightId > 0)
        {
            AnalyzeVirtualFightPets(startData.virtualFightId);
        }
        else
        {
            AnalyzeNormalFightPets(startData, fightMakeConfig);
        }
    }

    private void AnalyzeVirtualFightPets(int virtualFightId)
    {
        VirtualFightConfig config = LogicConfigManager.Instance.VirtualFightConfig_id[virtualFightId];
        foreach (var petId in config.selfpets)
        {
            AnalyzeVirutalFightPet(petId);
        }
        foreach (var petId in config.enemypets)
        {
            AnalyzeVirutalFightPet(petId);
        }
    }

    private void AnalyzeVirutalFightPet(int virtualFightPetId)
    {
        VirtualFightPet virtualFightPetCfg = LogicConfigManager.Instance.VirtualFightPet_id[virtualFightPetId];
        AddSpine(virtualFightPetCfg.petcfgid);

        List<PetSkillData> skillList = PetConfigUtil.GetVirtualFightPetSkillList(virtualFightPetCfg);
        foreach (var petSkillData in skillList)
        {
            AnalyzePetSkill(petSkillData);
        }
    }

    private void AnalyzeNormalFightPets(FightStartData startData, FightMake fightMakeConfig)
    {
        C_BattlePlayerInfo selfPlayerInfo = null;
        foreach (var playerInfo in startData.playerInfoList)
        {
            if (playerInfo.camp == startData.camp)
            {
                selfPlayerInfo = playerInfo;
            }
            foreach (var petData in playerInfo.petList)
            {
                AnalyzePet(petData.petCfgId, petData.petLevel, petData.petEvolutionLvl);
            }
        }

        List<MonsterStruct> monsters = BattleDataConverter.GetFightMakeMonsters(startData.fightMakeId, startData.monsterDynamicLvl);
        foreach (var monster in monsters)
        {
            int monsterCfgId = monster.monsterId;
            MonsterConfig monsterCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MonsterConfig>()["id"][monsterCfgId];
            int petCfgId = monsterCfg.petcfgid;
            PetBaseProperties petConfig = PetConfigUtil.GetPetConfig(petCfgId);
            int petLevel = BattleDataConverter.GetRealMonsterLevel(monster.level, startData.monsterDynamicLvl);
            AnalyzePet(petCfgId, petLevel, monster.evolution);
        }
    }


    private void AnalyzePet(int petCfgId, int petLevel, int petEvolution)
    {
        var spineId = PetConfigUtil.GetSpineId(petCfgId, petEvolution);
        AddSpine(spineId);

        List<PetSkillData> skillList = PetConfigUtil.GetPetSkillList(petCfgId, petLevel, petEvolution);
        foreach (var petSkillData in skillList)
        {
            AnalyzePetSkill(petSkillData);
        }
    }

    private void AnalyzePetSkill(PetSkillData petSkillData)
    {
        PetSkillConfig skillConfig = PetConfigUtil.GetSkillConfig(petSkillData.skillId);
        PetSkillLevelConfig skillLvlConfig = PetConfigUtil.GetSkillLevelConfig(petSkillData.skillId, petSkillData.skillLevel);
        if (skillConfig.hasskillinfo == 1)
        {
            SkillInfo skillInfo = PetConfigUtil.GetPetSkillInfo(petSkillData.skillId);
            if (skillInfo != null)
            {
                foreach (var skillEvent in skillInfo.skillEvents)
                {
                    AnalyzeSkillEvent(skillEvent);
                }
            }
        }
    }

    private void AnalyzeSkillEvent(SkillEventBase skillEvent)
    {
        switch (skillEvent)
        {
            case SkillEventFx eventFx:
                AddEffect(eventFx.bodyEffectInfo.effectInfo.effectName);
                break;
            case SkillEventHitSelf eventHitSelf:
                AnalyzeHitNode(eventHitSelf.hitNode);
                break;
            case SkillEventAOE eventAOE:
                AnalyzeAOE(eventAOE);
                break;
            case SkillEventBullet eventBullet:
                AnalyzeBullet(eventBullet);
                break;
        }
        foreach (var child in skillEvent.children)
        {
            AnalyzeSkillEvent(child);
        }
    }

    private void AnalyzeAOE(SkillEventAOE eventAOE)
    {
        AddEffect(eventAOE.aoeInfo.effectInfo.skillEffectInfo.effectName);
        AnalyzeHitNode(eventAOE.aoeInfo.hitInfo.hitNode);
    }

    private void AnalyzeBullet(SkillEventBullet eventBullet)
    {
        AddEffect(eventBullet.bulletInfo.eventEffect.lineEffectName);
        AddEffect(eventBullet.bulletInfo.eventEffect.runningEffect.effectName);
        AnalyzeHitNode(eventBullet.bulletInfo.hitNode);
    }


    private void AnalyzeHitNode(ISkillNodeData node)
    {
        switch (node)
        {
            case SkillHitHitNode hitNode:
                AddEffect(hitNode.bodyEffectInfo.effectInfo.effectName);
                break;
            case SkillHitOtherHitNode otherHitNode:
                AddEffect(otherHitNode.bodyEffectInfo.effectInfo.effectName);
                break;
            case SkillHitParallelNode parallelNode:
                AnalyzeHitNodeList(parallelNode.children);
                break;
            case SkillHitRandomNode randomNode:
                AnalyzeHitNodeList(randomNode.children);
                break;
            case SkillHitConditionNode conditionNode:
                AnalyzeHitNode(conditionNode.matchNode);
                AnalyzeHitNode(conditionNode.unMatchNode);
                break;
        }
    }

    private void AnalyzeHitNodeList(List<ISkillNodeData> nodeList)
    {
        foreach (var node in nodeList)
        {
            AnalyzeHitNode(node);
        }
    }

    private void AddEffect(string effectName)
    {
        if (!string.IsNullOrEmpty(effectName))
        {
            string abName = ResourcesHelper.GetAbName(effectName, AssetType.Effect);
            AddToPreloadList(abName);
        }
    }

    private void AddSpine(int spineId)
    {
        if (spineId > 0)
        {
            string abName = ResourcesHelper.GetAbName(spineId.ToString(), AssetType.Model);
            AddToPreloadList(abName);
        }
    }

    private void AddMap(int mapId)
    {
        if (mapId > 0)
        {
            string name = "FightMap_" + mapId;
            string abName = ResourcesHelper.GetAbName(name, AssetType.FightMap);
            AddToPreloadList(abName);
        }
    }

    private void AddToPreloadList(string abName)
    {
        if (!_preloadList.Contains(abName))
        {
            _preloadList.Add(abName);
        }
    }
}
