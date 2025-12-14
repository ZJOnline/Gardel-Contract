using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using GPCommon;
using System.Collections.Generic;
using UnityEngine;


public class LiveUnitFightHudCtrl : LiveUnitCtrlBase
{
    private Dictionary<int, float> _popTimeDic = new Dictionary<int, float>();
    private Dictionary<int, Queue<FightHudDataBase>> _queueDic = new Dictionary<int, Queue<FightHudDataBase>>();

    private FightCamera _fightCamera;
    private Camera _uiCamera;
    private GameObject _fightHudRoot;
    private RectTransform _fightHudRootRT;

    public LiveUnitFightHudCtrl(UnitBase unit) : base(unit)
    {
        _uiCamera = FightViewer.UICamera;
        _fightCamera = FightViewer.FightCamera;
        _fightHudRoot = HudItemUtil.GetFightHudRoot();
        _fightHudRootRT = _fightHudRoot.GetComponent<RectTransform>();
    }

    public override void OnDispose()
    {
        _popTimeDic.Clear();
        _queueDic.Clear();
    }

    public override void OnReset()
    {
    }

    public override void OnUpdate(float deltaTime)
    {
        foreach (var kv in _queueDic)
        {
            var queueIndex = kv.Key;
            var queue = kv.Value;
            if (queue.Count > 0)
            {
                var popTime = GetPopTime(queueIndex);
                if (Time.realtimeSinceStartup - popTime >= GetPopInterval(queueIndex))
                {
                    var data = queue.Dequeue();
                    Pop(data);
                }
            }
        }
    }

    public void Show(FIGHT_HUD_TYPE hudType, params object[] datas)
    {
        FIGHT_HUD_PLAYER_TYPE playerType = UnitLive.Camp == _unitLive.LogicLiveObject.BattleLogic.SelfCamp ? FIGHT_HUD_PLAYER_TYPE.Self : FIGHT_HUD_PLAYER_TYPE.Enemy;
        FightHudDataBase data = FightHudManager.Instance.CreateHudData(playerType, hudType, datas);
        FightHud config = FightHudManager.Instance.GetFightHudConfig(playerType, hudType);
        float popTime = GetPopTime(config.queueindex);

        if (Time.realtimeSinceStartup - popTime >= GetPopInterval(config.queueindex) && GetNumInQueue(config.queueindex) <= 0)
        {
            Pop(data);
        }
        else
        {
            DeleteOverflowCache(data);
            Enqueue(data);
        }
    }

    private void Pop(FightHudDataBase data)
    {
        if (!HudItemUtil.IsShowFightHud)
            return;
        SetPopTime(data.config.queueindex, Time.realtimeSinceStartup);
        var worldPos = UnitLive.GetHudPoint().position;
        var screenPos = _fightCamera.WorldToScreenPoint(worldPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_fightHudRootRT, screenPos, _uiCamera, out Vector2 localPos);
        FightHudItem fightHudItem = FightHudManager.Instance.Get(data.textStyle, _fightHudRoot);
        fightHudItem.SetData(data, localPos);
    }

    private void Enqueue(FightHudDataBase data)
    {
        if (!_queueDic.TryGetValue(data.config.queueindex, out Queue<FightHudDataBase> queue))
        {
            queue = new Queue<FightHudDataBase>();
            _queueDic.Add(data.config.queueindex, queue);
        }
        queue.Enqueue(data);
    }

    private void SetPopTime(int queueIndex, float time)
    {
        _popTimeDic[queueIndex] = time;
    }

    private float GetPopTime(int queueIndex)
    {
        if (_popTimeDic.TryGetValue(queueIndex, out float value))
        {
            return value;
        }
        return 0;
    }

    private int GetNumInQueue(int queueIndex)
    {
        if (_queueDic.TryGetValue(queueIndex, out Queue<FightHudDataBase> queue))
        {
            return queue.Count;
        }
        return 0;
    }

    private void DeleteOverflowCache(FightHudDataBase data)
    {
        if (_queueDic.TryGetValue(data.config.queueindex, out Queue<FightHudDataBase> queue))
        {
            int max = GetMaxCache(data.config.queueindex);
            while (queue.Count > max)
            {
                queue.Dequeue();
            }
        }
    }

    private float GetPopInterval(int queueIndex)
    {
        return LogicConfigManager.Instance.GameConfig.fighthudinterval[queueIndex];
    }

    private int GetMaxCache(int queueIndex)
    {
        return LogicConfigManager.Instance.GameConfig.fighthudmaxcache[queueIndex];
    }
}
