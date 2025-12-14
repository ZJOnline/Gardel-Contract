using GameClass;
using UnityEngine.UI;

public class MistUnitHudItem_LeftTimes : MistUnitHudItem
{
    public Text TxtLeftTimes;

    public void SetLeftTimes(int leftTimes)
    {
        TxtLeftTimes.text = string.Format(MistBattleEnvironment.LocalStringGetter(6240), leftTimes);
    }
}
