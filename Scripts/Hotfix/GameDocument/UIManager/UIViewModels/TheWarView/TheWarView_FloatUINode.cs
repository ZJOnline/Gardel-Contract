using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarView_FloatUINode : UIControllerBase
    {
        private RectTransform rect;
        private Dictionary<UnityEngine.Vector2Int, List<ICellFloatController>> m_controllerDict = new Dictionary<UnityEngine.Vector2Int, List<ICellFloatController>>();
        private Dictionary<FloatTypeEnum, Queue<ICellFloatController>> m_controllerPool = new Dictionary<FloatTypeEnum, Queue<ICellFloatController>>();
        protected override void OnAwake()
        {
            rect = gameObject.transform as RectTransform;
            EventManager.Regist(ETModel.EventId.OnCellPropertyChanged, OnCellPropertyChanged);
        }

        protected override void OnDispose()
        {
            EventManager.UnRegist(ETModel.EventId.OnCellPropertyChanged, OnCellPropertyChanged);
        }

        private void OnCellPropertyChanged(object pos_Obj)
        {
            if (pos_Obj is UnityEngine.Vector2Int pos)
            {
                ReleaseFloatUI(pos);
                CreateFloatUI(pos);
            }
        }

        private void ReleaseSingleControllerUI(List<ICellFloatController> list, ICellFloatController controller)
        {
            controller.ReleaseCell();
            list.Remove(controller);
            if (!m_controllerPool.ContainsKey(controller.FloatType))
            {
                m_controllerPool.Add(controller.FloatType, new Queue<ICellFloatController>());
            }
            m_controllerPool[controller.FloatType].Enqueue(controller);
            controller.gameObject.SetActiveEx(true);
        }

        private void CreateSingleControllerUI(UnityEngine.Vector2Int cellPos, FloatTypeEnum floatTypeFlag)
        {
            ICellFloatController uiInstance = null;
            if (HasFlag(floatTypeFlag, FloatTypeEnum.CanCollection))
            {
                uiInstance = GetControllerUI(FloatTypeEnum.CanCollection);
                RegistUI(uiInstance, cellPos);
            }
            if (HasFlag(floatTypeFlag, FloatTypeEnum.RemovingOcc))
            {
                uiInstance = GetControllerUI(FloatTypeEnum.RemovingOcc);
                RegistUI(uiInstance, cellPos);
            }
            if (HasFlag(floatTypeFlag, FloatTypeEnum.NamePlate))
            {
                uiInstance = GetControllerUI(FloatTypeEnum.NamePlate);
                RegistUI(uiInstance, cellPos);
            }
            if (HasFlag(floatTypeFlag, FloatTypeEnum.Protected))
            {
                uiInstance = GetControllerUI(FloatTypeEnum.Protected);
                RegistUI(uiInstance, cellPos);
            }
            if (HasFlag(floatTypeFlag, FloatTypeEnum.Battling))
            {
                uiInstance = GetControllerUI(FloatTypeEnum.Battling);
                RegistUI(uiInstance, cellPos);
            }
        }

        private void RegistUI(ICellFloatController floatUI, UnityEngine.Vector2Int cellPos)
        {
            if (floatUI != null)
            {
                floatUI.LinkCell(cellPos);
                if (!m_controllerDict.ContainsKey(cellPos))
                    m_controllerDict.Add(cellPos, new List<ICellFloatController>());
                m_controllerDict[cellPos].Add(floatUI);
            }
        }

        private ICellFloatController GetControllerUI(FloatTypeEnum floatType)
        {
            if (m_controllerPool.ContainsKey(floatType))
            {
                var pool = m_controllerPool[floatType];
                if (pool.Count > 0)
                {
                    var res = pool.Dequeue();
                    res.gameObject.SetActiveEx(true);
                    return res;
                }
            }

            switch (floatType)
            {
                case FloatTypeEnum.CanCollection:
                    return CreateChildController<CellFloat_CanCollection>(AssetList.CellFloat_CanCollection, gameObject.transform);
                case FloatTypeEnum.RemovingOcc:
                    return CreateChildController<CellFloat_Removing>(AssetList.CellFloat_Removing, gameObject.transform);
                case FloatTypeEnum.NamePlate:
                    return CreateChildController<CellFloat_NamePlate>(AssetList.CellFloat_NamePlate, gameObject.transform);
                case FloatTypeEnum.Protected:
                    return CreateChildController<CellFloat_ProtectTime>(AssetList.CellFloat_ProtectTime, gameObject.transform);
                case FloatTypeEnum.Battling:
                    return CreateChildController<CellFloat_Battling>(AssetList.CellFloat_Battling, gameObject.transform);
                default: return null;
            }
        }

        private static FloatTypeEnum GetFloatTypeFlag(UnityEngine.Vector2Int cellPos)
        {
            FloatTypeEnum flag = 0;
            var cell = GameDocument.Instance.TheWarManager.Environment.GetLogicCell(cellPos);
            if (cell is LogicCell_FootHold fh)
            {
                if (fh.IsSelfGroupOcc && fh.IsRemoving) flag |= FloatTypeEnum.RemovingOcc;
                if (fh.IsSelfCell) flag |= FloatTypeEnum.CanCollection;
                if (fh.PlayerSpawn && fh.OccupierPlayerId != 0) flag |= FloatTypeEnum.NamePlate;
                if (fh.IsInProtected) flag |= FloatTypeEnum.Protected;
                if (fh.IsBattling) flag |= FloatTypeEnum.Battling;
            }
            if (cell is LogicCell_BossFootHold bossFh)
            {
                if (bossFh.OccupierPlayerId != 0) flag |= FloatTypeEnum.NamePlate;
            }
            return flag;
        }

        public void CreateFloatUI(UnityEngine.Vector2Int cellPos)
        {
            if (GameDocument.Instance.TheWarManager.Environment.CheckIsSlaveCell(cellPos)) return;

            var flag = GetFloatTypeFlag(cellPos);

            CreateSingleControllerUI(cellPos, flag);
        }

        public void ReleaseFloatUI(UnityEngine.Vector2Int cellPos)
        {
            if (m_controllerDict.TryGetValue(cellPos, out List<ICellFloatController> value))
            {
                for (int i = 0; i < value.Count; i++)
                {
                    ReleaseSingleControllerUI(value, value[i]);
                    i--; continue;
                }

                if (value.Count == 0)
                {
                    m_controllerDict.Remove(cellPos);
                }
            }
        }

        public void UpdateFloatUIPos()
        {
            var mapController = TheWarMapController.Instance;
            if (mapController == null) return;

            foreach (var item in m_controllerDict)
            {
                if (item.Value.Count == 0) continue;
                var pos = mapController.GetCellWorldPosition((UnityEngine.Vector3Int)item.Key);
                pos = TheWarWorld2UI(pos);
                foreach (var floatUI in item.Value)
                {
                    floatUI.UpdatePosition(pos);
                }
            }
        }

        Vector2 TheWarWorld2UI(Vector3 worldPos)
        {
            if (TheWarMapController.Instance == null) return default;

            var world2ScreenPos = TheWarMapController.Instance.GameCamera.WorldToScreenPoint(worldPos);
            Vector2 uiPos = new Vector2();
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, world2ScreenPos, GameDocument.Instance.UIManager.UICamera, out uiPos);
            return uiPos;
        }

        static bool HasFlag(FloatTypeEnum flag, FloatTypeEnum enumValue)
        {
            return (flag & enumValue) == enumValue;
        }
    }
}
