using GameClass;
using Spine.Unity;
using System;
using System.Collections.Generic;
using UnityEngine;

public class ModelPropsProxy : MonoBehaviour
{
    public SkeletonAnimation SkeletonAnimation;
    public MeshRenderer MeshRenderer;
    public int PointCount;
    //特效挂点
    public Transform[] Points;
    //hud挂点
    public Transform HudPoint;
    //受击点
    public Transform HitPoint;
    //卡槽组
    public ModelSlotGroupDic SlotGroupDic;
    //跟随卡槽更新比例挂点列表
    [SerializeField]
    public List<int> FollowPointScaleList = new List<int>(1);
}

[Serializable]
public class ModelSlotGroupDic : SerializableDictionary<int, ModelSlotGroupValue>
{

}

[Serializable]
public class ModelSlotGroupValue
{
    public List<string> slotNameList = new List<string>();
}
