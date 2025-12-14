using ETModel;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class MapBox : MonoBehaviour
    {
        public Transform ColliderNode;
        public SafeRegionFixer SafeRegion;
        public BoxCollider2D SafeRegionColliderTemplate;
        [HideInInspector]
        public PolygonCollider2D EdgeCollider;

        public Vector2Int MapRect { get; private set; }
        private Transform _safeRegionTransform;
        private string _mapPrefabString;

        private void Awake()
        {
            _safeRegionTransform = SafeRegion.transform;
        }

        private void OnDestroy()
        {
            Game.Scene.GetComponent<ResourcesComponent>().UnloadBundle(_mapPrefabString);
        }

        public async void InitMap(string mapPrefabString, Vector2Int mapSize, List<Vector2Int> safeRegion)
        {
            MapRect = mapSize;
            Debug.Log("初始化底图边界");
            EdgeCollider = gameObject.AddComponent<PolygonCollider2D>();
            var corner = GetCornerPoint(new Vector2Int(MapRect.x + 4, MapRect.y + 4));
            EdgeCollider.offset = Vector3.zero;
            EdgeCollider.points = new Vector2[]
            {
                corner.LowerLeft,corner.LowerRight,corner.UpperRight,corner.UpperLeft
            };

            //生成安全区域Mesh
            _createSafeRegionMesh(safeRegion, (Vector2)mapSize);

            _mapPrefabString = mapPrefabString;
            var rc = Game.Scene.GetComponent<ResourcesComponent>();
            await rc.LoadBundleAsync(mapPrefabString);
            if (gameObject != null)
            {
                var mapPrefab = rc.GetAsset(mapPrefabString, mapPrefabString) as GameObject;
                var mapGo = GameObject.Instantiate<GameObject>(mapPrefab, transform);
                mapGo.transform.localPosition = Vector3.zero;
            }
        }

        private void _createSafeRegionMesh(List<Vector2Int> safeRegion, Vector2 mapSize)
        {
            int width = safeRegion[1].x - safeRegion[0].x;
            int height = safeRegion[1].y - safeRegion[0].y;

            SafeRegion.width = width;
            SafeRegion.height = height;

            SafeRegion.Calc();

            Vector2 offset = Vector2.zero;
            if (width % 2 != 0) offset.x = 0.5f;
            if (height % 2 != 0) offset.y = 0.5f;

            SafeRegion.EffectRoot.localPosition = new Vector3(offset.x, offset.y, SafeRegion.EffectRoot.localPosition.z);

            Vector2 pos = new Vector2(safeRegion[0].x - mapSize.x / 2, safeRegion[0].y - mapSize.y / 2);
            pos += new Vector2(width / 2, height / 2);
            _safeRegionTransform.localPosition = pos;

            SafeRegionColliderTemplate.gameObject.layer = MistBattleEnvironment.SAFEREGION_LAYER;
            SafeRegionColliderTemplate.size = Vector2.one;
            for (int x = 0; x < width; x++)
            {
                CreateCollider(x, 0, width, height);
                CreateCollider(x, height - 1, width, height);
            }
            for (int y = 1; y < height - 1; y++)
            {
                CreateCollider(0, y, width, height);
                CreateCollider(width - 1, y, width, height);
            }

            CreateSafeRegionCage(width, height);
        }

        private void CreateCollider(int x, int y, int width, int height)
        {
            var go = SafeRegionColliderTemplate.gameObject;
            if (x != 0 || y != 0)
            {
                go = GameObject.Instantiate(go.gameObject, _safeRegionTransform);
            }

            go.transform.localPosition = new Vector2(x, y) + new Vector2(-width / 2, -height / 2) + Vector2.one * 0.5f;
        }

        public void DrawEdgeLine()
        {
            CornerPoint cornerPoint = GetCornerPoint(MapRect);

            Debug.DrawLine(cornerPoint.UpperLeft, cornerPoint.UpperRight, Color.blue); // UpperLeft -> UpperRight
            Debug.DrawLine(cornerPoint.UpperRight, cornerPoint.LowerRight, Color.blue); // UpperRight -> LowerRight
            Debug.DrawLine(cornerPoint.LowerRight, cornerPoint.LowerLeft, Color.blue); // LowerRight -> LowerLeft
            Debug.DrawLine(cornerPoint.LowerLeft, cornerPoint.UpperLeft, Color.blue); // LowerLeft -> UpperLeft
        }

        /// <summary>
        /// 获得地图4个点
        /// </summary>
        /// <returns></returns>
        private CornerPoint GetCornerPoint(Vector2Int mapRect)
        {
            Vector3 width = new Vector3(mapRect.x, 0);
            Vector3 height = new Vector3(0, mapRect.y);

            Vector3 pos = transform.position;
            CornerPoint corners = new CornerPoint();

            corners.UpperLeft = pos - width / 2f + height / 2f;
            corners.UpperRight = pos + width / 2f + height / 2f;
            corners.LowerLeft = pos - width / 2f - height / 2f;
            corners.LowerRight = pos + width / 2f - height / 2f;

            return corners;
        }

        private void CreateSafeRegionCage(int width, int height)
        {
            if (MistBattleEnvironment.Instance.MapRule == ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster)
            {
                Vector2 offset = new Vector2(-width / 2, -height / 2) + Vector2.one * 0.5f;
                for (var x = -1; x <= width; x++)
                {
                    CreateSafeRegionCageCollider(x, -1, offset);
                    CreateSafeRegionCageCollider(x, height, offset);
                }
                for (var y = 0; y < height; y++)
                {
                    CreateSafeRegionCageCollider(-1, y, offset);
                    CreateSafeRegionCageCollider(width, y, offset);
                }
            }
        }

        private void CreateSafeRegionCageCollider(int x, int y, Vector2 offset)
        {
            var go = SafeRegionColliderTemplate.gameObject;
            go = GameObject.Instantiate(go.gameObject, _safeRegionTransform);
            go.layer = MistBattleEnvironment.SAFEREGION_CAGE_LAYER;
            go.transform.localPosition = new Vector2(x, y) + offset;
        }
    }

}
