using ETModel;
using GPCommon;
using SuperScrollView;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CellSelectEffect : MonoBehaviour
{
    private readonly static string UP_LEFT = "upleft";
    private readonly static string UP_RIGHT = "upright";
    private readonly static string RIGHT = "right";
    private readonly static string DOWN_RIGHT = "downright";
    private readonly static string DOWN_LEFT = "downleft";
    private readonly static string LEFT = "left";
    [SerializeField]
    GameObject SelectItemTemplate_Edge;
    [SerializeField]
    GameObject SelectItemTemplate_BlinkPlusItem_NoEdge;

    private Dictionary<TemplateTypeEnum, List<ReferenceCollector>> m_runtimeSelectItems = new Dictionary<TemplateTypeEnum, List<ReferenceCollector>>();
    private HashSet<Vector2Int> m_selectPosSet = new HashSet<Vector2Int>();

    private void Awake()
    {
        SelectItemTemplate_Edge.SetActiveEx(false);
        SelectItemTemplate_BlinkPlusItem_NoEdge.SetActiveEx(false);
    }

    public void SetSelectCell(TheWarLogicCell dataContext, TemplateTypeEnum templateType)
    {
        m_selectPosSet.Clear();
        m_selectPosSet.Add(dataContext.Position);
        foreach (var slaveCell in dataContext.SlaveCells)
            m_selectPosSet.Add(slaveCell);

        SetEffect(templateType);
    }

    public void SetSelectCell(IEnumerable<Vector2Int> selectCells, TemplateTypeEnum templateType)
    {
        m_selectPosSet.Clear();
        foreach (var selectCell in selectCells)
            m_selectPosSet.Add(selectCell);

        SetEffect(templateType);
    }

    private void SetEffect(TemplateTypeEnum templateType)
    {
        foreach (var itemList in m_runtimeSelectItems.Values)
            foreach (var selectItem in itemList)
                selectItem.gameObject.SetActiveEx(false);

        if (!m_runtimeSelectItems.ContainsKey(templateType)) m_runtimeSelectItems[templateType] = new List<ReferenceCollector>();
        List<ReferenceCollector> templatePool = m_runtimeSelectItems[templateType];
        GameObject selectTemplate = null;
        switch (templateType)
        {
            case TemplateTypeEnum.EdgeItem: selectTemplate = SelectItemTemplate_Edge; break;
            case TemplateTypeEnum.BlinkPlusItem_NoEdge: selectTemplate = SelectItemTemplate_BlinkPlusItem_NoEdge; break;
            default: selectTemplate = SelectItemTemplate_Edge; break;
        }

        var tempList = m_selectPosSet.ToList();
        for (int i = 0; i < tempList.Count; i++)
        {
            if (templatePool.Count <= i)
            {
                var rc = GameObject.Instantiate(selectTemplate, selectTemplate.transform.parent).GetComponent<ReferenceCollector>();
                templatePool.Add(rc);
            }
            var selectItem = templatePool[i];
            selectItem.gameObject.SetActiveEx(true);

            var worldPos = TheWarMapController.Instance.GetCellWorldPosition((Vector3Int)tempList[i]);
            selectItem.transform.position = worldPos;
            var temp = selectItem.transform.localPosition; temp.z = 0;
            selectItem.transform.localPosition = temp;

            SetEdge(tempList[i], selectItem);
        }
    }

    void SetEdge(Vector2Int centerCell, ReferenceCollector item)
    {
        var nearCells = TheWarLogicCell.GetNearCellsWithOrder(centerCell);
        for (int i = 0; i < nearCells.Count; i++)
        {
            var nearPos = nearCells[i];
            var needShow = !m_selectPosSet.Contains(nearPos);
            switch (i)
            {
                case 0: item.Get<GameObject>(UP_LEFT)?.SetActiveEx(needShow); break;
                case 1: item.Get<GameObject>(UP_RIGHT)?.SetActiveEx(needShow); break;
                case 2: item.Get<GameObject>(RIGHT)?.SetActiveEx(needShow); break;
                case 3: item.Get<GameObject>(DOWN_RIGHT)?.SetActiveEx(needShow); break;
                case 4: item.Get<GameObject>(DOWN_LEFT)?.SetActiveEx(needShow); break;
                case 5: item.Get<GameObject>(LEFT)?.SetActiveEx(needShow); break;
            }
        }
    }

    public enum TemplateTypeEnum
    {
        /// <summary> 带有边缘效果 </summary>
        EdgeItem,
        /// <summary> 带有闪烁效果和加号图标的效果,没有边缘 </summary>
        BlinkPlusItem_NoEdge
    }
}
