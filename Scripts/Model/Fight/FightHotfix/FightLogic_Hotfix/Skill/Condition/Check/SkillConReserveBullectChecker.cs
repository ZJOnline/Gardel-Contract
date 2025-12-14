public class SkillConReserveBullectChecker : SkillConBaseChecker
{
    private SkillConditionReserveBullet _conditionRB;
    public override bool IsMatch()
    {
        return Caster.ExtDataCenter.GetData<ReserveBulletData>().CurNum >= _conditionRB.needNum;
    }

    protected override void OnDispose()
    {
        _conditionRB = null;
    }

    protected override void OnInit(SkillConditionBase condition)
    {
        _conditionRB = condition as SkillConditionReserveBullet;
    }
}
