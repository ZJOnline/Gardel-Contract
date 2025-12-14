using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;

public class ServerRedPoint : MonoBehaviour
{

    [SerializeField]
    private int RedPointId;

    [SerializeField]
    private GameObject RedGo;
    ServerRedPointComp severRedPointComp;
    private void Awake()
    {
        severRedPointComp = new ServerRedPointComp(RedPointId);
        severRedPointComp.StateUpdate += SeverRedPointComp_StateUpdate; 

    }

    private void SeverRedPointComp_StateUpdate()
    {
        RedGo.gameObject.SetActive(severRedPointComp.CurrentState);
    }

    public void SetPoint(int RedPointId)
    {
        severRedPointComp.SetPoint(RedPointId);
    }

    /// <summary>
    /// 重置红点，并隐藏红点
    /// </summary>
    public void Rest()
    {
        severRedPointComp.Rest();
    }
    private void OnEnable()
    {
        severRedPointComp.AddLisener();
    }

    private void OnDisable()
    {
        severRedPointComp.RemoveLisener();
    }

}
