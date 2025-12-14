public class BuffFunc_ActivityBuffGrowth : BuffFuncBase
{
    private int _oldStack = 0;
    protected override void OnInit()
    {
        _oldStack = 0;
        _buff.OnActiveAction += UpdateGrowth;
        UpdateGrowth();
    }

    protected override void OnDispose()
    {
        _oldStack = 0;
        _buff.OnActiveAction -= UpdateGrowth;
    }

    protected override void OnTrigger()
    {
    }

    private void UpdateGrowth()
    {
        int newStack = _buff.RealStackCount;
        if (newStack > _oldStack)
        {
            var addAttr = PropertyUtil.GetActivityBossGrowth(_oldStack, newStack);
            _oldStack = newStack;
            foreach (var kv in addAttr.Item1)
            {
                Owner.ChangeAttribute(kv.Key, kv.Value, AttrParamEnum.Value1);
            }
            foreach (var kv in addAttr.Item2)
            {
                Owner.ChangeAttribute(kv.Key, kv.Value, AttrParamEnum.UnclampPersent);
            }
        }
    }
}
