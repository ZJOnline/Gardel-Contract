using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.FSM;
using System.Collections.Generic;
using UnityEngine;

public class FightCameraSM : MonoBehaviour
{
    private StateMachine _sm;
    private BattleLogic _battleLogic;
    private FightCamera _fightCamera;
    // Start is called before the first frame update
    void Awake()
    {
        _sm = new StateMachine(name: "FightCameraSM");
        List<IState> stateList = new List<IState>();
        stateList.Add(new CameraState_Init(this));
        stateList.Add(new CameraState_Ready(this));
        stateList.Add(new CameraState_Normal(this));
        _sm.Init(stateList);
    }

    // Update is called once per frame
    void Update()
    {
        if (_battleLogic == null)
            return;
        _sm.Update();
    }

    public void EnterBattle(BattleLogic battleLogic, FightCamera fightCamera)
    {
        _battleLogic = battleLogic;
        _fightCamera = fightCamera;
        _sm.ForceChangeState<CameraState_Init>();
    }

    public void ExitBattle()
    {
        _sm.Destroy();
        _battleLogic = null;
        _fightCamera = null;
    }

    public BattleLogic BattleLogic => _battleLogic;
    public FightCamera FightCamera => _fightCamera;
}
