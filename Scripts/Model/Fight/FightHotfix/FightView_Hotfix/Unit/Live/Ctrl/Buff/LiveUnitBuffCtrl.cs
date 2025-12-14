using System.Collections.Generic;
using System.Linq;

public class LiveUnitBuffCtrl : LiveUnitCtrlBase
{
    private enum EnsureEffectType
    {
        Add,
        Remove,
        Overlap,
    }

    private List<BuffBase> _buffList;
    private Dictionary<int, BuffFuncView_Base> _buffFuncViewDic = new Dictionary<int, BuffFuncView_Base>();

    private Dictionary<int, List<BuffBase>> _groupDic = new Dictionary<int, List<BuffBase>>();  //key为BuffEffectGroup配置中的group字段
    private Dictionary<int, List<BuffBase>> _nonGroupDic = new Dictionary<int, List<BuffBase>>();   //key为BuffEffectGroup配置中的id字段

    private Dictionary<int, BuffStyle> _groupStyleDic = new Dictionary<int, BuffStyle>();   //key为BuffEffectGroup配置中的group字段
    private Dictionary<int, BuffStyle> _nonGroupStyleDic = new Dictionary<int, BuffStyle>();//key为BuffEffectGroup配置中的id字段



    public LiveUnitBuffCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnDispose()
    {
        foreach (var buffFuncView in _buffFuncViewDic.Values)
        {
            buffFuncView.Dispose();
        }
        _buffFuncViewDic.Clear();
        foreach (var style in _groupStyleDic.Values)
        {
            style.OnDispose();
        }
        _groupStyleDic.Clear();
        foreach (var style in _nonGroupStyleDic.Values)
        {
            style.OnDispose();
        }
        _nonGroupStyleDic.Clear();
        _groupDic.Clear();
        _nonGroupDic.Clear();
        _buffList = null;
    }

    public override void OnReset()
    {
    }

    public override void OnUpdate(float deltaTime)
    {
        foreach (var buffFuncView in _buffFuncViewDic.Values)
        {
            buffFuncView.OnUpdate(deltaTime);
        }
    }

    public void InitBuffCtrl()
    {
        _buffList = UnitLive.LogicLiveObject.GetAllBuffs();
        BuffBase buff;
        for (var i = 0; i < _buffList.Count; i++)
        {
            buff = _buffList[i];
            AddToGroup(buff);
            AddBuffFuncView(buff);
        }
        foreach (var kv in _groupDic)
        {
            var group = kv.Key;
            var list = kv.Value;
            list = list.OrderBy(item => item.EffectGroupConfig.priority).ToList();
            var buffBase = list[0];
            BuffStyle buffStyle = new BuffStyle(this, buffBase);
            buffStyle.OnShow();
            _groupStyleDic.Add(group, buffStyle);
        }
        foreach (var kv in _nonGroupDic)
        {
            var effectGroupConfigId = kv.Key;
            var list = kv.Value;
            var buffBase = list[0];
            BuffStyle buffStyle = new BuffStyle(this, buffBase);
            buffStyle.OnShow();
            _nonGroupStyleDic.Add(effectGroupConfigId, buffStyle);
        }
    }


    private void AddToGroup(BuffBase buff)
    {
        if (buff.EffectGroupConfig != null)
        {
            int group = buff.EffectGroupConfig.group;
            if (group > 0)
            {
                if (!_groupDic.ContainsKey(group))
                {
                    _groupDic.Add(group, new List<BuffBase>());
                }
                _groupDic[group].Add(buff);
            }
            else
            {
                int effectGroupConfigId = buff.EffectGroupConfig.id;
                if (!_nonGroupDic.ContainsKey(effectGroupConfigId))
                {
                    _nonGroupDic.Add(effectGroupConfigId, new List<BuffBase>());
                }
                _nonGroupDic[effectGroupConfigId].Add(buff);
            }
        }
    }

    private void RemoveFromGroup(BuffBase buff)
    {
        if (buff.EffectGroupConfig != null)
        {
            int group = buff.EffectGroupConfig.group;
            if (group > 0)
            {
                _groupDic[group].Remove(buff);
            }
            else
            {
                int effectGroupConfigId = buff.EffectGroupConfig.id;
                _nonGroupDic[effectGroupConfigId].Remove(buff);
            }
        }
    }

    public void AttachBuff(BuffBase buff)
    {
        AddToGroup(buff);
        EnsureEffect(buff, EnsureEffectType.Add);
        AddBuffFuncView(buff);
    }

    public void RemoveBuff(BuffBase buff)
    {
        RemoveFromGroup(buff);
        EnsureEffect(buff, EnsureEffectType.Remove);
        RemoveBuffFuncView(buff);
    }

    public void OverlapBuff(BuffBase buff)
    {
        EnsureEffect(buff, EnsureEffectType.Overlap);
    }

    private void EnsureEffect(BuffBase buff, EnsureEffectType type)
    {
        var effectGroupConfig = buff.EffectGroupConfig;
        if (effectGroupConfig != null)
        {
            if (effectGroupConfig.group > 0)
            {
                switch (type)
                {
                    case EnsureEffectType.Add:
                        EnsureGroupEffectAdd(buff);
                        break;
                    case EnsureEffectType.Remove:
                        EnsureGroupEffectRemove(buff);
                        break;
                    case EnsureEffectType.Overlap:
                        EnsureGroupEffectOverlap(buff);
                        break;
                }
            }
            else
            {
                switch (type)
                {
                    case EnsureEffectType.Add:
                        EnsureNonGroupEffectAdd(buff);
                        break;
                    case EnsureEffectType.Remove:
                        EnsureNonGroupEffectRemove(buff);
                        break;
                    case EnsureEffectType.Overlap:
                        EnsureNonGroupEffectOverlap(buff);
                        break;
                }
            }
        }
    }

    //添加拥有分组的效果
    private void EnsureGroupEffectAdd(BuffBase addBuff)
    {
        int addBuffGroup = addBuff.EffectGroupConfig.group;
        if (_groupStyleDic.TryGetValue(addBuffGroup, out BuffStyle curBuffStyle))
        {
            if (addBuff.EffectGroupConfig.id == curBuffStyle.EffectGroupConfig.id)
            {
                return;
            }
            else if (addBuff.EffectGroupConfig.priority > curBuffStyle.EffectGroupConfig.priority)
            {
                return;
            }
            else
            {
                curBuffStyle.OnDispose();
            }
        }

        curBuffStyle = new BuffStyle(this, addBuff);
        curBuffStyle.OnShow();
        _groupStyleDic[addBuffGroup] = curBuffStyle;
    }

    //移除拥有分组的效果
    private void EnsureGroupEffectRemove(BuffBase removeBuff)
    {
        int removeBuffGroup = removeBuff.EffectGroupConfig.group;
        if (_groupStyleDic.TryGetValue(removeBuffGroup, out BuffStyle curBuffStyle))
        {
            if (removeBuff.EffectGroupConfig.id != curBuffStyle.EffectGroupConfig.id)
            {
                return;
            }
            else
            {
                var count = _groupDic[removeBuffGroup].Count;
                BuffBase firstBuff = GetFirstBuffInGroupDic(removeBuffGroup);

                if (firstBuff == null)//该组无buff，销毁当前效果
                {
                    curBuffStyle.OnDispose();
                    _groupStyleDic.Remove(removeBuffGroup);
                }
                else if (firstBuff.BuffConfigId == curBuffStyle.Buff.BuffConfigId)//该组buff效果就是当前效果
                {
                    return;
                }
                else//该组需要显示新效果
                {
                    curBuffStyle.OnDispose();
                    curBuffStyle = new BuffStyle(this, firstBuff);
                    curBuffStyle.OnShow();
                    _groupStyleDic[removeBuffGroup] = curBuffStyle;
                }
            }
        }
    }

    private void EnsureGroupEffectOverlap(BuffBase buff)
    {
        int group = buff.EffectGroupConfig.group;
        if (_groupStyleDic.TryGetValue(group, out BuffStyle curBuffStyle))
        {
            if (buff.BuffConfigId == curBuffStyle.Buff.BuffConfigId)
            {
                curBuffStyle.UpdateOverlap();
            }
        }
    }


    //添加没有分组的效果
    private void EnsureNonGroupEffectAdd(BuffBase addBuff)
    {
        int id = addBuff.EffectGroupConfig.id;
        if (!_nonGroupStyleDic.TryGetValue(id, out BuffStyle curBuffStyle))
        {
            curBuffStyle = new BuffStyle(this, addBuff);
            curBuffStyle.OnShow();
            _nonGroupStyleDic[id] = curBuffStyle;
        }
    }

    //移除没有分组的效果
    private void EnsureNonGroupEffectRemove(BuffBase removeBuff)
    {
        int id = removeBuff.EffectGroupConfig.id;
        if (_nonGroupDic[id].Count == 0)
        {
            _nonGroupStyleDic[id].OnDispose();
            _nonGroupStyleDic.Remove(id);
        }
    }

    private void EnsureNonGroupEffectOverlap(BuffBase buff)
    {
        int id = buff.EffectGroupConfig.id;
        if (_nonGroupStyleDic.TryGetValue(id, out BuffStyle curBuffStyle))
        {
            curBuffStyle.UpdateOverlap();
        }
    }

    private BuffBase GetFirstBuffInGroupDic(int gourp)
    {
        var count = _groupDic[gourp].Count;
        BuffBase firstBuff = null;
        if (count > 0)
        {
            if (count > 1)
            {
                _groupDic[gourp] = _groupDic[gourp].OrderBy(buffBase => buffBase.EffectGroupConfig.priority).ToList();
            }
            firstBuff = _groupDic[gourp][0];
        }
        return firstBuff;
    }




    private void AddBuffFuncView(BuffBase buff)
    {
        BuffFuncView_Base funcView = BuffFuncView_Base.Instantiate(this, buff);
        if (funcView != null)
        {
            _buffFuncViewDic[funcView.FuncType] = funcView;
        }
    }

    private void RemoveBuffFuncView(BuffBase buff)
    {
        if (buff.BuffFunc == null)
            return;
        if (_buffFuncViewDic.TryGetValue(buff.BuffFunc.BuffFuncType, out BuffFuncView_Base funcView))
        {
            funcView.Dispose();
            _buffFuncViewDic.Remove(buff.BuffFunc.BuffFuncType);
        }
    }
}
