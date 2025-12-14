using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using Excel;
using GPCommon;
using System.Linq;

namespace ETHotfix
{
    public class StoneRiftSetpos : UIControllerBase
    {
        [UIFieldInit("Nodes")]
        public List<UnityEngine.GameObject> Nodes;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.ScrollRect ScrollView_ScrollRect;
        [UIFieldInit("ScrollView")]
        public UnityEngine.UI.Image ScrollView_Image;

        [UISerializable]
        private bool IsWorld = false;
        [UISerializable]
        private float NodeItemWidth;
        [UISerializable]
        private float NodeItemHeight;

        StoneRiftManager manager => GameDocument.Instance.StoneRiftManager;

        private bool isInit = false;
        private GameObjectPool m_StoneObjPool;
        private List<Transform> m_PosNodeList = new List<Transform>();      //当前模板位置索引列表
        private Dictionary<Transform, StoneRiftObject> m_containShowPos = new Dictionary<Transform, StoneRiftObject>();
        private List<StoneRiftObjInfo> StoneInfoList;

        protected override void OnAwake()
        {
            m_StoneObjPool = GameObjectPool.CreateSetScalePool("StoneObjPool", gameObject.transform);
            manager.LoadStoneAsset();
            ScrollView_ScrollRect.onValueChanged.AddListener(OnScrollMoving);
        }

        protected override void OnShow()
        {
            manager.action_StoneVo += OnUpdateStoneInfo;
        }

        protected override void OnHide()
        {
            manager.action_StoneVo -= OnUpdateStoneInfo;
        }

        private void OnScrollMoving(Vector2 _pos)
        {
            if (isInit)
            {
                UpdateStoneObj();
            }
        }

        public void SetPosMode(int id, List<StoneRiftObjInfo> infoList)
        {
            //先处理索引
            StoneInfoList = infoList;
            ClearNodeList();
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMap>()["id"][id];
            if (IsWorld)
            {
                if(config == null || config.worldpos.Count <= 0)
                {
                    config = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMap>()["id"][1];
                }
                for (int i = 0; i < config.worldpos.Count; i++)
                {
                    m_PosNodeList.Add(Nodes[config.worldpos[i] - 1].transform);
                }
            }
            else
            {
                if(config == null || config.selfpos.Count <= 0)
                {
                    config = GameDocument.Instance.ExcelLoader.GetExcelData<StoneRiftMap>()["id"][1];
                }
                for (int i = 0; i < config.selfpos.Count; i++)
                {
                    m_PosNodeList.Add(Nodes[config.selfpos[i] - 1].transform);
                }
            }
            isInit = true;
            UpdateStoneObj();
        }

        private void ClearNodeList()
        {
            Transform node;
            for (int i = 0; i < m_PosNodeList.Count; i++)
            {
                node = m_PosNodeList[i];
                if (m_containShowPos.ContainsKey(node))
                {
                    m_StoneObjPool.Release(m_containShowPos[node].gameObject);
                    m_containShowPos.Remove(node);
                }
                node.gameObject.SetActive(false);
            }
            m_PosNodeList.Clear();
        }

        public void UpdateStoneObj()
        {
            for (int i = 0; i < m_PosNodeList.Count; i++)
            {
                var node = m_PosNodeList[i];
                if(IsContain(ScrollView_ScrollRect.viewport, node as RectTransform))
                {
                    StoneRiftObjInfo info = null;
                    if(i < StoneInfoList.Count)
                    {
                        info = StoneInfoList[i];
                    }
                    if (!m_containShowPos.ContainsKey(node))
                    {
                        var stoneobj = m_StoneObjPool.Get(manager.StoneTemp, node);
                        stoneobj.transform.localPosition = Vector3.zero;
                        var stoneriftobj = AddMissingController<StoneRiftObject>(stoneobj);
                        stoneriftobj.SetData(info);
                        m_containShowPos.Add(node, stoneriftobj);
                    }
                    else
                    {
                        if (m_containShowPos[node].info == null)
                            m_containShowPos[node].SetData(info);
                    }
                    node.gameObject.SetActive(true);
                }
                else
                {
                    if (m_containShowPos.ContainsKey(node))
                    {
                        m_StoneObjPool.Release(m_containShowPos[node].gameObject);
                        m_containShowPos.Remove(node);
                    }
                    node.gameObject.SetActive(false);
                }
            }
        }

        private void OnUpdateStoneInfo(StoneRiftObjInfo stonevo)
        {
            var list = m_containShowPos.Values.ToList();
            var find = list.FirstOrDefault(s => s.info.Id == stonevo.Id && s.info.Type == stonevo.Type);
            if(find != null)
            {
                find.SetData(stonevo);
            }
        }

        protected override void OnDispose()
        {
            isInit = false;
            m_StoneObjPool.ClearAll();
            manager.UnloadStoneAsset();
        }

        private bool IsContain(RectTransform rect, RectTransform target)
        {
            Bounds bounds_Rect = new Bounds(rect.rect.center, rect.rect.size);
            Vector3 localPotion = rect.InverseTransformPoint(target.position) + new Vector3(0, NodeItemWidth / 2, 0);
            Bounds bounds_Target = new Bounds(localPotion, new Vector2(NodeItemWidth, NodeItemHeight));
            return bounds_Rect.Intersects(bounds_Target);
        }
    }
}
