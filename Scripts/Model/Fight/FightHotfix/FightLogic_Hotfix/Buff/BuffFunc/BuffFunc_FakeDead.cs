using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffFunc_FakeDead : BuffFuncBase
{
    private Fix64 _hpRate;
    private FakeDeadData _data;
    protected override void OnInit()
    {
        _data = new FakeDeadData();
        _data.deathId = (int)_args[1];
        _data.fakeDeathId = (int)_args[2];
        _data.rebornId = (int)_args[3];
        _data.fakeDeadHpRate = (Fix64)_args[4];
        _data.rebornHpRate = _args.Count > 5 ? (Fix64)_args[5] : Fix64.Hundred;
        _data.fakeDeadBuffId = _args.Count > 6 ? (int)_args[6] : 0;
        Owner.RegistPreDeadHandler(OnPreDeadHandler);
    }

    protected override void OnDispose()
    {
        Owner.UnRegistPreDeadHandler(OnPreDeadHandler);
        _data = null;
    }

    protected override void OnTrigger()
    {
        Owner.FakeDead(_data);
    }

    private bool OnPreDeadHandler()
    {
        bool isRealDead;
        if (Owner.IsFakeDead)
        {
            isRealDead = true;
        }
        else
        {
            isRealDead = !TryTrigger();
        }
        return isRealDead;
    }
}
