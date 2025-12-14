using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public enum UnitKind
{
    Battle,
    NonBattle,
}

public enum UnitType
{
    Pet = 1,//宠物
    Basement = 2,//基地
    Summon = 3,//召唤物
    Player = 4,
    AOE = 100,
    Bullet = 101,
    MagicCircle = 102,
    Chain = 103,
    UIModel = 10000,
}


public class UnitManager : ITimer
{
    private Dictionary<UnitType, Stack<UnitBase>> _unitPool = new Dictionary<UnitType, Stack<UnitBase>>();
    private List<UnitBase> _updateHelperList = new List<UnitBase>();
    private Dictionary<long, UnitBase> _battleUpdateDic = new Dictionary<long, UnitBase>();
    private Dictionary<long, UnitBase> _nonBattleUpdateDic = new Dictionary<long, UnitBase>();

    private GameObject _unitParent;
    private Transform _unitParentTransform;

    private static UnitManager _instance;

    public static UnitManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = new UnitManager();
            }
            return _instance;
        }
    }

    public UnitManager()
    {
        _unitParent = new GameObject("_Unit");
        _unitParentTransform = _unitParent.transform;
        Object.DontDestroyOnLoad(_unitParent);
        TimerManager.Instance.AddUpdateAction(this, OnUpdate);
    }

    public UnitBase CreateUnit(LogicObjectBase logicObject, ITimeSpace timeSpace, UnitKind kind)
    {
        UnitType type = GetTypeByLogicObject(logicObject);
        UnitBase unit = FetchFromPool(type) ?? InstanceEntity(type);
        //GameTag.SetTag(unit.GameObject, GetUnitTag(type));
        //GameLayer.SetLayer(unit.GameObject, GetUnitLayer(type), true);
        unit.SetKind(kind);
        unit.TimeScaleCtrl.SetPlayTimeSpace(timeSpace);
        unit.SetData(logicObject);
        return unit;
    }

    public void RemoveUnit(long gid, UnitKind kind)
    {
        UnitBase unitBase = GetUpdateUnit(gid, kind);
        if (unitBase != null)
        {
            unitBase.Dispose();
        }
    }

    public void RemoveAllUnits()
    {
        using (Dictionary<long, UnitBase>.Enumerator e = _battleUpdateDic.GetEnumerator())
        {
            while (e.MoveNext())
            {
                _updateHelperList.Add(e.Current.Value);
            }
        }
        using (Dictionary<long, UnitBase>.Enumerator e = _nonBattleUpdateDic.GetEnumerator())
        {
            while (e.MoveNext())
            {
                _updateHelperList.Add(e.Current.Value);
            }
        }

        foreach (var unit in _updateHelperList)
        {
            unit.Dispose();
        }
        _updateHelperList.Clear();
        _battleUpdateDic.Clear();
        _nonBattleUpdateDic.Clear();
    }


    private void OnUpdate()
    {
        float deltaTime = TimerManager.Instance.deltaTime;
        using (Dictionary<long, UnitBase>.Enumerator e = _battleUpdateDic.GetEnumerator())
        {
            while (e.MoveNext())
            {
                _updateHelperList.Add(e.Current.Value);
            }
        }
        using (Dictionary<long, UnitBase>.Enumerator e = _nonBattleUpdateDic.GetEnumerator())
        {
            while (e.MoveNext())
            {
                _updateHelperList.Add(e.Current.Value);
            }
        }
        foreach (var unit in _updateHelperList)
        {
            unit.Update(deltaTime);
        }
        _updateHelperList.Clear();
    }

    //public static string GetUnitLayer(UnitType type)
    //{
    //    string layer = GameLayer.Default;
    //    switch (type)
    //    {
    //        default:
    //            layer = GameLayer.Default;
    //            break;
    //    }
    //    return layer;
    //}

    //public static string GetUnitTag(UnitType type)
    //{
    //    string tag = GameTag.Untagged;
    //    switch (type)
    //    {
    //        default:
    //            tag = GameTag.Untagged;
    //            break;
    //    }
    //    return tag;
    //}

    public void AddUnitToUpdateList(UnitBase entity)
    {
        var dic = GetUpdateDic(entity.UnitKind);
        if (!dic.ContainsKey(entity.Gid))
        {
            dic.Add(entity.Gid, entity);
        }
    }

    public void AddUnitToRecycleList(UnitBase entity)
    {
        var dic = GetUpdateDic(entity.UnitKind);
        if (dic.ContainsKey(entity.Gid))
        {
            dic.Remove(entity.Gid);
            BackToPool(entity);
        }
    }

    private UnitType GetTypeByLogicObject(LogicObjectBase logicObject)
    {
        switch (logicObject.LogicObjectType)
        {
            case LogicObjectType.Pet:
                return UnitType.Pet;
            case LogicObjectType.Basement:
                return UnitType.Basement;
            case LogicObjectType.Summon:
                return UnitType.Summon;
            case LogicObjectType.Player:
                return UnitType.Player;
            case LogicObjectType.AOE:
                return UnitType.AOE;
            case LogicObjectType.Bullet:
                return UnitType.Bullet;
            case LogicObjectType.MagicCircle:
                return UnitType.MagicCircle;
            case LogicObjectType.Chain:
                return UnitType.Chain;
            case LogicObjectType.UIModel:
                return UnitType.UIModel;
            default:
                return default;
        }
    }

    private UnitBase InstanceEntity(UnitType type)
    {
        UnitBase unit = null;
        switch (type)
        {
            case UnitType.Pet:
                unit = new UnitPet(type);
                break;
            case UnitType.Basement:
                unit = new UnitBasement(type);
                break;
            case UnitType.Summon:
                unit = new UnitSummon(type);
                break;
            case UnitType.Player:
                unit = new UnitPlayer(type);
                break;
            case UnitType.AOE:
                unit = new UnitAOE(type);
                break;
            case UnitType.Bullet:
                unit = new UnitBullet(type);
                break;
            case UnitType.MagicCircle:
                unit = new UnitMagicCircle(type);
                break;
            case UnitType.Chain:
                unit = new UnitChain(type);
                break;
            case UnitType.UIModel:
                unit = new UnitUIModel(type);
                break;
        }
        ResetParent(unit);
        return unit;
    }

    private UnitBase FetchFromPool(UnitType type)
    {
        Stack<UnitBase> stack;
        if (!_unitPool.TryGetValue(type, out stack))
        {
            stack = new Stack<UnitBase>();
            _unitPool.Add(type, stack);
        }
        if (stack.Count > 0)
        {
            return stack.Pop();
        }
        else
        {
            return null;
        }
    }

    private void BackToPool(UnitBase entity)
    {
        UnitType type = entity.UnitType;
        if (!_unitPool.TryGetValue(type, out Stack<UnitBase> stack))
        {
            stack = new Stack<UnitBase>();
            _unitPool.Add(type, stack);
        }
        if (!stack.Contains(entity))
        {
            stack.Push(entity);
            if (type == UnitType.UIModel)
            {
                ResetParent(entity);
            }
#if UNITY_EDITOR
            if (entity.GameObject != null)
            {
                entity.GameObject.name = $"Cache_{type.ToString()}({entity.Gid}){stack.Count - 1}";
            }
#endif
    }
}





#region 获取entity列表接口
public UnitBase GetUpdateUnit(long gid, UnitKind kind = UnitKind.Battle)
{
    var dic = GetUpdateDic(kind);
    if (dic.ContainsKey(gid))
    {
        return dic[gid];
    }
    return null;
}

public Dictionary<long, UnitBase> GetUpdateDic(UnitKind kind = UnitKind.Battle)
{
    if (kind == UnitKind.NonBattle)
    {
        return _nonBattleUpdateDic;
    }
    else
    {
        return _battleUpdateDic;
    }
}

public UnitBase GetUpdateUnit2(long gid)
{
    if (_battleUpdateDic.TryGetValue(gid, out UnitBase unit))
    {
        return unit;
    }
    else if (_nonBattleUpdateDic.TryGetValue(gid, out unit))
    {
        return unit;
    }
    return null;
}
#endregion

private void ResetParent(UnitBase unit)
{
    unit.Transform.parent = _unitParentTransform;
}
}
