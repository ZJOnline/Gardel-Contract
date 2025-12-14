public delegate void TimeScaleChangeDelegate(float @new, float @old);

public interface ITimeSpace
{
    float TimeScale { get; }
    event TimeScaleChangeDelegate TimeScaleChange;
}
