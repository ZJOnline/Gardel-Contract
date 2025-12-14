public class SkillConNoneChecker : SkillConBaseChecker
{
    public override bool IsMatch()
    {
        return true;
    }

    protected override void OnDispose()
    {
    }

    protected override void OnInit(SkillConditionBase condition)
    {
    }
}
