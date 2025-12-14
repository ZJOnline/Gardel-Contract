using ETModel.Proto;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Google.Protobuf;

public class FightCMD_UsePlayerSkill : FightCMDBase<BattleFrameParam_UsePlayerSkill>
{

    protected override void OnSetParam(params object[] data)
    {
        _frameParam.SkillId = (int)data[0];
        _frameParam.Pos = ((FixVector3)data[1]).FixVToFightV();
    }

    protected override void OnSetParam(ByteString byteString)
    {
        _frameParam = BattleFrameParam_UsePlayerSkill.Parser.ParseFrom(byteString);
    }

    protected override void OnExcute(BattleLogic battleLogic)
    {
        BattlePlayer player = battleLogic.GetPlayer(_camp);
        player?.UseSkill(_frameParam.SkillId, _frameParam.Pos.FightVToFixV());
    }

    public override bool CanExcute(BattleLogic battleLogic)
    {
        return battleLogic.IsReady;
    }

    public override string ToString()
    {
        return $"UsePlayerSkill：{_frameParam.SkillId}, Pos：{_frameParam.Pos.X}, {_frameParam.Pos.Y}";
    }
}
