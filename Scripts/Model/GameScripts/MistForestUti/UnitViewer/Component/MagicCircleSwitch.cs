using GameClass;
using UnityEngine;

public class MagicCircleSwitch : MonoBehaviour
{
    public Animation Animation;
    private long _masterId;
    private int _index;

    public void Init(long masterId, int index)
    {
        _masterId = masterId;
        _index = index;
        Animation.Play("mist_fazhen_02_01");
    }

    void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        Animation.Play("mist_fazhen_02_02");
        MistBattleEnvironment.Instance.EventInvoker.ChangeMagicLightState(_masterId, _index);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Animation.Play("mist_fazhen_02_03");
    }
}
