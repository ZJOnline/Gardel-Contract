using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class SkillEventThrow : SkillEventBase
{
    public SkillRangeInfo rangeInfo;
    public SkillSeekTargetInfo seekInfo;
    public int maxThrowNum;
    public SkillThrowInfo throwInfo;
    public bool isSetTargetPos;//是否把目标坐标设置在身前
    public float offsetX;//目标设置在身前x轴偏移

    public SkillEventThrow()
    {
        rangeInfo = new SkillRangeInfo();
        seekInfo = new SkillSeekTargetInfo();
        throwInfo = new SkillThrowInfo();
    }

    public override void FromJsonNode(JsonData json)
    {
        base.FromJsonNode(json);
        rangeInfo.FromJsonNode(json["rangeInfo"]);
        seekInfo.FromJsonNode(json["seekInfo"]);
        maxThrowNum = json["maxThrowNum"].toInt();
        throwInfo.FromJsonNode(json["throwInfo"]);
        isSetTargetPos = json["isSetTargetPos"].toBool();
        offsetX = json["offsetX"].toFloat();
    }
}
