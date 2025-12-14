using ETModel.Proto;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrapViewer : UnitViewer
{
    public List<TypeNode> VisualDefine = new List<TypeNode>();

    public TrapUnit TrapDataContext => DataContext as TrapUnit;
    protected override bool enableColliderWhenLocalPlayerCantSee => true;

    public override void Init(MistUnit dataContext)
    {
        base.Init(dataContext);

        foreach (var define in VisualDefine)
        {
            define.VisualNode.SetActive(define.TrapType == TrapDataContext.TrapType);
        }
    }

    [Serializable]
    public class TypeNode
    {
        public MistTrapTypeEnum TrapType;
        public GameObject VisualNode;
    }
}
