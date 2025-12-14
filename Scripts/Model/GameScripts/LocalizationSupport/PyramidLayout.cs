using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
[ExecuteInEditMode]
public class PyramidLayout : LayoutGroup
{
    [SerializeField]
    protected Vector2 m_CellSize;
    [SerializeField]
    protected Vector2 m_Spacing;

    public Vector2 spacing { get => m_Spacing; }
    public Vector2 cellSize { get => m_CellSize; }

    private void UpdateLayout()
    {
        int rowMaxNumber = 0;//每行对应的最大值0 1 2 3 4..
        int columnIndex = 0;//列计数
        int rowIndex = 0;//行计数

        Vector2 startOffset = rectTransform.localPosition;
        for (int i = 0; i < rectChildren.Count; i++)
        {
            Vector2 pos = GetPosByXY(columnIndex, rowIndex, rowMaxNumber);

            rectChildren[i].localPosition = pos;
            rectChildren[i].sizeDelta = cellSize;
            SetChildAlongAxis1(rectChildren[i], 0);
            SetChildAlongAxis1(rectChildren[i], 1);
            if (columnIndex == rowMaxNumber)
            {
                rowMaxNumber += 1;
                columnIndex = 0;
                rowIndex++;
                continue;
            }
            columnIndex++;
        }
    }
    protected void SetChildAlongAxis1(RectTransform rect, int axis)
    {
        if (rect == null)
            return;

        m_Tracker.Add(this, rect,
            DrivenTransformProperties.Anchors |
            (axis == 0 ?
                (DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.SizeDeltaX) :
                (DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.SizeDeltaY)
            )
        );
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="x">列</param>
    /// <param name="y">行</param>
    /// <returns></returns>
    public Vector3 GetPosByXY(int x, int y, int maxX)
    {
        float posx = (x - maxX / 2f) * (spacing.x + cellSize.x);
        float posy = cellSize.y / 2 - (spacing.y + cellSize.y) * y;
        return new Vector3(posx, posy);
    }
    public override void CalculateLayoutInputHorizontal()
    {
        base.CalculateLayoutInputHorizontal();
        UpdateLayout();
    }
    public override void CalculateLayoutInputVertical()
    {
    }

    public override void SetLayoutHorizontal()
    {
    }

    public override void SetLayoutVertical()
    {
    }
}
