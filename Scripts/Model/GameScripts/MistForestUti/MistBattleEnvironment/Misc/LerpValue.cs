using UnityEngine;

public class LerpValue
{
    public float RealValue { get; private set; }
    public float TargetValue { get; set; }

    public float LerpSpeed = 1f;
    public void Update()
    {
        if (RealValue == TargetValue) return;

        if (Mathf.Abs(RealValue - TargetValue) <= 0.1f)
        {
            RealValue = TargetValue;
        }
        else
        {
            RealValue = Mathf.Lerp(RealValue, TargetValue, Mathf.Clamp(LerpSpeed, 0, 1));
        }

    }
}
