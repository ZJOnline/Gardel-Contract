using ETHotfix;
using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using Google.Protobuf;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;

public static class FightCheckUtil
{
    public static class FightCheckErrorCode
    {
        public const int Succ = 200;
        public const int Error = 401;
    }

    public class CheckServerParam
    {
        public byte[] BattleCheckParam;
    }
    public class CheckServerResult
    {
        public int errCode = FightCheckErrorCode.Succ;
        public string errMsg = "";
        public byte[] data;
    }

    public class BatchCheckData
    {
        public string input;
        public bool isCheck;
        public int repeatTimes;
    }

    public const string DefaultCheckURL = "http://192.168.0.191:8080/HandleRequest";

    private static string RunClientByJson(string input)
    {
        string output = null;
        try
        {
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();
            BattleCheckParam checkParam = GetCheckParamByJson(input);
            FightStartData fightStartData = FightDataUtil.WrapFightStartData(checkParam.EnterFightData);
            fightStartData.openExternalAuto = false;
            fightStartData.playMode = BattlePlayMode.Normal;
            ClientBattleDriver driver = new ClientBattleDriver();
            var battleLogic = new BattleLogic();
            battleLogic.SetData(fightStartData);
            driver.Init(battleLogic);
            driver.RevertCMD(2000, checkParam.FrameData);
            driver.Stop();
            driver = null;
            CS_BattleResult battleResult = FightDataUtil.GetBattleResult(battleLogic);
            battleLogic.Dispose();
            stopWatch.Stop();
            ETModel.Log.Debug("耗时：" + stopWatch.ElapsedMilliseconds);
            LogMsg(battleResult, "本地结果：");
            output = JsonConvert.SerializeObject(battleResult);
        }
        catch (Exception e)
        {
            output = e.ToString();
            ETHotfix.Log.Error("本地报错：" + e.ToString());
        }
        return output;
    }

    public static string RunCheckByJson(string input)
    {
        var output = HttpUtil.Post(DefaultCheckURL, input);
        CheckServerResult result = JsonConvert.DeserializeObject<CheckServerResult>(output);
        if (result.errCode == FightCheckErrorCode.Succ)
        {
            CS_BattleResult battleResult = CS_BattleResult.Parser.ParseFrom(result.data);
            LogMsg(battleResult, "校验结果：");
            output = JsonConvert.SerializeObject(battleResult);
        }
        else
        {
            ETHotfix.Log.Error(result.errMsg);
        }

        return output;
    }

    public static async ETTask<string> RunCheckByJsonAsync(string input)
    {
        var output = await HttpUtil.PostAsync(DefaultCheckURL, input);
        CheckServerResult result = JsonConvert.DeserializeObject<CheckServerResult>(output);
        if (result.errCode == FightCheckErrorCode.Succ)
        {
            CS_BattleResult battleResult = CS_BattleResult.Parser.ParseFrom(result.data);
            LogMsg(battleResult, "校验结果：");
            output = JsonConvert.SerializeObject(battleResult);
        }
        else
        {
            ETHotfix.Log.Error(result.errMsg);
        }

        return output;
    }

    public static void CheckSync(string input)
    {
        var output = HttpUtil.Post(DefaultCheckURL, input);
        CheckServerResult result = JsonConvert.DeserializeObject<CheckServerResult>(output);
        if (result.errCode == FightCheckErrorCode.Succ)
        {
            CS_BattleResult battleResult = CS_BattleResult.Parser.ParseFrom(result.data);
            LogMsg(battleResult, "同步校验结果：");
        }
        else
        {
            ETHotfix.Log.Error(result.errMsg);
        }
    }

    public async static void CheckAsync(string input)
    {
        try
        {
            Stopwatch watch = new Stopwatch();
            watch.Start();
            var output = await HttpUtil.PostAsync(DefaultCheckURL, input);
            watch.Stop();
            LogMsg("异步校验耗时：" + watch.ElapsedMilliseconds);
            CheckServerResult result = JsonConvert.DeserializeObject<CheckServerResult>(output);
            if (result.errCode == FightCheckErrorCode.Succ)
            {
                CS_BattleResult battleResult = CS_BattleResult.Parser.ParseFrom(result.data);
                LogMsg(battleResult, "异步校验结果：");
            }
            else
            {
                ETHotfix.Log.Error(result.errMsg);
            }
        }
        catch (Exception e)
        {
            ETHotfix.Log.Error(e);
        }
    }

    public static void CheckSyncRepeat(string input, int repeatTimes)
    {
        LogMsg("开始同步校验");
        for (var i = 0; i < repeatTimes; i++)
        {
            CheckSync(input);
        }
    }

    public static void CheckAsyncRepeat(string input, int repeatTimes)
    {
        LogMsg("开始异步校验");
        for (var i = 0; i < repeatTimes; i++)
        {
            CheckAsync(input);
        }
    }


    private static string CheckOneFight(int fightMakeId, string input, bool isCheck)
    {
        CheckServerParam param = Newtonsoft.Json.JsonConvert.DeserializeObject<CheckServerParam>(input);
        BattleCheckParam checkParam = BattleCheckParam.Parser.ParseFrom(param.BattleCheckParam);
        checkParam.EnterFightData.FightMakeId = fightMakeId;
        param.BattleCheckParam = checkParam.ToByteArray();
        input = JsonConvert.SerializeObject(param);
        return CheckOneFight(input, isCheck);
    }

    private static string CheckOneFight(string input, bool isCheck)
    {
        string clientOutput = RunClientByJson(input);
        if (isCheck)
        {
            string checkOutput = RunCheckByJson(input);
            if (clientOutput != checkOutput)
            {
                BattleCheckParam checkParam = GetCheckParamByJson(input);
                ETHotfix.Log.Error("本地和校验不一致, FightMakeId：" + checkParam.EnterFightData.FightMakeId);
            }

        }
        return clientOutput;
    }

    private static async ETTask RepeatCheckOneFight(int fightMakeId, string input, int repeatTimes, bool isCheck)
    {
        FightMake config = LogicConfigManager.Instance.GetExcelData<FightMake>()["id"][fightMakeId];
        if (config == null)
            return;
        var enemy = BattleDataConverter.GetFightMakeMonsters(fightMakeId);
        if (enemy == null || enemy.Count == 0)
        {
            ETHotfix.Log.Debug($"关卡{config.id}没有怪物阵容，跳过！");
            return;
        }

        ETHotfix.Log.Debug($"================开始{fightMakeId}=====================");
        string standardOutput = null;
        for (var i = 0; i < repeatTimes; i++)
        {
            string output = CheckOneFight(fightMakeId, input, isCheck);
            if (i == 0)
            {
                standardOutput = output;
            }
            else
            {
                if (standardOutput != output)
                {
                    ETHotfix.Log.Error("重复校验结果不一致, FightMakeId：" + fightMakeId);
                }
            }
            await Task.Delay(10);
        }
        ETHotfix.Log.Debug($"================结束{fightMakeId}=====================");
    }

    public static void RepeatCheckOneFight(string input, int repeatTimes, bool isCheck)
    {
        BattleCheckParam checkParam = GetCheckParamByJson(input);
        PrintInput(checkParam);

        LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH = "Assets/Bundles/ConfigData";
        LogicJsonDataLoader.JSON_DATA_FOLDER_PATH = "Assets/Bundles/JsonData";

        var fightMakeId = checkParam.EnterFightData.FightMakeId;

        ETHotfix.Log.Debug($"================开始{fightMakeId}=====================");
        string standardOutput = null;
        for (var i = 0; i < repeatTimes; i++)
        {
            string output = CheckOneFight(input, isCheck);
            if (i == 0)
            {
                standardOutput = output;
            }
            else
            {
                if (standardOutput != output)
                {
                    ETHotfix.Log.Error("重复校验结果不一致, FightMakeId：" + fightMakeId);
                }
            }
        }
        ETHotfix.Log.Debug($"================结束{fightMakeId}=====================");
    }


    public static async void BatchCheckCustomFight(string input, int startFightMake, int endFightMake, int repeatTimes, bool isCheck, Action<int, float> setProgress, Action callback)
    {
        ETHotfix.Log.Debug("================================校验开始=====================================");
        PrintInput(input);

        LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH = "Assets/Bundles/ConfigData";
        LogicJsonDataLoader.JSON_DATA_FOLDER_PATH = "Assets/Bundles/JsonData";

        int count = endFightMake - startFightMake + 1;
        for (var i = 0; i < count; i++)
        {
            var fightMakeId = startFightMake + i;
            setProgress?.Invoke(fightMakeId, (float)(i + 1) / count);
            await RepeatCheckOneFight(fightMakeId, input, repeatTimes, isCheck);
        }
        callback?.Invoke();
        ETHotfix.Log.Debug("================================校验结束=====================================");
    }


    public static async void BatchCheckAllFight(string input, int repeatTimes, bool isCheck, Action<int, float> setProgress, Action callback)
    {
        ETHotfix.Log.Debug("================================校验开始=====================================");
        PrintInput(input);

        LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH = "Assets/Bundles/ConfigData";
        LogicJsonDataLoader.JSON_DATA_FOLDER_PATH = "Assets/Bundles/JsonData";

        List<FightMake> list = LogicConfigManager.Instance.GetExcelData<FightMake>().ToList();
        for (var i = 0; i < list.Count; i++)
        {
            var fightMakeId = list[i].id;
            setProgress?.Invoke(fightMakeId, (float)(i + 1) / list.Count);
            await RepeatCheckOneFight(fightMakeId, input, repeatTimes, isCheck);
        }
        callback?.Invoke();
        ETHotfix.Log.Debug("================================校验结束=====================================");
    }

    private static void LogMsg(object msg, string hint = "")
    {
        ETHotfix.Log.Debug(ETHotfix.Dumper.DumpAsString(msg, "<color=#389232>【战斗校验】</color>" + hint));
    }


    private static BattleCheckParam GetCheckParamByJson(string input)
    {
        try
        {
            CheckServerParam param = Newtonsoft.Json.JsonConvert.DeserializeObject<CheckServerParam>(input);
            if (param == null)
            {
                return null;
            }
            BattleCheckParam checkParam = BattleCheckParam.Parser.ParseFrom(param.BattleCheckParam);
            return checkParam;
        }
        catch (Exception e)
        {
            ETHotfix.Log.Error(e);
            return null;
        }
    }

    /// <summary>
    /// 进入战斗
    /// </summary>
    /// <param name="json"></param>
    public static void EnterFightByInput(string input)
    {
        BattleCheckParam checkParam = GetCheckParamByJson(input);
        PrintInput(checkParam);
        var fightStartData = FightDataUtil.WrapFightStartData(checkParam.EnterFightData);
        fightStartData.playMode = BattlePlayMode.ClientPlayback;
        fightStartData.SetKeyFrames(checkParam.FrameData);
        GameDocument.Instance.FightManager.EnterFight(fightStartData);
    }

    public static string PrintInput(string input)
    {
        BattleCheckParam checkParam = GetCheckParamByJson(input);
        return PrintInput(checkParam);
    }

    public static string PrintInput(BattleCheckParam checkParam)
    {
        if (checkParam == null)
            return null;
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("进入战斗数据：");
        sb.AppendLine(ETHotfix.Dumper.DumpAsString(checkParam.EnterFightData));
        sb.AppendLine();
        sb.AppendLine("操作数据：");
        foreach (var data in checkParam.FrameData)
        {
            sb.AppendLine($"帧数：{data.FrameIndex}");
            foreach (var operation in data.Operation)
            {
                IFightCMD cmd = FightCMDFactory.Instance.OperationToCMD(operation);
                sb.AppendLine($"操作：{cmd.ToString()}");
            }
        }
        string log = sb.ToString();
        ETHotfix.Log.Debug(log);
        return log;
    }
}
