using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class FloatTipInvoker : MonoBehaviour, IPointerUpHandler, IPointerDownHandler, IPointerExitHandler, IPointerEnterHandler, IPointerClickHandler
{
    #region 固定格式，不支持扩展
    public enum FloatTipType
    {
        TextTip,
        SkillTip,
        /// <summary>
        /// 宝箱提示
        /// </summary>
        TreasureChestTip,
        CommTip,
    }
    public static Action<Vector3, TextAnchor, Vector2, int, int> FloatTipUIShow;
    public static Action<Vector3, TextAnchor, Vector2, int, int, int> SkillPopAction;
    public static Action<Vector3, TextAnchor, Vector2, int> TreasureChestPopAction;

    public int ContentStrID;
    public int TitleStrID;
    [UnityEngine.Serialization.FormerlySerializedAs("SkillId")]
    public int ParameterId;
    public int ParameterId2;
    public int ParameterId3;
    #endregion


    public TextAnchor Anchor = TextAnchor.LowerCenter;
    public Vector2 Offset;

    public event Action OnClick;

    bool m_IsInRect;

    public FloatTipType floatTipType = FloatTipType.TextTip;

    #region 支持扩展

    /// <summary>
    /// 通用类型，0表示使用的之前那一套（FloatTipType）
    /// </summary>
    public int CommonType
    {
        get => commonType;
        set
        {
            ContentStrID = 0;
            TitleStrID = 0;
            ParameterId = 0;
            ParameterId2 = 0;
            ParameterId3 = 0;
            commonType = value;
            floatTipType = FloatTipType.CommTip;
        }
    }
    private int commonType = 0;
    public static event Action<Vector3, TextAnchor, Vector2, int, List<object>> CommonPopAction;
    public List<object> Parameters = new List<object>();
    #endregion

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick?.Invoke();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        m_IsInRect = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        m_IsInRect = false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (m_IsInRect)
        {
            switch (floatTipType)
            {
                case FloatTipType.TextTip:
                    FloatTipUIShow?.Invoke(eventData.position, Anchor, Offset, ContentStrID, TitleStrID);
                    break;
                case FloatTipType.SkillTip:
                    SkillPopAction?.Invoke(eventData.position, Anchor, Offset, ParameterId, ParameterId2,ParameterId3);
                    break;
                case FloatTipType.TreasureChestTip:
                    TreasureChestPopAction?.Invoke(eventData.position, Anchor, Offset, ParameterId);
                    break;
                case FloatTipType.CommTip:
                    CommonPopAction?.Invoke(eventData.position, Anchor, Offset, CommonType, Parameters);
                    break;
            }
        }
    }
}
