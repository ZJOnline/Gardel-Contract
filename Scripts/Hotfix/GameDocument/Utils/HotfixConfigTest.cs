using ETHotfix;
using HotfixExcel;
using System.Collections.Generic;
using System.Diagnostics;
/// <summary>
/// 注意：勿删！！！
/// </summary>
public static class HotfixConfigTest
{
    public static void Test()
    {
        Stopwatch watch = new Stopwatch();
        watch.Start();
        List<bool> boolList = new List<bool>();
        List<List<bool>> boolList2 = new List<List<bool>>();
        List<long> longList = new List<long>();
        List<List<long>> longList2 = new List<List<long>>();


        var gameConfigs = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_GameConfig>();
        foreach (var config in gameConfigs)
        {
            Log.Msg(config);
        }

        var configList = gameConfigs.ToList();
        for (var i = 0; i < configList.Count; i++)
        {
            Log.Msg(configList[i]);
        }

        Hotfix_GameConfig gameConfig = gameConfigs["id"][1];
        //int
        Log.Error("int=====maxMailBoxCapacity:" + gameConfig.maxmailboxcapacity);
        //bool
        Log.Error("bool=====useChatSdk:" + (gameConfig.usechatsdk ? "true" : "false"));
        //fix64
        Log.Error("fix64=====DragPetCD:" + gameConfig.dragpetcd);
        //float
        Log.Error("float=====FightDragThreshold:" + gameConfig.fightdragthreshold);

        //intList
        Log.Error("intList=====Begin buyTeamCost");
        foreach (var item in gameConfig.buyteamcost)
        {
            Log.Error(item.ToString());
        }
        Log.Error("End buyTeamCost");

        //intList2
        Log.Error("intList2=====Begin petTransferConsume");
        foreach (var subList in gameConfig.pettransferconsume)
        {
            foreach (var item in subList)
            {
                Log.Error(item.ToString());
            }
        }
        Log.Error("End petTransferConsume");

        //floatList
        Log.Error("floatList=====Begin FightHudInterval");
        foreach (var item in gameConfig.fighthudinterval)
        {
            Log.Error(item.ToString());
        }
        Log.Error("End FightHudInterval");


        var skillLvlConfigs = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_PetSkillLevelConfig>();
        var skillLvlConfigList = skillLvlConfigs.ToList();
        var skillLvlConfig = skillLvlConfigs["key"]["1,1"];
        //floatList2
        Log.Error("floatList2=====Begin abilityList");
        foreach (var subList in skillLvlConfig.abilitylist)
        {
            foreach (var item in subList)
            {
                Log.Error(item.ToString());
            }
        }
        Log.Error("End abilityList");

        //floatList2 空
        Log.Error("floatList2=====Begin initSkillEffect");
        foreach (var subList in skillLvlConfig.initskilleffect)
        {
            foreach (var item in subList)
            {
                Log.Error(item.ToString());
            }
        }
        Log.Error("End initSkillEffect");

        var strResConfigs = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_StringRes>();
        var strResConfig = strResConfigs["id"][4100493];
        //string
        Log.Error("string=====Content_CN:" + strResConfig.content_cn);


        var shopConfigs = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_ShopConfig>();
        var shopConfig = shopConfigs["id"][1];
        //stringList
        //Log.Error("stringList=====Begin shopConfig.sprites");
        //foreach (var item in shopConfig.sprites)
        //{
        //    Log.Error(item.ToString());
        //}
        //Log.Error("End shopConfig.sprites");


        watch.Stop();

    }
}
