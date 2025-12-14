using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix
{
    public interface ICellFloatController
    {
        FloatTypeEnum FloatType { get; }
        void LinkCell(UnityEngine.Vector2Int cellPos);
        void ReleaseCell();
        void UpdatePosition(Vector3 position);
        GameObject gameObject { get; }
    }

    [Flags]
    public enum FloatTypeEnum
    {
        None = 0,
        RemovingOcc = 1,
        CanCollection = 2,
        NamePlate = 4,
        Protected = 8,
        Battling = 16,
    }
}
