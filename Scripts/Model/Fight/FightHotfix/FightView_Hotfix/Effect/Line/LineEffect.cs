using DigitalRuby.LightningBolt;
using UnityEngine;

public class LineEffectData
{
    public UnitLive owner;
    public string effectName;
}

public class LineEffect
{
    private LineEffectData _data;
    private Effect _effect;

    private LightningBoltScript[] _chainArr;

    private int _delayTick;
    public void SetData(LineEffectData data)
    {
        _delayTick = 2;
        _data = data;
        _effect = EffectUtil.CreateDefaultBodyEffect(data.owner.Gid, data.effectName);
        _effect.SetVisible(false);
    }

    public void Dispose()
    {
        _data = null;
        _effect.OnDispose();
        _effect = null;
        _chainArr = null;
    }

    public void Update(Vector3 startPos, Vector3 endPos)
    {
        if (_effect.Go == null)
            return;
        if (_chainArr == null)
        {
            _chainArr = _effect.Go.GetComponentsInChildren<LightningBoltScript>();
        }
        if (_chainArr != null)
        {
            if (_delayTick > 0)
            {
                _delayTick--;
            }
            else
            {
                LightningBoltScript lightning;
                for (var i = 0; i < _chainArr.Length; i++)
                {
                    lightning = _chainArr[i];
                    lightning.StartPosition = startPos;
                    lightning.EndPosition = endPos;
                    if (_delayTick == 0)
                    {
                        lightning.Trigger();
                    }
                }
                if (_delayTick == 0)
                {
                    _delayTick--;
                    _effect.SetVisible(true);
                }
            }
        }
    }
}
