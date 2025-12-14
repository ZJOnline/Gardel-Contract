namespace GameClass
{
    public class OasisUnit : MistUnit
    {
        public OasisUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public long RecoverTimestamp => GetPropertyValueLong(ETModel.Proto.MistUnitPropTypeEnum.MuptOasisRecoverTimestamp);
        public int RecoverCountDown => (int)(0.001f * (RecoverTimestamp - MonoCommonTools.DateTimeToTimestampMono(MistBattleEnvironment.ServerTimeGetter.Invoke())));
        public bool IsRecovering => RecoverTimestamp > MonoCommonTools.DateTimeToTimestampMono(MistBattleEnvironment.ServerTimeGetter.Invoke());
    }
}

