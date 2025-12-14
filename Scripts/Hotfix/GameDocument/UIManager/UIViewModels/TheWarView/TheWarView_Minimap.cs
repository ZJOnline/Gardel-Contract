using ETModel;
using ETModel.Proto;
using GameClass;
using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace ETHotfix
{
    public class TheWarView_Minimap : UIControllerBase, IUIUpdator
    {
        [UIFieldInit("map")]
        public RawImage map;
        [UIFieldInit("CameraRect")]
        public RectTransform CameraRect;
        [UIFieldInit("CameraDragRect")]
        public RectTransform CameraDragRect;
        [UIFieldInit("drawOccCell")]
        public RawImage drawOccCell;

        private string currentMapTexBundle;

        public MinimapDrawConfig Config { get; private set; }
        private Bounds CameraViewPort
        {
            get
            {
                if (TheWarMapController.Instance != null)
                {
                    var min = TheWarMapController.Instance.GameCamera.ScreenToWorldPoint(new Vector2(0, 0));
                    var max = TheWarMapController.Instance.GameCamera.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));

                    return new Bounds(new Vector3((max.x + min.x) * 0.5f, (max.y + min.y) * 0.5f), new Vector3(max.x - min.x, max.y - min.y));
                }

                return default;
            }
        }

        private RenderTexture drawCellRt;
        private RenderTexture drawCellTemp;
        Material m_drawHexMater = new Material(ShaderManager.Instance.Find("Custom/DrawHex"));

        protected override void OnAwake()
        {
            map.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnClickMiniMap);
            map.AddListener(UnityEngine.EventSystems.EventTriggerType.Drag, OnDragMiniMap);
            map.AddListener(UnityEngine.EventSystems.EventTriggerType.EndDrag, OnClickMiniMap);

            CameraDragRect.gameObject.SetActiveEx(false);
        }


        protected override void OnShow()
        {
            ReDrawMapText();

            EventManager.Regist(ETModel.EventId.OnAddRegionCell, OnRegionAddCell);
            EventManager.Regist(ETModel.EventId.OnRemoveRegionCell, OnRegionRemoveCell);
        }

        protected override void OnHide()
        {
            if (!currentMapTexBundle.IsNullOrEmpty())
            {
                GameDocument.Instance.ResourcesManager.UnloadBundle(currentMapTexBundle);
                currentMapTexBundle = null;
            }

            EventManager.UnRegist(ETModel.EventId.OnAddRegionCell, OnRegionAddCell);
            EventManager.UnRegist(ETModel.EventId.OnRemoveRegionCell, OnRegionRemoveCell);
        }

        private void OnRegionRemoveCell(object p_cellPos, object p_extraCell)
        {
            ReDrawMapText();
        }

        private void OnRegionAddCell(object p_cellPos, object p_extraCell)
        {
            if (p_cellPos is UnityEngine.Vector2Int cellPos)
            {
                Color col = default;
                var env = GameDocument.Instance.TheWarManager.Environment;
                var cell = env.GetLogicCell(cellPos) as LogicCell_FootHold;
                if (cell != null)
                {
                    if (cell.IsSelfCell)
                    {
                        col = Color.green;
                    }
                    else if (env.PlayerInfoManager.GetPlayerGroup(cell.OccupierPlayerId) == env.SelfInfo.PlayerGroupId)
                    {
                        col = Color.blue;
                    }
                    else
                    {
                        var groupId = env.RegionSet.GetGroup(cellPos);
                        col = GameDocument.Instance.TheWarManager.GetGroupMinimapColor(groupId);
                    }

                    DrawCellColor(cellPos, col);

                    if (p_extraCell is HashSet<UnityEngine.Vector2Int> extraCell)
                    {
                        foreach (var eCell in extraCell)
                            DrawCellColor(eCell, col);
                    }
                }
            }
        }


        private void OnDragMiniMap(BaseEventData eventData)
        {
            if (eventData is PointerEventData pointer)
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                 map.rectTransform,
                 pointer.position,
                 GameDocument.Instance.UIManager.UICamera,
                 out Vector2 localPos);

                CameraDragRect.gameObject.SetActiveEx(true);
                CameraDragRect.localPosition = localPos;
            }
        }

        private void OnClickMiniMap(BaseEventData eventData)
        {
            if (eventData is PointerEventData pointer)
            {
                CameraDragRect.gameObject.SetActiveEx(false);
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    map.rectTransform,
                    pointer.position,
                    GameDocument.Instance.UIManager.UICamera,
                    out Vector2 localPos);

                var factorX = Config.RegionBounds.size.x / map.rectTransform.rect.width;
                var factorY = Config.RegionBounds.size.y / map.rectTransform.rect.height;

                localPos.x *= factorX;
                localPos.y *= factorY;
                var cameraWorldPos = localPos + (Vector2)Config.RegionBounds.center;
                TheWarMapController.Instance.MoveCameraToPosition(cameraWorldPos);
            }
        }

        public void InitMap(MinimapDrawConfig config)
        {
            Config = config;
        }

        private void ReDrawMapText()
        {
            if (!currentMapTexBundle.IsNullOrEmpty())
            {
                GameDocument.Instance.ResourcesManager.UnloadBundle(currentMapTexBundle);
                currentMapTexBundle = null;
            }
            currentMapTexBundle = Config.MapFileName + ProjectStringConfig.SUFFIX_THEWAR_MINIMAP;

            GameDocument.Instance.ResourcesManager.LoadBundle(currentMapTexBundle);
            var tex = GameDocument.Instance.ResourcesManager.GetAsset(currentMapTexBundle, Config.MapFileName) as Texture2D;
            map.texture = tex;
            int width = tex.width;
            int height = tex.height;

            DisposeRt();
            drawCellRt = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            if(!drawCellRt.IsCreated())
            {
                drawCellRt.Create();
            }
            drawCellTemp = RenderTexture.GetTemporary(width, height, 0, RenderTextureFormat.ARGB32);
            drawOccCell.texture = drawCellRt;

            foreach (var region in GameDocument.Instance.TheWarManager.Environment.RegionSet.GetAllRegion())
            {
                foreach (var item in region.GetAllCells())
                {
                    OnRegionAddCell(item, null);
                }
            }
        }

        public void DrawCellColor(UnityEngine.Vector2Int logicPos, Color color)
        {
            if (Config.HitTest(logicPos))
            {
                var activ = RenderTexture.active;

                m_drawHexMater.SetColor("_color", color);
                m_drawHexMater.SetFloat("_width", Config.ShaderWidth);
                m_drawHexMater.SetFloat("_height", Config.ShaderHeight);
                m_drawHexMater.SetFloat("_outerRadius", 0.5f);
                var shaderPos = Config.GetShaderPos(logicPos);
                m_drawHexMater.SetVector("_center", shaderPos);

                RenderTexture.active = drawCellRt;
                CommandBuffer cb = new CommandBuffer();
                cb.SetRenderTarget(drawCellTemp);
                cb.ClearRenderTarget(drawCellTemp, true, new Color(0, 0, 0, 0));
                cb.Blit(drawCellRt, drawCellTemp);
                cb.Blit(drawCellTemp, drawCellRt, m_drawHexMater);
                Graphics.ExecuteCommandBuffer(cb);
                cb.Clear();

                RenderTexture.active = activ;
            }
        }

        private void DisposeRt()
        {
            if (drawCellRt != null)
            {
                drawCellRt.Release();
                RenderTexture.ReleaseTemporary(drawCellRt);
                drawCellRt = null;
            }
            if (drawCellTemp != null)
            {
                drawCellTemp.Release();
                RenderTexture.ReleaseTemporary(drawCellTemp);
                drawCellTemp = null;
            }
        }

        protected override void OnDispose()
        {
            DisposeRt();
        }

        public void OnUpdate()
        {
            if (Config == null) return;
            if (TheWarMapController.Instance == null) return;

            var bound = CameraViewPort;
            var factorX = Config.RegionBounds.size.x / map.rectTransform.rect.width;
            var factorY = Config.RegionBounds.size.y / map.rectTransform.rect.height;

            CameraRect.sizeDelta = new Vector2(CameraViewPort.size.x / factorX, CameraViewPort.size.y / factorY);
            var temp = CameraViewPort.center - Config.RegionBounds.center;
            CameraRect.localPosition = new Vector3(temp.x / factorX, temp.y / factorY);
            CameraDragRect.sizeDelta = CameraRect.sizeDelta;
        }
    }
}
