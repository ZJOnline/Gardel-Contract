using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPCommon;
using System;

namespace ETHotfix
{
    public class CellFloat_Battling : UIControllerBase, ICellFloatController
    {
        public FloatTypeEnum FloatType => FloatTypeEnum.Battling;

        [UIFieldInit("root")]
        public GameObject root;

        public void LinkCell(UnityEngine.Vector2Int cellPos)
        {
            root.SetActiveEx(true);
        }

        public void ReleaseCell()
        {
            root.SetActiveEx(false);
        }

        public void UpdatePosition(Vector3 position)
        {
            gameObject.transform.localPosition = position;
        }
    }
}
