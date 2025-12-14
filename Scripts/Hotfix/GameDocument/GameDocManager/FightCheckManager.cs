using ETHotfix.Proto;
using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using Google.Protobuf;
using Newtonsoft.Json;
using static FightCheckUtil;

namespace ETHotfix.GameManager
{
    public class FightCheckManager : GameDocManagerBase
    {
        private FightManager _fightManager;


        private bool _isCheckImmediately = false;

        protected override void OnInit()
        {
            base.OnInit();
            _fightManager = GameDocument.Instance.FightManager;
        }
        public override void Reset()
        {
        }
        public void OnOpenImmediatelyFightCheck(bool isEnable)
        {
            _isCheckImmediately = isEnable;
        }
        public void OnBattleResult()
        {
            var tos = _fightManager.GetBattleResult();
            if (_fightManager.IsPlayback)
            {
                Log.Msg(tos);
                SC_BattleResult battleResult = new SC_BattleResult();
                battleResult.BattleId = _fightManager.BattleId;
                battleResult.WinnerCamp = _fightManager.WinCamp;
                _fightManager.OnBattleResultFromServer(battleResult);
            }
            else
            {
                PrintCheckParam();
                CheckNormalBattle(tos);
            }
        }

        //正常战斗后去本地校验服校验，对比客户端结果和校验结果
        public void CheckNormalBattle(CS_BattleResult tos)
        {
            bool isCheck = _isCheckImmediately && tos.WinnerCamp < 3;
            if (isCheck)
            {
                BattleCheckParam checkParam = new BattleCheckParam();
                checkParam.EnterFightData = _fightManager.CacheEnterResponse;
                checkParam.FrameData = _fightManager.KeyFrames;
                CheckServerParam param = new CheckServerParam();
                param.BattleCheckParam = checkParam.ToByteString().ToByteArray();
                var input = Newtonsoft.Json.JsonConvert.SerializeObject(param);
                var output = HttpUtil.Post(FightCheckUtil.DefaultCheckURL, input);
                CheckServerResult result = JsonConvert.DeserializeObject<CheckServerResult>(output);
                CS_BattleResult battleResult = CS_BattleResult.Parser.ParseFrom(result.data);
                Log.Msg(battleResult);

                string checkResult = JsonConvert.SerializeObject(battleResult);
                string clientResult = JsonConvert.SerializeObject(tos);
                if (clientResult != checkResult)
                {
                    Log.Error("===============注意注意，出现战斗校验不一致===============");
                }
                else
                {
                    Log.Debug("战斗校验一致！");
                }
            }
        }

        //战斗后打印校验输入参数，方便批量校验
        public void PrintCheckParam()
        {
#if !ILRuntime
            if (Define.IsEditorMode)
            {
                if (_fightManager.BattleSubType == BattleSubTypeEnum.BsteVirtualFightEdit)
                {
                    Log.Debug("虚拟战斗操作===》");
                    Log.Debug(BattleDataConverter.FrameDataList2String(_fightManager.KeyFrames));
                }
                else
                {
                    if(_fightManager.CacheEnterResponse != null)
                    {
                        //if (GameDocument.Instance.UIManager.GetUIViewModel<PetFightView>().UIState == UIObject.EnumViewState.Shown)
                        //{
                        FightCheckUtil.CheckServerParam input = new FightCheckUtil.CheckServerParam();
                        BattleCheckParam checkParam = new BattleCheckParam();
                        checkParam.EnterFightData = _fightManager.CacheEnterResponse;
                        checkParam.FrameData = _fightManager.KeyFrames;
                        input.BattleCheckParam = checkParam.ToByteArray();
                        Log.Debug("校验输入===》");
                        Log.Debug(JsonConvert.SerializeObject(input));
                        //}
                    }
                }
            }
#endif
        }
    }
}