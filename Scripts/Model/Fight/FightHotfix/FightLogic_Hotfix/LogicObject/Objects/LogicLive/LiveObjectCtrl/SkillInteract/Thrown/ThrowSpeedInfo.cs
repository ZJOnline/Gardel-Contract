using FightLogic_Model.Scripts.Core.JsonConfig;
using LitJson;

public class ThrowSpeedInfo
{
    /// <summary>
    /// x轴初速度
    /// </summary>
    public float xInitV;
    /// <summary>
    /// x轴加速度
    /// </summary>
    public float xAcc;
    /// <summary>
    /// y轴上升初速度
    /// </summary>
    public float yUpInitV;
    /// <summary>
    /// y轴上升加速度
    /// </summary>
    public float yUpAcc;
    /// <summary>
    /// y轴上升时间限制（0为不限制，速度减为0是上升结束）
    /// </summary>
    public float yUpMaxTime;
    /// <summary>
    /// 悬停时间
    /// </summary>
    public float suspendDuration;
    /// <summary>
    /// y轴下降初速度
    /// </summary>
    public float yDownInitV;
    /// <summary>
    /// y轴下降加速度
    /// </summary>
    public float yDownAcc;

    public void FromJsonNode(JsonData json)
    {
        xInitV = json["xInitV"].toFloat();
        xAcc = json["xAcc"].toFloat();
        yUpInitV = json["yUpInitV"].toFloat();
        yUpAcc = json["yUpAcc"].toFloat();
        yUpMaxTime = json["yUpMaxTime"].toFloat();
        suspendDuration = json["suspendDuration"].toFloat();
        yDownInitV = json["yDownInitV"].toFloat();
        yDownAcc = json["yDownAcc"].toFloat();
    }
}
