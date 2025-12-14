using GameClass;

public class SealColumnUnit : MistUnit
{
    public bool IsLight => GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptSealColumnState);
    public int SubmitRewardId => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptSealColumnSubmitRewardId);

    public SealColumnUnit(NetPropertyMeta meta) : base(meta)
    {
    }
}
